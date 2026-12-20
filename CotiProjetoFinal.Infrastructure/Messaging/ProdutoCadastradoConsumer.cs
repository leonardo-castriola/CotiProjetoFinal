using System.Text;
using System.Text.Json;
using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Infrastructure.Email;
using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CotiProjetoFinal.Infrastructure.Messaging
{
    public class ProdutoCadastradoConsumer : BackgroundService
    {
        private readonly RabbitMQConnectionProvider _connectionProvider;
        private readonly RabbitMQSettings _rabbitSettings;
        private readonly EmailSettings _emailSettings;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProdutoCadastradoConsumer> _logger;
        private readonly ResiliencePipeline _retryPipeline;
        private IChannel? _channel;

        public ProdutoCadastradoConsumer(
            RabbitMQConnectionProvider connectionProvider,
            IOptions<RabbitMQSettings> rabbitSettings,
            IOptions<EmailSettings> emailSettings,
            IServiceScopeFactory scopeFactory,
            ILogger<ProdutoCadastradoConsumer> logger)
        {
            _connectionProvider = connectionProvider;
            _rabbitSettings = rabbitSettings.Value;
            _emailSettings = emailSettings.Value;
            _scopeFactory = scopeFactory;
            _logger = logger;

            // Política Polly: 3 retentativas com backoff exponencial (1s, 2s, 4s) antes de enviar à DLQ
            _retryPipeline = new ResiliencePipelineBuilder()
                .AddRetry(new RetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    BackoffType = DelayBackoffType.Exponential,
                    Delay = TimeSpan.FromSeconds(1),
                    OnRetry = args =>
                    {
                        _logger.LogWarning(
                            args.Outcome.Exception,
                            "Tentativa {Tentativa}/3 falhou ao processar mensagem da fila. Aguardando {Delay}s...",
                            args.AttemptNumber + 1,
                            args.RetryDelay.TotalSeconds);
                        return ValueTask.CompletedTask;
                    }
                })
                .Build();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var connection = await _connectionProvider.ObterConexaoAsync(stoppingToken);
                    _channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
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

            await _connectionProvider.DeclararTopologiaAsync(_channel, stoppingToken);

            // Controle de vazão: limita a 10 mensagens simultâneas por consumer
            await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 10, global: false, cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var mensagem = JsonSerializer.Deserialize<NotificacaoCadastroMensagem>(json);

                    if (mensagem is not null)
                    {
                        var ehFornecedor = string.Equals(mensagem.TipoEvento, "Fornecedor", StringComparison.OrdinalIgnoreCase);
                        var tipoEvento = ehFornecedor ? "Fornecedor" : "Produto";

                        var assunto = ehFornecedor
                            ? $"Novo fornecedor cadastrado: {mensagem.Nome}"
                            : $"Novo produto cadastrado: {mensagem.Nome}";

                        var corpo = ehFornecedor
                            ? $"Fornecedor: {mensagem.Nome} | ID: {mensagem.Id}"
                            : $"Produto: {mensagem.Nome} | Preço: {mensagem.Preco:C} | Quantidade: {mensagem.Quantidade} | Fornecedor: {mensagem.NomeFornecedor}";

                        await _retryPipeline.ExecuteAsync(async ct =>
                        {
                            using var scope = _scopeFactory.CreateScope();
                            var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();
                            var logRepository = scope.ServiceProvider.GetRequiredService<IEmailLogRepository>();

                            await emailService.EnviarAsync(_emailSettings.DestinatarioPadrao, assunto, corpo);
                            await logRepository.RegistrarLogAsync(_emailSettings.DestinatarioPadrao, assunto, corpo, mensagem.Id, mensagem.Nome, tipoEvento);
                        }, stoppingToken);

                        _logger.LogInformation("E-mail processado e log gravado no MongoDB para {TipoEvento} {EntidadeId}.", tipoEvento, mensagem.Id);
                    }

                    await _channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Falha definitiva após retentativas Polly. Encaminhando mensagem para a DLQ ({DlqName}).", _rabbitSettings.DeadLetterQueueName);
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

            await base.StopAsync(cancellationToken);
        }
    }
}
