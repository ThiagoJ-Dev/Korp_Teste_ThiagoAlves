using EstoqueService.Application.DTOs;
namespace EstoqueService.Application.Interfaces;

public interface IProdutoService
{
    Task<List<ProdutoResponseDto>> GetAll();
    Task<ProdutoResponseDto> Create(ProdutoCreateDto dto);
    Task BaixarEstoque(int produtoId, int quantidade);
    Task<ProdutoResponseDto> Update(int id, ProdutoCreateDto dto);
    Task<ProdutoResponseDto> GetById(int id);
}