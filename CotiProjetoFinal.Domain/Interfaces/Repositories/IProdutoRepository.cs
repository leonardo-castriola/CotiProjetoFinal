using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Repositories
{
    public interface IProdutoRepository
    {
        void Adicionar(Produto produto);
        void Atualizar(Produto produto);
        void Excluir(Produto produto);
        List<Produto> ObterTodos();
        Produto? ObterPorId(Guid id);
    }
}