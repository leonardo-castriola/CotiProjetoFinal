using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CotiProjetoFinal.Infrastructure.HealthChecks
{
    public class MongoDbHealthCheck : IHealthCheck
    {
        private readonly IMongoClient _mongoClient;
        private readonly MongoDBSettings _settings;

        public MongoDbHealthCheck(IMongoClient mongoClient, IOptions<MongoDBSettings> settings)
        {
            _mongoClient = mongoClient;
            _settings = settings.Value;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var database = _mongoClient.GetDatabase(_settings.DatabaseName);
                await database.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: cancellationToken);
                return HealthCheckResult.Healthy("MongoDB acessível.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Falha ao verificar conexão com o MongoDB.", ex);
            }
        }
    }
}
