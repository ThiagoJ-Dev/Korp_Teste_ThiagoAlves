using EstoqueService.Domain.Entities;

namespace EstoqueService.Infrastructure.Interfaces
{
    public interface IProdutoRepository
    {
        Task<List<Produto>> GetAll();
        Task<Produto> GetById(int id);
        Task Add(Produto produto);
        Task Update(Produto produto);
    }
}
