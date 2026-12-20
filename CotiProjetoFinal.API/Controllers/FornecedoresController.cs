using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CotiProjetoFinal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FornecedoresController : ControllerBase
    {
        private readonly IFornecedorAppService _fornecedorAppService;

        public FornecedoresController(IFornecedorAppService fornecedorAppService)
        {
            _fornecedorAppService = fornecedorAppService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CriarFornecedorRequest request, CancellationToken cancellationToken)
        {
            var response = await _fornecedorAppService.CadastrarAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] AtualizarFornecedorRequest request, CancellationToken cancellationToken)
        {
            var response = await _fornecedorAppService.AtualizarAsync(request, cancellationToken);
            if (response is null) return NotFound(new { mensagem = "Fornecedor não encontrado." });

            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var excluido = await _fornecedorAppService.ExcluirAsync(id, cancellationToken);
            if (!excluido) return NotFound(new { mensagem = "Fornecedor não encontrado." });

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? busca = null,
            [FromQuery] int? pagina = null,
            [FromQuery] int? tamanho = null,
            CancellationToken cancellationToken = default)
        {
            var response = await _fornecedorAppService.ConsultarTodosAsync(busca, pagina, tamanho, cancellationToken);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var response = await _fornecedorAppService.ConsultarPorIdAsync(id, cancellationToken);
            if (response is null) return NotFound(new { mensagem = "Fornecedor não encontrado." });

            return Ok(response);
        }
    }
}
