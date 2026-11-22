using System.Diagnostics;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Categories.Queries;
using RAGnaRock.Application.Products.Queries;
using RAGnaRock.Web.Models;

namespace RAGnaRock.Web.Controllers;

public class HomeController : Controller
{
    private readonly IMediator _mediator;

    public HomeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _mediator.Send(new GetCategoriesQuery());

        // Akıllı arama 7. haftada gelecek; şimdilik örnek sorguya uyan ürünü ada göre buluyoruz.
        var demoProducts = await _mediator.Send(new GetProductsQuery("bot"));

        var model = new HomeViewModel
        {
            Categories = categories.Where(category => category.ProductCount > 0).ToList(),
            ProductCount = categories.Sum(category => category.ProductCount),
            DemoProduct = demoProducts.FirstOrDefault()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
