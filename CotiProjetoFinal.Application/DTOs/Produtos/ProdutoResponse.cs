namespace CotiProjetoFinal.Application.DTOs.Produtos
{
    public class ProdutoResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public Guid FornecedorId { get; set; }
        public string? NomeFornecedor { get; set; }
    }
}