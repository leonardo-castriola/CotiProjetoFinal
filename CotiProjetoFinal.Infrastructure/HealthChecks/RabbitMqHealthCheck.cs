using CotiProjetoFinal.Infrastructure.Messaging;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CotiProjetoFinal.Infrastructure.HealthChecks
{
    public class RabbitMqHealthCheck : IHealthCheck
    {
        private readonly RabbitMQConnectionProvider _connectionProvider;

        public RabbitMqHealthCheck(RabbitMQConnectionProvider connectionProvider)
        {
            _connectionProvider = connectionProvider;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var connection = await _connectionProvider.ObterConexaoAsync(cancellationToken);
                return connection.IsOpen
                    ? HealthCheckResult.Healthy("RabbitMQ / CloudAMQP conectado.")
                    : HealthCheckResult.Unhealthy("Conexão com RabbitMQ está fechada.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Falha ao verificar conexão com o RabbitMQ.", ex);
            }
        }
    }
}
