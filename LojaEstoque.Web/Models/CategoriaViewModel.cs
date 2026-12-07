using System.ComponentModel.DataAnnotations;

namespace LojaEstoque.Web.Models;

public class CategoriaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [Display(Name = "Data de Criação")]
    [DataType(DataType.Date)]
    public DateTime DataCriacao { get; set; }
}
