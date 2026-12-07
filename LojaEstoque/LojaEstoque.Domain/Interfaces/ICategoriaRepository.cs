using LojaEstoque.Domain.Entities;

namespace LojaEstoque.Domain.Interfaces;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<bool> ExisteNomeAsync(string nome, int? ignorarId = null);
    Task<bool> PossuiProdutosAsync(int categoriaId);
}
