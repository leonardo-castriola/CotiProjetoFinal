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
        private readonly RabbitMQConnectionProvider _connectionProvider;
        private readonly RabbitMQSettings _settings;

        public RabbitMQProducer(
            RabbitMQConnectionProvider connectionProvider,
            IOptions<RabbitMQSettings> settings)
        {
            _connectionProvider = connectionProvider;
            _settings = settings.Value;
        }

        public async Task PublicarProdutoCadastradoAsync(ProdutoResponse produto, CancellationToken cancellationToken = default)
        {
            var connection = await _connectionProvider.ObterConexaoAsync(cancellationToken);
            await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await _connectionProvider.DeclararTopologiaAsync(channel, cancellationToken);

            var json = JsonSerializer.Serialize(produto);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = new BasicProperties
            {
                DeliveryMode = DeliveryModes.Persistent,
                ContentType = "application/json"
            };

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: _settings.QueueName,
                mandatory: false,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken);
        }
    }
}
