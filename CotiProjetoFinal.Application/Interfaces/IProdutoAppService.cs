using CotiProjetoFinal.Application.DTOs.Produtos;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IProdutoAppService
    {
        ProdutoResponse Cadastrar(CriarProdutoRequest request);
        ProdutoResponse? Atualizar(AtualizarProdutoRequest request);
        bool Excluir(Guid id);
        List<ProdutoResponse> ConsultarTodos();
        ProdutoResponse? ConsultarPorId(Guid id);
    }
}