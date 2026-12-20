namespace CotiProjetoFinal.Application.DTOs.Logs
{
    public class EmailLogResponse
    {
        public string? Id { get; set; }
        public string TipoEvento { get; set; } = "Produto";
        public Guid ProdutoId { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public string Destinatario { get; set; } = string.Empty;
        public string Assunto { get; set; } = string.Empty;
        public string Corpo { get; set; } = string.Empty;
        public DateTime DataEnvioUtc { get; set; }
    }
}
