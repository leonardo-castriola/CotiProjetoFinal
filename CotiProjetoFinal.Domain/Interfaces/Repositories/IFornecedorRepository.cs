using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Repositories
{
    public interface IFornecedorRepository
    {
        Task AdicionarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default);
        Task AtualizarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default);
        Task ExcluirAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default);
        Task<List<Fornecedor>> ObterTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default);
        Task<Fornecedor?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> PossuiProdutosAsync(Guid fornecedorId, CancellationToken cancellationToken = default);
    }
}
