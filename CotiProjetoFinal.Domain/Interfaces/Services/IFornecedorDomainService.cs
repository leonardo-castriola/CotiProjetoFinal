using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Services
{
    public interface IFornecedorDomainService
    {
        void Cadastrar(Fornecedor fornecedor);
        void Atualizar(Fornecedor fornecedor);
        void Excluir(Guid id);
        List<Fornecedor> ConsultarTodos();
        Fornecedor? ConsultarPorId(Guid id);
    }
}