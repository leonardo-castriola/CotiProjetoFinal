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

        public void Cadastrar(Produto produto)
        {
            ValidarProduto(produto);

            var fornecedor = _fornecedorRepository.ObterPorId(produto.FornecedorId)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            produto.Nome = produto.Nome.Trim();
            produto.Fornecedor = fornecedor;
            _produtoRepository.Adicionar(produto);
        }

        public void Atualizar(Produto produto)
        {
            ValidarProduto(produto);

            var existente = _produtoRepository.ObterPorId(produto.Id)
                ?? throw new KeyNotFoundException("Produto não encontrado.");

            _ = _fornecedorRepository.ObterPorId(produto.FornecedorId)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            existente.Nome = produto.Nome.Trim();
            existente.Preco = produto.Preco;
            existente.Quantidade = produto.Quantidade;
            existente.FornecedorId = produto.FornecedorId;

            _produtoRepository.Atualizar(existente);
        }

        public void Excluir(Guid id)
        {
            var existente = _produtoRepository.ObterPorId(id)
                ?? throw new KeyNotFoundException("Produto não encontrado.");

            _produtoRepository.Excluir(existente);
        }

        public List<Produto> ConsultarTodos()
        {
            return _produtoRepository.ObterTodos();
        }

        public Produto? ConsultarPorId(Guid id)
        {
            return _produtoRepository.ObterPorId(id);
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
