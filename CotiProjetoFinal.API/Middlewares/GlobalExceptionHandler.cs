using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CotiProjetoFinal.API.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                KeyNotFoundException ex => (StatusCodes.Status404NotFound, "Recurso não encontrado", ex.Message),
                InvalidOperationException ex => (StatusCodes.Status409Conflict, "Conflito de regra de negócio", ex.Message),
                DbUpdateException => (StatusCodes.Status409Conflict, "Conflito de integridade no banco de dados", "A operação viola uma restrição de integridade referencial."),
                ArgumentException ex => (StatusCodes.Status400BadRequest, "Requisição inválida", ex.Message),
                _ => (StatusCodes.Status500InternalServerError, "Erro interno no servidor", "Ocorreu um erro inesperado ao processar a solicitação.")
            };

            if (statusCode >= 500)
                _logger.LogError(exception, "Erro não tratado na requisição {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
            else
                _logger.LogWarning(exception, "Erro de domínio/aplicação ({StatusCode}) em {Method} {Path}: {Message}", statusCode, httpContext.Request.Method, httpContext.Request.Path, detail);

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
