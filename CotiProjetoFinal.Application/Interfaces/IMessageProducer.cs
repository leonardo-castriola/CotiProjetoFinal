using CotiProjetoFinal.Application.DTOs.Produtos;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IMessageProducer
    {
        void PublicarProdutoCadastrado(ProdutoResponse produto);
    }
}