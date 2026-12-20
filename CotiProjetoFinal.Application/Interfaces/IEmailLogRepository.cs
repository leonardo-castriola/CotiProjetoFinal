using CotiProjetoFinal.Application.DTOs.Logs;

namespace CotiProjetoFinal.Application.Interfaces
{
    public interface IEmailLogRepository
    {
        Task RegistrarLogAsync(string destinatario, string assunto, string corpo, Guid produtoId, string nomeProduto);
        Task<List<EmailLogResponse>> ConsultarRecentesAsync(int limite = 50, CancellationToken cancellationToken = default);
    }
}
