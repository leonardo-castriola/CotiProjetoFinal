using CotiProjetoFinal.Infrastructure.Contexts;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CotiProjetoFinal.Infrastructure.HealthChecks
{
    public class SqlServerHealthCheck : IHealthCheck
    {
        private readonly DataContext _context;

        public SqlServerHealthCheck(DataContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var conectado = await _context.Database.CanConnectAsync(cancellationToken);
                return conectado
                    ? HealthCheckResult.Healthy("SQL Server acessível.")
                    : HealthCheckResult.Unhealthy("Não foi possível conectar ao SQL Server.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Falha ao verificar conexão com o SQL Server.", ex);
            }
        }
    }
}
