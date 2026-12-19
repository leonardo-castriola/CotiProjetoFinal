using CotiProjetoFinal.Application.DTOs.Produtos;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IMessageProducer
    {
        Task PublicarProdutoCadastradoAsync(ProdutoResponse produto, CancellationToken cancellationToken = default);
    }
}
