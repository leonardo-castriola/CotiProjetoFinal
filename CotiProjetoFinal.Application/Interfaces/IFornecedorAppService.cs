using CotiProjetoFinal.Application.DTOs.Fornecedores;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IFornecedorAppService
    {
        Task<FornecedorResponse> CadastrarAsync(CriarFornecedorRequest request, CancellationToken cancellationToken = default);
        Task<FornecedorResponse?> AtualizarAsync(AtualizarFornecedorRequest request, CancellationToken cancellationToken = default);
        Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<FornecedorResponse>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default);
        Task<FornecedorResponse?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
