using System.Text;
using System.Text.Json;
using CotiProjetoFinal.Application.DTOs.Fornecedores;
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

        public Task PublicarProdutoCadastradoAsync(ProdutoResponse produto, CancellationToken cancellationToken = default)
        {
            var mensagem = new NotificacaoCadastroMensagem
            {
                TipoEvento = "Produto",
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Quantidade = produto.Quantidade,
                NomeFornecedor = produto.NomeFornecedor
            };

            return PublicarMensagemAsync(mensagem, cancellationToken);
        }

        public Task PublicarFornecedorCadastradoAsync(FornecedorResponse fornecedor, CancellationToken cancellationToken = default)
        {
            var mensagem = new NotificacaoCadastroMensagem
            {
                TipoEvento = "Fornecedor",
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };

            return PublicarMensagemAsync(mensagem, cancellationToken);
        }

        private async Task PublicarMensagemAsync(NotificacaoCadastroMensagem mensagem, CancellationToken cancellationToken)
        {
            var connection = await _connectionProvider.ObterConexaoAsync(cancellationToken);
            await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await _connectionProvider.DeclararTopologiaAsync(channel, cancellationToken);

            var json = JsonSerializer.Serialize(mensagem);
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
