using LojaEstoque.Application.Services;
using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Exceptions;
using LojaEstoque.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LojaEstoque.Web.Controllers;

public class CategoriasController : Controller
{
    private readonly CategoriaService _service;

    public CategoriasController(CategoriaService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var lista = (await _service.ListarAsync()).Select(ToViewModel);
        return View(lista);
    }

    public IActionResult Create() => View(new CategoriaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        try
        {
            await _service.CriarAsync(new Categoria { Nome = vm.Nome, Descricao = vm.Descricao });
            TempData["Sucesso"] = "Categoria cadastrada.";
            return RedirectToAction(nameof(Index));
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    public async Task<IActionResult> Edit(int id)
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoriaViewModel vm)
    {
        if (id != vm.Id) return BadRequest();
        if (!ModelState.IsValid) return View(vm);

        try
        {
            await _service.AtualizarAsync(id, new Categoria { Nome = vm.Nome, Descricao = vm.Descricao });
            TempData["Sucesso"] = "Categoria atualizada.";
            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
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
            TempData["Sucesso"] = "Categoria excluída.";
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BusinessException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private static CategoriaViewModel ToViewModel(Categoria c) => new()
    {
        Id = c.Id,
        Nome = c.Nome,
        Descricao = c.Descricao,
        DataCriacao = c.DataCriacao
    };
}
