using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Interfaces;
using LojaEstoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LojaEstoque.Infrastructure.Repositories;

public class ProdutoRepository : Repository<Produto>, IProdutoRepository
{
    public ProdutoRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Produto>> GetAllComCategoriaAsync() =>
        await _dbSet.AsNoTracking()
            .Include(p => p.Categoria)
            .OrderBy(p => p.Nome)
            .ToListAsync();

    public async Task<Produto?> GetByIdComCategoriaAsync(int id) =>
        await _dbSet.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
}
