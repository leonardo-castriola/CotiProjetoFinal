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

        public void Cadastrar(Fornecedor fornecedor)
        {
            if (string.IsNullOrWhiteSpace(fornecedor.Nome))
                throw new ArgumentException("O nome do fornecedor é obrigatório.", nameof(fornecedor));

            fornecedor.Nome = fornecedor.Nome.Trim();
            _fornecedorRepository.Adicionar(fornecedor);
        }

        public void Atualizar(Fornecedor fornecedor)
        {
            if (string.IsNullOrWhiteSpace(fornecedor.Nome))
                throw new ArgumentException("O nome do fornecedor é obrigatório.", nameof(fornecedor));

            var existente = _fornecedorRepository.ObterPorId(fornecedor.Id)
                ?? throw new KeyNotFoundException("Fornecedor não encontrado.");

            existente.Nome = fornecedor.Nome.Trim();
            _fornecedorRepository.Atualizar(existente);
        }

        public void Excluir(Guid id)
        {
            var existente = _fornecedorRepository.ObterPorId(id)
                ?? throw new KeyNotFoundException("Fornecedor não encontrado.");

            if (_fornecedorRepository.PossuiProdutos(id))
                throw new InvalidOperationException("Não é possível excluir um fornecedor que possui produtos vinculados.");

            _fornecedorRepository.Excluir(existente);
        }

        public List<Fornecedor> ConsultarTodos()
        {
            return _fornecedorRepository.ObterTodos();
        }

        public Fornecedor? ConsultarPorId(Guid id)
        {
            return _fornecedorRepository.ObterPorId(id);
        }
    }
}
