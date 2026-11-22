using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RAGnaRock.Web.Areas.Admin.Models;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Ürün adı")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(200, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Fiyat (₺)")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [Range(0.01, 1_000_000, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public decimal Price { get; set; }

    [Display(Name = "Stok")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [Range(0, 100_000, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int Stock { get; set; }

    [Display(Name = "Açıklama")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Kategori")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçin.")]
    public int CategoryId { get; set; }

    [ValidateNever]
    public List<SelectListItem> Categories { get; set; } = new();
}
