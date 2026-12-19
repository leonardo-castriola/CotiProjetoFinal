using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace CotiProjetoFinal.Infrastructure.Messaging
{
    public class RabbitMQConnectionProvider : IAsyncDisposable
    {
        private readonly RabbitMQSettings _settings;
        private readonly SemaphoreSlim _semaphore = new(1, 1);
        private IConnection? _connection;

        public RabbitMQConnectionProvider(IOptions<RabbitMQSettings> settings)
        {
            _settings = settings.Value;
        }

        public ConnectionFactory CriarConnectionFactory()
        {
            var factory = new ConnectionFactory();

            if (!string.IsNullOrWhiteSpace(_settings.Uri))
            {
                factory.Uri = new Uri(_settings.Uri);
            }
            else
            {
                factory.HostName = _settings.HostName;
                factory.Port = _settings.Port;
                factory.UserName = _settings.UserName;
                factory.Password = _settings.Password;
            }

            return factory;
        }

        public async Task<IConnection> ObterConexaoAsync(CancellationToken cancellationToken = default)
        {
            if (_connection is { IsOpen: true })
                return _connection;

            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                if (_connection is { IsOpen: true })
                    return _connection;

                if (_connection is not null)
                    await _connection.DisposeAsync();

                var factory = CriarConnectionFactory();
                _connection = await factory.CreateConnectionAsync(cancellationToken);
                return _connection;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task DeclararTopologiaAsync(IChannel channel, CancellationToken cancellationToken = default)
        {
            // Exchange e fila de Dead Letter (DLX / DLQ)
            await channel.ExchangeDeclareAsync(
                exchange: _settings.DeadLetterExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            await channel.QueueDeclareAsync(
                queue: _settings.DeadLetterQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            await channel.QueueBindAsync(
                queue: _settings.DeadLetterQueueName,
                exchange: _settings.DeadLetterExchangeName,
                routingKey: _settings.DeadLetterQueueName,
                arguments: null,
                cancellationToken: cancellationToken);

            // Fila principal vinculada à DLX para encaminhar mensagens com Nack (requeue: false)
            var argumentosFilaPrincipal = new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = _settings.DeadLetterExchangeName,
                ["x-dead-letter-routing-key"] = _settings.DeadLetterQueueName
            };

            await channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: argumentosFilaPrincipal,
                cancellationToken: cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }

            _semaphore.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
