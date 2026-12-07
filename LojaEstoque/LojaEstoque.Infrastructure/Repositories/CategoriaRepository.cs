using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Interfaces;
using LojaEstoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LojaEstoque.Infrastructure.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context) : base(context) { }

    public override async Task<IEnumerable<Categoria>> GetAllAsync() =>
        await _dbSet.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();

    public async Task<bool> ExisteNomeAsync(string nome, int? ignorarId = null) =>
        await _dbSet.AnyAsync(c => c.Nome.ToLower() == nome.ToLower() && c.Id != ignorarId);

    public async Task<bool> PossuiProdutosAsync(int categoriaId) =>
        await _context.Produtos.AnyAsync(p => p.CategoriaId == categoriaId);
}
