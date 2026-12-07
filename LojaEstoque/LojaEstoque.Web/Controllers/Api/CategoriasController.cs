using LojaEstoque.Application.Services;
using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Exceptions;
using LojaEstoque.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LojaEstoque.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaService _service;

    public CategoriasController(CategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponse>>> GetAll()
    {
        var categorias = await _service.ListarAsync();
        return Ok(categorias.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaResponse>> GetById(int id)
    {
        try
        {
            return Ok(ToResponse(await _service.ObterAsync(id)));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaResponse>> Post(CategoriaRequest req)
    {
        try
        {
            var categoria = await _service.CriarAsync(new Categoria { Nome = req.Nome, Descricao = req.Descricao });
            return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, ToResponse(categoria));
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaResponse>> Put(int id, CategoriaRequest req)
    {
        try
        {
            await _service.AtualizarAsync(id, new Categoria { Nome = req.Nome, Descricao = req.Descricao });
            return Ok(ToResponse(await _service.ObterAsync(id)));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    private static CategoriaResponse ToResponse(Categoria c) => new()
    {
        Id = c.Id,
        Nome = c.Nome,
        Descricao = c.Descricao,
        DataCriacao = c.DataCriacao
    };
}
