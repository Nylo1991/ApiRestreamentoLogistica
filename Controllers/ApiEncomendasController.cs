using ApiRestreamentoLogistica.Models;
using ApiRestreamentoLogistica.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiRestreamentoLogistica.Controllers
{
    /// <summary>
    /// Controller responsável por gerenciar encomendas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EncomendaController : ControllerBase
    {
        private readonly EncomendaService _service;

        public EncomendaController(EncomendaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var encomendas = await _service.Listar();
            return Ok(encomendas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var encomenda = await _service.ObterPorId(id);

            if (encomenda == null)
                return NotFound();

            return Ok(encomenda);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Encomenda encomenda)
        {
            await _service.Criar(encomenda);
            return CreatedAtAction(nameof(GetById), new { id = encomenda.Id }, encomenda);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Encomenda encomenda)
        {
            if (id != encomenda.Id)
                return BadRequest();

            var existente = await _service.ObterPorId(id);
            if (existente == null)
                return NotFound();

            await _service.Atualizar(encomenda);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existente = await _service.ObterPorId(id);
            if (existente == null)
                return NotFound();

            await _service.Deletar(id);
            return NoContent();
        }
    }
}