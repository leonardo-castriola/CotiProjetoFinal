namespace CotiProjetoFinal.Infrastructure.Messaging
{
    public class NotificacaoCadastroMensagem
    {
        public string TipoEvento { get; set; } = "Produto";
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public string? NomeFornecedor { get; set; }
    }
}
