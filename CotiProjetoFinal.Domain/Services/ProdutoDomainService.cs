using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;
using CotiProjetoFinal.Domain.Interfaces.Services;

namespace CotiProjetoFinal.Domain.Services
{
    public class ProdutoDomainService : IProdutoDomainService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IFornecedorRepository _fornecedorRepository;

        public ProdutoDomainService(
            IProdutoRepository produtoRepository,
            IFornecedorRepository fornecedorRepository)
        {
            _produtoRepository = produtoRepository;
            _fornecedorRepository = fornecedorRepository;
        }

        public async Task CadastrarAsync(Produto produto, CancellationToken cancellationToken = default)
        {
            ValidarProduto(produto);

            var fornecedor = await _fornecedorRepository.ObterPorIdAsync(produto.FornecedorId, cancellationToken)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            produto.Nome = produto.Nome.Trim();
            produto.Fornecedor = fornecedor;
            await _produtoRepository.AdicionarAsync(produto, cancellationToken);
        }

        public async Task AtualizarAsync(Produto produto, CancellationToken cancellationToken = default)
        {
            ValidarProduto(produto);

            var existente = await _produtoRepository.ObterPorIdAsync(produto.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Produto não encontrado.");

            _ = await _fornecedorRepository.ObterPorIdAsync(produto.FornecedorId, cancellationToken)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            existente.Nome = produto.Nome.Trim();
            existente.Preco = produto.Preco;
            existente.Quantidade = produto.Quantidade;
            existente.FornecedorId = produto.FornecedorId;

            await _produtoRepository.AtualizarAsync(existente, cancellationToken);
        }

        public async Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var existente = await _produtoRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException("Produto não encontrado.");

            await _produtoRepository.ExcluirAsync(existente, cancellationToken);
        }

        public Task<List<Produto>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default)
        {
            return _produtoRepository.ObterTodosAsync(busca, pagina, tamanho, cancellationToken);
        }

        public Task<Produto?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _produtoRepository.ObterPorIdAsync(id, cancellationToken);
        }

        private static void ValidarProduto(Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Nome))
                throw new ArgumentException("O nome do produto é obrigatório.", nameof(produto));

            if (produto.Preco <= 0)
                throw new ArgumentOutOfRangeException(nameof(produto), "O preço do produto deve ser maior que zero.");

            if (produto.Quantidade < 0)
                throw new ArgumentOutOfRangeException(nameof(produto), "A quantidade do produto não pode ser negativa.");
        }
    }
}
