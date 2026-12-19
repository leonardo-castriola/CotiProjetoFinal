using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Services;

namespace CotiProjetoFinal.Application.Services
{
    public class FornecedorAppService : IFornecedorAppService
    {
        private readonly IFornecedorDomainService _fornecedorDomainService;

        public FornecedorAppService(IFornecedorDomainService fornecedorDomainService)
        {
            _fornecedorDomainService = fornecedorDomainService;
        }

        public FornecedorResponse Cadastrar(CriarFornecedorRequest request)
        {
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim()
            };

            _fornecedorDomainService.Cadastrar(fornecedor);

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }

        public FornecedorResponse? Atualizar(AtualizarFornecedorRequest request)
        {
            var fornecedor = _fornecedorDomainService.ConsultarPorId(request.Id);
            if (fornecedor is null) return null;

            fornecedor.Nome = request.Nome.Trim();
            _fornecedorDomainService.Atualizar(fornecedor);

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }

        public bool Excluir(Guid id)
        {
            var fornecedor = _fornecedorDomainService.ConsultarPorId(id);
            if (fornecedor is null) return false;

            _fornecedorDomainService.Excluir(id);
            return true;
        }

        public List<FornecedorResponse> ConsultarTodos()
        {
            return _fornecedorDomainService.ConsultarTodos()
                .Select(f => new FornecedorResponse
                {
                    Id = f.Id,
                    Nome = f.Nome
                })
                .ToList();
        }

        public FornecedorResponse? ConsultarPorId(Guid id)
        {
            var fornecedor = _fornecedorDomainService.ConsultarPorId(id);
            if (fornecedor is null) return null;

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }
    }
}
