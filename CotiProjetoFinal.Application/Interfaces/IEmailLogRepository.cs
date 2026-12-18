namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IEmailLogRepository
    {
        Task RegistrarLogAsync(string destinatario, string assunto, string corpo, Guid produtoId, string nomeProduto);
    }
}