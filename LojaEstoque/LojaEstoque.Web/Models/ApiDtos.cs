using System.ComponentModel.DataAnnotations;

namespace LojaEstoque.Web.Models;

public class ProdutoRequest
{
    [Required]
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public DateTime? DataCadastro { get; set; }
    [Required]
    public int CategoriaId { get; set; }
}

public class ProdutoResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public DateTime DataCadastro { get; set; }
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
}

public class CategoriaRequest
{
    [Required]
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}

public class CategoriaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataCriacao { get; set; }
}
