using System.ComponentModel.DataAnnotations;

namespace LojaEstoque.Web.Models;

public class ProdutoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Preço")]
    public decimal Preco { get; set; }

    public int Quantidade { get; set; }

    [Display(Name = "Data de Cadastro")]
    [DataType(DataType.Date)]
    public DateTime DataCadastro { get; set; } = DateTime.Today;

    [Display(Name = "Categoria")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
    public int CategoriaId { get; set; }

    public string? CategoriaNome { get; set; }
}
