using CotiProjetoFinal.Application.DTOs.Produtos;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IProdutoAppService
    {
        Task<ProdutoResponse> CadastrarAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default);
        Task<ProdutoResponse?> AtualizarAsync(AtualizarProdutoRequest request, CancellationToken cancellationToken = default);
        Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<ProdutoResponse>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default);
        Task<ProdutoResponse?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
