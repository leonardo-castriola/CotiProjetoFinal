using CotiProjetoFinal.Application.DTOs.Produtos;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IProdutoAppService
    {
        Task<ProdutoResponse> CadastrarAsync(CriarProdutoRequest request, CancellationToken cancellationToken = default);
        ProdutoResponse? Atualizar(AtualizarProdutoRequest request);
        bool Excluir(Guid id);
        List<ProdutoResponse> ConsultarTodos();
        ProdutoResponse? ConsultarPorId(Guid id);
    }
}