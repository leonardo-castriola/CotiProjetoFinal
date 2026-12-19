using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Interfaces;
using CotiProjetoFinal.Domain.Entities;
using CotiProjetoFinal.Domain.Interfaces.Repositories;

namespace CotiProjetoFinal.Application.Services
{
    public class FornecedorAppService : IFornecedorAppService
    {
        private readonly IFornecedorRepository _fornecedorRepository;

        public FornecedorAppService(IFornecedorRepository fornecedorRepository)
        {
            _fornecedorRepository = fornecedorRepository;
        }

        public FornecedorResponse Cadastrar(CriarFornecedorRequest request)
        {
            var fornecedor = new Fornecedor
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim()
            };

            _fornecedorRepository.Adicionar(fornecedor);

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }

        public FornecedorResponse? Atualizar(AtualizarFornecedorRequest request)
        {
            var fornecedor = _fornecedorRepository.ObterPorId(request.Id);
            if (fornecedor is null) return null;

            fornecedor.Nome = request.Nome.Trim();
            _fornecedorRepository.Atualizar(fornecedor);

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }

        public bool Excluir(Guid id)
        {
            var fornecedor = _fornecedorRepository.ObterPorId(id);
            if (fornecedor is null) return false;

            if (_fornecedorRepository.PossuiProdutos(id))
                throw new InvalidOperationException("Não é possível excluir um fornecedor que possui produtos vinculados.");

            _fornecedorRepository.Excluir(fornecedor);
            return true;
        }

        public List<FornecedorResponse> ConsultarTodos()
        {
            return _fornecedorRepository.ObterTodos()
                .Select(f => new FornecedorResponse
                {
                    Id = f.Id,
                    Nome = f.Nome
                })
                .ToList();
        }

        public FornecedorResponse? ConsultarPorId(Guid id)
        {
            var fornecedor = _fornecedorRepository.ObterPorId(id);
            if (fornecedor is null) return null;

            return new FornecedorResponse
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome
            };
        }
    }
}