using RAGnaRock.Application.Categories;
using RAGnaRock.Application.Products;

namespace RAGnaRock.Web.Models;

public class HomeViewModel
{
    public const string DemoQuery = "kışlık, sıcak tutan, su geçirmez siyah bot";

    public ProductDto? DemoProduct { get; set; }
    public List<CategoryDto> Categories { get; set; } = new();
    public int ProductCount { get; set; }
}
