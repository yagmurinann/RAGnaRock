using RAGnaRock.Application.Categories;
using RAGnaRock.Application.Products;

namespace RAGnaRock.Web.Models;

public class CatalogViewModel
{
    public List<ProductDto> Products { get; set; } = new();
    public List<CategoryDto> Categories { get; set; } = new();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
}
