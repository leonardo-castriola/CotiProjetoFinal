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
            var fornecedor = _fornecedorDomainService.ConsultarPorId(request.FornecedorId)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim(),
                Preco = request.Preco,
                Quantidade = request.Quantidade,
                FornecedorId = request.FornecedorId
            };

            _produtoDomainService.Cadastrar(produto);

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
            var produto = _produtoDomainService.ConsultarPorId(request.Id);
            if (produto is null) return null;

            var fornecedor = _fornecedorDomainService.ConsultarPorId(request.FornecedorId)
                ?? throw new KeyNotFoundException("Fornecedor informado não encontrado.");

            produto.Nome = request.Nome.Trim();
            produto.Preco = request.Preco;
            produto.Quantidade = request.Quantidade;
            produto.FornecedorId = request.FornecedorId;

            _produtoDomainService.Atualizar(produto);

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
            var produto = _produtoDomainService.ConsultarPorId(id);
            if (produto is null) return false;

            _produtoDomainService.Excluir(id);
            return true;
        }

        public List<ProdutoResponse> ConsultarTodos()
        {
            return _produtoDomainService.ConsultarTodos()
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
            var produto = _produtoDomainService.ConsultarPorId(id);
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
