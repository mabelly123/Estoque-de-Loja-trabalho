using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Exceptions;
using LojaEstoque.Domain.Interfaces;

namespace LojaEstoque.Application.Services;

public class ProdutoService
{
    private readonly IProdutoRepository _repo;
    private readonly ICategoriaRepository _categoriaRepo;

    public ProdutoService(IProdutoRepository repo, ICategoriaRepository categoriaRepo)
    {
        _repo = repo;
        _categoriaRepo = categoriaRepo;
    }

    public Task<IEnumerable<Produto>> ListarAsync() => _repo.GetAllComCategoriaAsync();

    public async Task<Produto> ObterAsync(int id) =>
        await _repo.GetByIdComCategoriaAsync(id) ?? throw new NotFoundException("Produto não encontrado.");

    public async Task<Produto> CriarAsync(Produto produto)
    {
        if (produto.DataCadastro == default)
            produto.DataCadastro = DateTime.Today;

        // regra: nao aceita data retroativa no cadastro
        if (produto.DataCadastro.Date < DateTime.Today)
            throw new BusinessException("A data de cadastro não pode ser anterior à data atual.");

        await ValidarAsync(produto);
        produto.Categoria = null;
        await _repo.AddAsync(produto);
        return produto;
    }

    public async Task AtualizarAsync(int id, Produto dados)
    {
        var produto = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Produto não encontrado.");
        await ValidarAsync(dados);

        // data de cadastro nao muda na edicao
        produto.Nome = dados.Nome.Trim();
        produto.Preco = dados.Preco;
        produto.Quantidade = dados.Quantidade;
        produto.CategoriaId = dados.CategoriaId;

        await _repo.UpdateAsync(produto);
    }

    public async Task ExcluirAsync(int id)
    {
        var produto = await ObterAsync(id);
        await _repo.DeleteAsync(produto);
    }

    private async Task ValidarAsync(Produto produto)
    {
        if (string.IsNullOrWhiteSpace(produto.Nome))
            throw new BusinessException("O nome do produto é obrigatório.");

        // regra: valores limites
        if (produto.Preco <= 0)
            throw new BusinessException("O preço deve ser maior que zero.");

        if (produto.Quantidade < 0)
            throw new BusinessException("A quantidade não pode ser negativa.");

        if (await _categoriaRepo.GetByIdAsync(produto.CategoriaId) is null)
            throw new BusinessException("Categoria informada não existe.");
    }
}
