using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Repositories
{
    public interface IProdutoRepository
    {
        Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default);
        Task AtualizarAsync(Produto produto, CancellationToken cancellationToken = default);
        Task ExcluirAsync(Produto produto, CancellationToken cancellationToken = default);
        Task<List<Produto>> ObterTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default);
        Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
