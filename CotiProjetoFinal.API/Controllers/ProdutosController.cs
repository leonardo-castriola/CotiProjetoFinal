using CotiProjetoFinal.Application.DTOs.Produtos;
using CotiProjetoFinal.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CotiProjetoFinal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoAppService _produtoAppService;

        public ProdutosController(IProdutoAppService produtoAppService)
        {
            _produtoAppService = produtoAppService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CriarProdutoRequest request, CancellationToken cancellationToken)
        {
            var response = await _produtoAppService.CadastrarAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] AtualizarProdutoRequest request, CancellationToken cancellationToken)
        {
            var response = await _produtoAppService.AtualizarAsync(request, cancellationToken);
            if (response is null) return NotFound(new { mensagem = "Produto não encontrado." });

            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var excluido = await _produtoAppService.ExcluirAsync(id, cancellationToken);
            if (!excluido) return NotFound(new { mensagem = "Produto não encontrado." });

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? busca = null,
            [FromQuery] int? pagina = null,
            [FromQuery] int? tamanho = null,
            CancellationToken cancellationToken = default)
        {
            var response = await _produtoAppService.ConsultarTodosAsync(busca, pagina, tamanho, cancellationToken);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var response = await _produtoAppService.ConsultarPorIdAsync(id, cancellationToken);
            if (response is null) return NotFound(new { mensagem = "Produto não encontrado." });

            return Ok(response);
        }
    }
}
