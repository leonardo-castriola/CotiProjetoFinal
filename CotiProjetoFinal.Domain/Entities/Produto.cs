namespace CotiProjetoFinal.Domain.Entities
{
    public class Produto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public Guid FornecedorId { get; set; }

        // Propriedade de navegação (Relacionamento N:1)
        public Fornecedor? Fornecedor { get; set; }
    }
}