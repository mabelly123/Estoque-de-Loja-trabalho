using LojaEstoque.Application.Services;
using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Exceptions;
using LojaEstoque.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LojaEstoque.Web.Controllers;

public class ProdutosController : Controller
{
    private readonly ProdutoService _service;
    private readonly CategoriaService _categoriaService;

    public ProdutosController(ProdutoService service, CategoriaService categoriaService)
    {
        _service = service;
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index()
    {
        var lista = (await _service.ListarAsync()).Select(ToViewModel);
        return View(lista);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarCategorias();
        return View(new ProdutoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProdutoViewModel vm)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CriarAsync(ToEntity(vm));
                TempData["Sucesso"] = "Produto cadastrado.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarCategorias(vm.CategoriaId);
        return View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var produto = await _service.ObterAsync(id);
            await CarregarCategorias(produto.CategoriaId);
            return View(ToViewModel(produto));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProdutoViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                await _service.AtualizarAsync(id, ToEntity(vm));
                TempData["Sucesso"] = "Produto atualizado.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarCategorias(vm.CategoriaId);
        return View(vm);
    }

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return View(ToViewModel(await _service.ObterAsync(id)));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Produto excluído.";
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarCategorias(int? selecionada = null)
    {
        var categorias = await _categoriaService.ListarAsync();
        ViewBag.Categorias = new SelectList(categorias, "Id", "Nome", selecionada);
    }

    private static Produto ToEntity(ProdutoViewModel vm) => new()
    {
        Id = vm.Id,
        Nome = vm.Nome,
        Preco = vm.Preco,
        Quantidade = vm.Quantidade,
        DataCadastro = vm.DataCadastro,
        CategoriaId = vm.CategoriaId
    };

    private static ProdutoViewModel ToViewModel(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Preco = p.Preco,
        Quantidade = p.Quantidade,
        DataCadastro = p.DataCadastro,
        CategoriaId = p.CategoriaId,
        CategoriaNome = p.Categoria?.Nome
    };
}
