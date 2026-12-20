using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Domain.Interfaces.Services;

namespace CotiProjetoFinal.Domain.Services
{
    public class FornecedorDomainService : IFornecedorDomainService
    {
        private readonly IFornecedorRepository _fornecedorRepository;

        public FornecedorDomainService(IFornecedorRepository fornecedorRepository)
        {
            _fornecedorRepository = fornecedorRepository;
        }

        public async Task CadastrarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(fornecedor.Nome))
                throw new ArgumentException("O nome do fornecedor é obrigatório.", nameof(fornecedor));

            fornecedor.Nome = fornecedor.Nome.Trim();
            await _fornecedorRepository.AdicionarAsync(fornecedor, cancellationToken);
        }

        public async Task AtualizarAsync(Fornecedor fornecedor, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(fornecedor.Nome))
                throw new ArgumentException("O nome do fornecedor é obrigatório.", nameof(fornecedor));

            var existente = await _fornecedorRepository.ObterPorIdAsync(fornecedor.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Fornecedor não encontrado.");

            existente.Nome = fornecedor.Nome.Trim();
            await _fornecedorRepository.AtualizarAsync(existente, cancellationToken);
        }

        public async Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var existente = await _fornecedorRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException("Fornecedor não encontrado.");

            if (await _fornecedorRepository.PossuiProdutosAsync(id, cancellationToken))
                throw new InvalidOperationException("Não é possível excluir um fornecedor que possui produtos vinculados.");

            await _fornecedorRepository.ExcluirAsync(existente, cancellationToken);
        }

        public Task<List<Fornecedor>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default)
        {
            return _fornecedorRepository.ObterTodosAsync(busca, pagina, tamanho, cancellationToken);
        }

        public Task<Fornecedor?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _fornecedorRepository.ObterPorIdAsync(id, cancellationToken);
        }
    }
}
