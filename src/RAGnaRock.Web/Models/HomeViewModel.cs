using RAGnaRock.Application.Categories;

namespace RAGnaRock.Web.Models;

public class HomeViewModel
{
    public List<CategoryDto> Categories { get; set; } = new();
    public int ProductCount { get; set; }
}
