using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RAGnaRock.Application.Categories.Queries;
using RAGnaRock.Application.Common;
using RAGnaRock.Application.Products.Commands;
using RAGnaRock.Application.Products.Queries;
using RAGnaRock.Web.Areas.Admin.Models;

namespace RAGnaRock.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var model = new ProductListViewModel
        {
            Products = await _mediator.Send(new GetProductsQuery(search, categoryId)),
            Search = search,
            CategoryId = categoryId,
            Categories = await GetCategoryOptionsAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel { Categories = await GetCategoryOptionsAsync() };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategoryOptionsAsync();
            return View(model);
        }

        await _mediator.Send(new CreateProductCommand(
            model.Name, model.Price, model.Stock, model.Description, model.CategoryId));

        TempData["Success"] = $"\"{model.Name}\" ürünü eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            return NotFound();
        }

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            Description = product.Description,
            CategoryId = product.CategoryId,
            Categories = await GetCategoryOptionsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategoryOptionsAsync();
            return View(model);
        }

        var updated = await _mediator.Send(new UpdateProductCommand(
            model.Id, model.Name, model.Price, model.Stock, model.Description, model.CategoryId));

        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = $"\"{model.Name}\" ürünü güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _mediator.Send(new DeleteProductCommand(id));

        switch (result)
        {
            case DeleteResult.NotFound:
                return NotFound();
            case DeleteResult.InUse:
                TempData["Error"] = "Bu ürün siparişlerde geçtiği için silinemez. Stoğunu 0 yapabilirsiniz.";
                break;
            default:
                TempData["Success"] = "Ürün silindi.";
                break;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<List<SelectListItem>> GetCategoryOptionsAsync()
    {
        var categories = await _mediator.Send(new GetCategoriesQuery());
        return categories
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()))
            .ToList();
    }
}
