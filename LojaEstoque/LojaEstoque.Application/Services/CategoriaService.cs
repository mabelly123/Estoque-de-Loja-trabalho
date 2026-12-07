using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Exceptions;
using LojaEstoque.Domain.Interfaces;

namespace LojaEstoque.Application.Services;

public class CategoriaService
{
    private readonly ICategoriaRepository _repo;

    public CategoriaService(ICategoriaRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Categoria>> ListarAsync() => _repo.GetAllAsync();

    public async Task<Categoria> ObterAsync(int id) =>
        await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Categoria não encontrada.");

    public async Task<Categoria> CriarAsync(Categoria categoria)
    {
        await ValidarAsync(categoria);
        categoria.DataCriacao = DateTime.Today;
        await _repo.AddAsync(categoria);
        return categoria;
    }

    public async Task AtualizarAsync(int id, Categoria dados)
    {
        var categoria = await ObterAsync(id);
        dados.Id = id;
        await ValidarAsync(dados);

        categoria.Nome = dados.Nome.Trim();
        categoria.Descricao = dados.Descricao;
        await _repo.UpdateAsync(categoria);
    }

    public async Task ExcluirAsync(int id)
    {
        var categoria = await ObterAsync(id);

        // regra: nao pode excluir categoria com produtos
        if (await _repo.PossuiProdutosAsync(id))
            throw new BusinessException("Não é possível excluir a categoria pois existem produtos vinculados a ela.");

        await _repo.DeleteAsync(categoria);
    }

    private async Task ValidarAsync(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nome))
            throw new BusinessException("O nome da categoria é obrigatório.");

        categoria.Nome = categoria.Nome.Trim();

        if (await _repo.ExisteNomeAsync(categoria.Nome, categoria.Id == 0 ? null : categoria.Id))
            throw new BusinessException("Já existe uma categoria com esse nome.");
    }
}
