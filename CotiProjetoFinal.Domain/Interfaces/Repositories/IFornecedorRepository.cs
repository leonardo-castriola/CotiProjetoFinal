using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Repositories
{
    public interface IFornecedorRepository
    {
        void Adicionar(Fornecedor fornecedor);
        void Atualizar(Fornecedor fornecedor);
        void Excluir(Fornecedor fornecedor);
        List<Fornecedor> ObterTodos();
        Fornecedor? ObterPorId(Guid id);
        bool PossuiProdutos(Guid fornecedorId);
    }
}