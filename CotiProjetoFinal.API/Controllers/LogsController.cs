using CotiProjetoFinal.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CotiProjetoFinal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly IEmailLogRepository _emailLogRepository;

        public LogsController(IEmailLogRepository emailLogRepository)
        {
            _emailLogRepository = emailLogRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentes([FromQuery] int limite = 50, CancellationToken cancellationToken = default)
        {
            var logs = await _emailLogRepository.ConsultarRecentesAsync(limite, cancellationToken);
            return Ok(logs);
        }
    }
}
