using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Services
{
    public interface IFornecedorDomainService
    {
        Task CadastrarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default);
        Task AtualizarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default);
        Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<Fornecedor>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default);
        Task<Fornecedor?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
