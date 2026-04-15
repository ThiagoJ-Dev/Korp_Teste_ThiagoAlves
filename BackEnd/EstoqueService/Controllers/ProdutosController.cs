using Microsoft.AspNetCore.Mvc;
using EstoqueService.Application.DTOs;
using EstoqueService.Application.Interfaces;

namespace EstoqueService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var produtos = await _service.GetAll();

            return Ok(new
            {
                sucesso = true,
                mensagem = "Produtos listados com sucesso",
                dados = produtos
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

    [HttpPost]
    public async Task<IActionResult> Create(ProdutoCreateDto dto)
    {
        try
        {
            var result = await _service.Create(dto);

            return StatusCode(201, new
            {
                sucesso = true,
                mensagem = "Produto criado com sucesso",
                dados = result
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

    [HttpPost("baixar")]
    public async Task<IActionResult> BaixarEstoque(int produtoId, int quantidade)
    {
        try
        {
            await _service.BaixarEstoque(produtoId, quantidade);

            return Ok(new
            {
                sucesso = true,
                mensagem = "Estoque atualizado com sucesso"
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

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProdutoCreateDto dto)
    {
        try
        {
            var produto = await _service.Update(id, dto);

            return Ok(new
            {
                sucesso = true,
                mensagem = "Produto atualizado com sucesso",
                dados = produto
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
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var produto = await _service.GetById(id);

        return Ok(new
        {
            sucesso = true,
            dados = produto
        });
    }
}