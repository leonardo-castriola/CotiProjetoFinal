using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;

namespace CotiProjetoFinal.Application.Services
{
    public class ProdutoAppService : IProdutoAppService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IFornecedorRepository _fornecedorRepository;
        private readonly IMessageProducer _messageProducer;

        public ProdutoAppService(
            IProdutoRepository produtoRepository,
            IFornecedorRepository fornecedorRepository,
            IMessageProducer messageProducer)
        {
            _produtoRepository = produtoRepository;
            _fornecedorRepository = fornecedorRepository;
            _messageProducer = messageProducer;
        }

        public async Task<ProdutoResponse> CadastrarAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default)
        {
            var fornecedor = _fornecedorRepository.ObterPorId(request.FornecedorId)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim(),
                Preco = request.Preco,
                Quantidade = request.Quantidade,
                FornecedorId = request.FornecedorId
            };

            _produtoRepository.Adicionar(produto);

            var response = new ProdutoResponse
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Quantidade = produto.Quantidade,
                FornecedorId = produto.FornecedorId,
                NomeFornecedor = fornecedor.Nome
            };

            await _messageProducer.PublicarProdutoCadastradoAsync(response, cancellationToken);

            return response;
        }

        public ProdutoResponse? Atualizar(AtualizarProdutoRequest request)
        {
            var produto = _produtoRepository.ObterPorId(request.Id);
            if (produto is null) return null;

            var fornecedor = _fornecedorRepository.ObterPorId(request.FornecedorId)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            produto.Nome = request.Nome.Trim();
            produto.Preco = request.Preco;
            produto.Quantidade = request.Quantidade;
            produto.FornecedorId = request.FornecedorId;

            _produtoRepository.Atualizar(produto);

            return new ProdutoResponse
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Quantidade = produto.Quantidade,
                FornecedorId = produto.FornecedorId,
                NomeFornecedor = fornecedor.Nome
            };
        }

        public bool Excluir(Guid id)
        {
            var produto = _produtoRepository.ObterPorId(id);
            if (produto is null) return false;

            _produtoRepository.Excluir(produto);
            return true;
        }

        public List<ProdutoResponse> ConsultarTodos()
        {
            return _produtoRepository.ObterTodos()
                .Select(p => new ProdutoResponse
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Preco = p.Preco,
                    Quantidade = p.Quantidade,
                    FornecedorId = p.FornecedorId,
                    NomeFornecedor = p.Fornecedor?.Nome
                })
                .ToList();
        }

        public ProdutoResponse? ConsultarPorId(Guid id)
        {
            var produto = _produtoRepository.ObterPorId(id);
            if (produto is null) return null;

            return new ProdutoResponse
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Quantidade = produto.Quantidade,
                FornecedorId = produto.FornecedorId,
                NomeFornecedor = produto.Fornecedor?.Nome
            };
        }
    }
}