using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Services
{
    public interface IProdutoDomainService
    {
        Task CadastrarAsync(Produto produto, CancellationToken cancellationToken = default);
        Task AtualizarAsync(Produto produto, CancellationToken cancellationToken = default);
        Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<Produto>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default);
        Task<Produto?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
