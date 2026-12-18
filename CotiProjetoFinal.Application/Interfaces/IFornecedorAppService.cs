using CotiProjetoFinal.Application.DTOs.Fornecedores;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IFornecedorAppService
    {
        FornecedorResponse Cadastrar(CriarFornecedorRequest request);
        FornecedorResponse? Atualizar(AtualizarFornecedorRequest request);
        bool Excluir(Guid id);
        List<FornecedorResponse> ConsultarTodos();
        FornecedorResponse? ConsultarPorId(Guid id);
    }
}