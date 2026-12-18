using CotiProjetoFinal.Domain.Entities;

namespace CotiProjetoFinal.Domain.Interfaces.Services
{
    public interface IProdutoDomainService
    {
        void Cadastrar(Produto produto);
        void Atualizar(Produto produto);
        void Excluir(Guid id);
        List<Produto> ConsultarTodos();
        Produto? ConsultarPorId(Guid id);
    }
}