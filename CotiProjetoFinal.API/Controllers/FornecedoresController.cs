using CotiProjetoFinal.Application.DTOs.Fornecedores;
using CotiProjetoFinal.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        public IActionResult Post([FromBody] CriarFornecedorRequest request)
        {
            var response = _fornecedorAppService.Cadastrar(request);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut]
        public IActionResult Put([FromBody] AtualizarFornecedorRequest request)
        {
            var response = _fornecedorAppService.Atualizar(request);
            if (response is null) return NotFound(new { mensagem = "Fornecedor não encontrado." });

            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                var excluido = _fornecedorAppService.Excluir(id);
                if (!excluido) return NotFound(new { mensagem = "Fornecedor não encontrado." });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Não é possível excluir um fornecedor que possui produtos vinculados." });
            }
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var response = _fornecedorAppService.ConsultarTodos();
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var response = _fornecedorAppService.ConsultarPorId(id);
            if (response is null) return NotFound(new { mensagem = "Fornecedor não encontrado." });

            return Ok(response);
        }
    }
}