using System.Text;
using System.Text.Json;
using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace CotiProjetoFinal.Infrastructure.Messaging
{
    public class RabbitMQProducer : IMessageProducer
    {
        private readonly RabbitMQSettings _settings;

        public RabbitMQProducer(IOptions<RabbitMQSettings> settings)
        {
            _settings = settings.Value;
        }

        public void PublicarProdutoCadastrado(ProdutoResponse produto)
        {
            PublicarProdutoCadastradoAsync(produto).GetAwaiter().GetResult();
        }

        private async Task PublicarProdutoCadastradoAsync(ProdutoResponse produto)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var json = JsonSerializer.Serialize(produto);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: _settings.QueueName,
                body: body);
        }
    }
}