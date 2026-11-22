using System.ComponentModel.DataAnnotations;

namespace RAGnaRock.Web.Areas.Admin.Models;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Kategori adı")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Name { get; set; } = string.Empty;
}
