using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CotiProjetoFinal.Infrastructure.MongoDB.Collections
{
    [BsonIgnoreExtraElements]
    public class EmailLogCollection
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string TipoEvento { get; set; } = "Produto";

        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid ProdutoId { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public string Destinatario { get; set; } = string.Empty;
        public string Assunto { get; set; } = string.Empty;
        public string Corpo { get; set; } = string.Empty;
        public DateTime DataEnvioUtc { get; set; } = DateTime.UtcNow;
    }
}
