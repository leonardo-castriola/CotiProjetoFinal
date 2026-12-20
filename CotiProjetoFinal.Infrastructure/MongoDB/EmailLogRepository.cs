using CotiProjetoFinal.Application.DTOs.Logs;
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

        public EmailLogRepository(IMongoClient mongoClient, IOptions<MongoDBSettings> settings)
        {
            var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
            _collection = database.GetCollection<EmailLogCollection>(settings.Value.CollectionName);
        }

        public async Task RegistrarLogAsync(string destinatario, string assunto, string corpo, Guid entidadeId, string nomeEntidade, string tipoEvento = "Produto")
        {
            var log = new EmailLogCollection
            {
                TipoEvento = tipoEvento,
                ProdutoId = entidadeId,
                NomeProduto = nomeEntidade,
                Destinatario = destinatario,
                Assunto = assunto,
                Corpo = corpo,
                DataEnvioUtc = DateTime.UtcNow
            };

            await _collection.InsertOneAsync(log);
        }

        public async Task<List<EmailLogResponse>> ConsultarRecentesAsync(int limite = 50, CancellationToken cancellationToken = default)
        {
            var limiteSeguro = Math.Clamp(limite, 1, 200);

            var docs = await _collection
                .Find(Builders<EmailLogCollection>.Filter.Empty)
                .SortByDescending(x => x.DataEnvioUtc)
                .Limit(limiteSeguro)
                .ToListAsync(cancellationToken);

            return docs.Select(d => new EmailLogResponse
            {
                Id = d.Id,
                TipoEvento = string.IsNullOrWhiteSpace(d.TipoEvento) ? "Produto" : d.TipoEvento,
                ProdutoId = d.ProdutoId,
                NomeProduto = d.NomeProduto,
                Destinatario = d.Destinatario,
                Assunto = d.Assunto,
                Corpo = d.Corpo,
                DataEnvioUtc = d.DataEnvioUtc
            }).ToList();
        }
    }
}
