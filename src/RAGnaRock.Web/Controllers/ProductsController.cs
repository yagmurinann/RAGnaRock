using MediatR;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Categories.Queries;
using RAGnaRock.Application.Products.Queries;
using RAGnaRock.Web.Models;

namespace RAGnaRock.Web.Controllers;

public class ProductsController : Controller
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var model = new CatalogViewModel
        {
            Products = await _mediator.Send(new GetProductsQuery(search, categoryId)),
            Categories = await _mediator.Send(new GetCategoriesQuery()),
            Search = search,
            CategoryId = categoryId
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}
