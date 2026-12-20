using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CotiProjetoFinal.Infrastructure.MongoDB.Collections
{
    public class EmailLogCollection
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid ProdutoId { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public string Destinatario { get; set; } = string.Empty;
        public string Assunto { get; set; } = string.Empty;
        public string Corpo { get; set; } = string.Empty;
        public DateTime DataEnvioUtc { get; set; } = DateTime.UtcNow;
    }
}