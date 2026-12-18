using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Infrastructure.MongoDB.Collections;
using CotiProjetoFinal.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CotiProjetoFinal.Infrastructure.MongoDB
{
    public class EmailLogRepository : IEmailLogRepository
    {
        private readonly IMongoCollection<EmailLogCollection> _collection;

        public EmailLogRepository(IOptions<MongoDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _collection = database.GetCollection<EmailLogCollection>(settings.Value.CollectionName);
        }

        public async Task RegistrarLogAsync(string destinatario, string assunto, string corpo, Guid produtoId, string nomeProduto)
        {
            var log = new EmailLogCollection
            {
                ProdutoId = produtoId,
                NomeProduto = nomeProduto,
                Destinatario = destinatario,
                Assunto = assunto,
                Corpo = corpo,
                DataEnvioUtc = DateTime.UtcNow
            };

            await _collection.InsertOneAsync(log);
        }
    }
}