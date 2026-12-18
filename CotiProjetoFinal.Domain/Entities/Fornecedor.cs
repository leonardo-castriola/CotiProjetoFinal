namespace CotiProjetoFinal.Domain.Entities
{
    public class Fornecedor
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        // Relacionamento 1:N (Um fornecedor possui muitos produtos)
        public ICollection<Produto>? Produtos { get; set; }
    }
}