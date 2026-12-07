using LojaEstoque.Application.Services;
using LojaEstoque.Domain.Entities;
using LojaEstoque.Domain.Exceptions;
using LojaEstoque.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LojaEstoque.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _service;

    public ProdutosController(ProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoResponse>>> GetAll()
    {
        var produtos = await _service.ListarAsync();
        return Ok(produtos.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoResponse>> GetById(int id)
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
    public async Task<ActionResult<ProdutoResponse>> Post(ProdutoRequest req)
    {
        try
        {
            var produto = await _service.CriarAsync(new Produto
            {
                Nome = req.Nome,
                Preco = req.Preco,
                Quantidade = req.Quantidade,
                DataCadastro = req.DataCadastro ?? DateTime.Today,
                CategoriaId = req.CategoriaId
            });

            var criado = await _service.ObterAsync(produto.Id);
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, ToResponse(criado));
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProdutoResponse>> Put(int id, ProdutoRequest req)
    {
        try
        {
            await _service.AtualizarAsync(id, new Produto
            {
                Nome = req.Nome,
                Preco = req.Preco,
                Quantidade = req.Quantidade,
                CategoriaId = req.CategoriaId
            });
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
    }

    private static ProdutoResponse ToResponse(Produto p) => new()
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
