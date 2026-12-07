using LojaEstoque.Domain.Entities;

namespace LojaEstoque.Domain.Interfaces;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<IEnumerable<Produto>> GetAllComCategoriaAsync();
    Task<Produto?> GetByIdComCategoriaAsync(int id);
}
