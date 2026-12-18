using System.ComponentModel.DataAnnotations;

namespace CotiProjetoFinal.Blazor.Models
{
    public class FornecedorModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome do fornecedor é obrigatório.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;
    }
}