using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Services;

namespace CotiProjetoFinal.Application.Services
{
    public class ProdutoAppService : IProdutoAppService
    {
        private readonly IProdutoDomainService _produtoDomainService;
        private readonly IFornecedorDomainService _fornecedorDomainService;
        private readonly IMessageProducer _messageProducer;

        public ProdutoAppService(
            IProdutoDomainService produtoDomainService,
            IFornecedorDomainService fornecedorDomainService,
            IMessageProducer messageProducer)
        {
            _produtoDomainService = produtoDomainService;
            _fornecedorDomainService = fornecedorDomainService;
            _messageProducer = messageProducer;
        }

        public async Task<ProdutoResponse> CadastrarAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default)
        {
            var fornecedor = await _fornecedorDomainService.ConsultarPorIdAsync(request.FornecedorId, cancellationToken)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim(),
                Preco = request.Preco,
                Quantidade = request.Quantidade,
                FornecedorId = request.FornecedorId
            };

            await _produtoDomainService.CadastrarAsync(produto, cancellationToken);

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

        public async Task<ProdutoResponse?> AtualizarAsync(AtualizarProdutoRequest request, CancellationToken cancellationToken = default)
        {
            var produto = await _produtoDomainService.ConsultarPorIdAsync(request.Id, cancellationToken);
            if (produto is null) return null;

            var fornecedor = await _fornecedorDomainService.ConsultarPorIdAsync(request.FornecedorId, cancellationToken)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            produto.Nome = request.Nome.Trim();
            produto.Preco = request.Preco;
            produto.Quantidade = request.Quantidade;
            produto.FornecedorId = request.FornecedorId;

            await _produtoDomainService.AtualizarAsync(produto, cancellationToken);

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

        public async Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var produto = await _produtoDomainService.ConsultarPorIdAsync(id, cancellationToken);
            if (produto is null) return false;

            await _produtoDomainService.ExcluirAsync(id, cancellationToken);
            return true;
        }

        public async Task<List<ProdutoResponse>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default)
        {
            var produtos = await _produtoDomainService.ConsultarTodosAsync(busca, pagina, tamanho, cancellationToken);
            return produtos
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

        public async Task<ProdutoResponse?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var produto = await _produtoDomainService.ConsultarPorIdAsync(id, cancellationToken);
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
