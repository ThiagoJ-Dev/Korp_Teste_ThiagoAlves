using FaturamentoService.Application.DTOs;
using FaturamentoService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FaturamentoService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotasController : ControllerBase
    {
        private readonly INotaService _service;

        public NotasController(INotaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Criar(NotaCreateDto dto)
        {
            try
            {
                var nota = await _service.CriarNota(dto);

                return StatusCode(201, new
                {
                    sucesso = true,
                    mensagem = "Nota criada com sucesso",
                    dados = nota
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    sucesso = false,
                    mensagem = ex.Message
                });
            }
        }

        [HttpPost("{id}/imprimir")]
        public async Task<IActionResult> Imprimir(int id)
        {
            var chave = Request.Headers["X-Idempotency-Key"].FirstOrDefault();

            if (string.IsNullOrEmpty(chave))
            {
                return BadRequest(new
                {
                    sucesso = false,
                    mensagem = "X-Idempotency-Key é obrigatório"
                });
            }

            try
            {
                await _service.ImprimirNota(id, chave);

                return Ok(new
                {
                    sucesso = true,
                    mensagem = "Nota impressa com sucesso"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    sucesso = false,
                    mensagem = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var notas = await _service.GetNotas();

                return Ok(new
                {
                    sucesso = true,
                    mensagem = "Notas listadas com sucesso",
                    dados = notas
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    sucesso = false,
                    mensagem = ex.Message
                });
            }
        }
    }
}