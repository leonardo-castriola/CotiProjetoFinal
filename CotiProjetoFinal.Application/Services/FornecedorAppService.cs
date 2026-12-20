using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Services;

namespace CotiProjetoFinal.Application.Services
{
    public class FornecedorAppService : IFornecedorAppService
    {
        private readonly IFornecedorDomainService _fornecedorDomainService;
        private readonly IMessageProducer _messageProducer;

        public FornecedorAppService(
            IFornecedorDomainService fornecedorDomainService,
            IMessageProducer messageProducer)
        {
            _fornecedorDomainService = fornecedorDomainService;
            _messageProducer = messageProducer;
        }

        public async Task<FornecedorResponse> CadastrarAsync(CriarFornecedorRequest request, CancellationToken cancellationToken = default)
        {
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim()
            };

            await _fornecedorDomainService.CadastrarAsync(fornecedor, cancellationToken);

            var response = new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };

            await _messageProducer.PublicarFornecedorCadastradoAsync(response, cancellationToken);

            return response;
        }

        public async Task<FornecedorResponse?> AtualizarAsync(AtualizarFornecedorRequest request, CancellationToken cancellationToken = default)
        {
            var fornecedor = await _fornecedorDomainService.ConsultarPorIdAsync(request.Id, cancellationToken);
            if (fornecedor is null) return null;

            fornecedor.Nome = request.Nome.Trim();
            await _fornecedorDomainService.AtualizarAsync(fornecedor, cancellationToken);

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }

        public async Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var fornecedor = await _fornecedorDomainService.ConsultarPorIdAsync(id, cancellationToken);
            if (fornecedor is null) return false;

            await _fornecedorDomainService.ExcluirAsync(id, cancellationToken);
            return true;
        }

        public async Task<List<FornecedorResponse>> ConsultarTodosAsync(string? busca = null, int? pagina = null, int? tamanho = null, CancellationToken cancellationToken = default)
        {
            var fornecedores = await _fornecedorDomainService.ConsultarTodosAsync(busca, pagina, tamanho, cancellationToken);
            return fornecedores
                .Select(f => new FornecedorResponse
                {
                    Id = f.Id,
                    Nome = f.Nome
                })
                .ToList();
        }

        public async Task<FornecedorResponse?> ConsultarPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var fornecedor = await _fornecedorDomainService.ConsultarPorIdAsync(id, cancellationToken);
            if (fornecedor is null) return null;

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }
    }
}
