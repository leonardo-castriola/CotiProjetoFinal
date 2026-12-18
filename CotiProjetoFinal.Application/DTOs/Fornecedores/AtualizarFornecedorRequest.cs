using System.ComponentModel.DataAnnotations;

namespace CotiProjetoFinal.Application.DTOs.Fornecedores
{
    public class AtualizarFornecedorRequest
    {
        [Required(ErrorMessage = "O Id do fornecedor é obrigatório.")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome do fornecedor é obrigatório.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;
    }
}