using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.DTOs.Produtos;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IMessageProducer
    {
        Task PublicarProdutoCadastradoAsync(ProdutoResponse produto, CancellationToken cancellationToken = default);
        Task PublicarFornecedorCadastradoAsync(FornecedorResponse fornecedor, CancellationToken cancellationToken = default);
    }
}
