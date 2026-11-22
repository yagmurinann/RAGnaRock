using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Categories.Commands;
using RAGnaRock.Application.Categories.Queries;
using RAGnaRock.Application.Common;
using RAGnaRock.Web.Areas.Admin.Models;

namespace RAGnaRock.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _mediator.Send(new GetCategoriesQuery());
        return View(categories);
    }

    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _mediator.Send(new CreateCategoryCommand(model.Name));
        TempData["Success"] = $"\"{model.Name}\" kategorisi eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _mediator.Send(new GetCategoryByIdQuery(id));
        if (category == null)
        {
            return NotFound();
        }

        return View(new CategoryFormViewModel { Id = category.Id, Name = category.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updated = await _mediator.Send(new UpdateCategoryCommand(model.Id, model.Name));
        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = $"\"{model.Name}\" kategorisi güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await _mediator.Send(new GetCategoryByIdQuery(id));
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _mediator.Send(new DeleteCategoryCommand(id));

        switch (result)
        {
            case DeleteResult.NotFound:
                return NotFound();
            case DeleteResult.InUse:
                TempData["Error"] = "Bu kategoride ürün var. Önce ürünleri silin veya başka kategoriye taşıyın.";
                break;
            default:
                TempData["Success"] = "Kategori silindi.";
                break;
        }

        return RedirectToAction(nameof(Index));
    }
}
