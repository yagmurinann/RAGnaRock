using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Carts.Commands;
using RAGnaRock.Application.Carts.Queries;
using RAGnaRock.Application.Common;

namespace RAGnaRock.Web.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var cart = await _mediator.Send(new GetCartQuery(CurrentUserId()));
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity)
    {
        if (quantity < 1)
        {
            quantity = 1;
        }

        var result = await _mediator.Send(new AddToCartCommand(CurrentUserId(), productId, quantity));
        if (result == CartResult.Ok)
        {
            TempData["Success"] = "Ürün sepete eklendi.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = result == CartResult.NotFound
            ? "Ürün bulunamadı."
            : "Stok yetersiz.";

        return RedirectToAction("Details", "Products", new { id = productId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId, int quantity)
    {
        var result = await _mediator.Send(new UpdateCartItemCommand(CurrentUserId(), cartItemId, quantity));
        if (result == CartResult.Ok)
        {
            TempData["Success"] = "Sepet güncellendi.";
        }
        else if (result == CartResult.NotFound)
        {
            TempData["Error"] = "Sepette bu ürün yok.";
        }
        else
        {
            TempData["Error"] = "Adet, stoktan fazla olamaz.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var result = await _mediator.Send(new RemoveCartItemCommand(CurrentUserId(), cartItemId));
        if (result == CartResult.Ok)
        {
            TempData["Success"] = "Ürün sepetten çıkarıldı.";
        }

        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
