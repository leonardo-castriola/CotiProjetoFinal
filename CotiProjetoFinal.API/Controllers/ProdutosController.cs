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
            try
            {
                var response = await _produtoAppService.CadastrarAsync(request, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] AtualizarProdutoRequest request)
        {
            try
            {
                var response = _produtoAppService.Atualizar(request);
                if (response is null) return NotFound(new { mensagem = "Produto não encontrado." });

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            var excluido = _produtoAppService.Excluir(id);
            if (!excluido) return NotFound(new { mensagem = "Produto não encontrado." });

            return NoContent();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var response = _produtoAppService.ConsultarTodos();
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var response = _produtoAppService.ConsultarPorId(id);
            if (response is null) return NotFound(new { mensagem = "Produto não encontrado." });

            return Ok(response);
        }
    }
}