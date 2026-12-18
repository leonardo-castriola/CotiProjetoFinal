using System.ComponentModel.DataAnnotations;

namespace CotiProjetoFinal.Blazor.Models
{
    public class ProdutoModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
        public int Quantidade { get; set; }

        [Required(ErrorMessage = "Selecione um fornecedor.")]
        public Guid FornecedorId { get; set; }

        public string? NomeFornecedor { get; set; }
    }
}