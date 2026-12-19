using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Infrastructure.Email;
using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace CotiProjetoFinal.Infrastructure.Messaging
{
    public class ProdutoCadastradoConsumer : BackgroundService
    {
        private readonly RabbitMQSettings _rabbitSettings;
        private readonly EmailSettings _emailSettings;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProdutoCadastradoConsumer> _logger;
        private IConnection? _connection;
        private IChannel? _channel;

        public ProdutoCadastradoConsumer(
            IOptions<RabbitMQSettings> rabbitSettings,
            IOptions<EmailSettings> emailSettings,
            IServiceScopeFactory scopeFactory,
            ILogger<ProdutoCadastradoConsumer> logger)
        {
            _rabbitSettings = rabbitSettings.Value;
            _emailSettings = emailSettings.Value;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _rabbitSettings.HostName,
                Port = _rabbitSettings.Port,
                UserName = _rabbitSettings.UserName,
                Password = _rabbitSettings.Password
            };

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _connection = await factory.CreateConnectionAsync(stoppingToken);
                    _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);
                    break;
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Não foi possível conectar ao RabbitMQ. Nova tentativa em 5 segundos...");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }

            if (_channel is null) return;

            await _channel.QueueDeclareAsync(
                queue: _rabbitSettings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var produto = JsonSerializer.Deserialize<ProdutoResponse>(json);

                    if (produto is not null)
                    {
                        var assunto = $"Novo produto cadastrado: {produto.Nome}";
                        var corpo = $"Produto: {produto.Nome} | Preço: {produto.Preco:C} | Quantidade: {produto.Quantidade} | Fornecedor: {produto.NomeFornecedor}";

                        using var scope = _scopeFactory.CreateScope();
                        var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();
                        var logRepository = scope.ServiceProvider.GetRequiredService<IEmailLogRepository>();

                        await emailService.EnviarAsync(_emailSettings.DestinatarioPadrao, assunto, corpo);
                        await logRepository.RegistrarLogAsync(_emailSettings.DestinatarioPadrao, assunto, corpo, produto.Id, produto.Nome);

                        _logger.LogInformation("E-mail processado e log gravado no MongoDB para o produto {ProdutoId}.", produto.Id);
                    }

                    await _channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem da fila. Mensagem descartada com BasicNack.");
                    if (_channel is not null && _channel.IsOpen)
                    {
                        await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, cancellationToken: stoppingToken);
                    }
                }
            };

            await _channel.BasicConsumeAsync(
                queue: _rabbitSettings.QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_channel is not null)
                await _channel.DisposeAsync();

            if (_connection is not null)
                await _connection.DisposeAsync();

            await base.StopAsync(cancellationToken);
        }
    }
}