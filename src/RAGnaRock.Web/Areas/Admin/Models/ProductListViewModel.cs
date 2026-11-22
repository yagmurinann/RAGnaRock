using Microsoft.AspNetCore.Mvc.Rendering;
using RAGnaRock.Application.Products;

namespace RAGnaRock.Web.Areas.Admin.Models;

public class ProductListViewModel
{
    public List<ProductDto> Products { get; set; } = new();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public List<SelectListItem> Categories { get; set; } = new();
}
