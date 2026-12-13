using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Orders.Commands;
using RAGnaRock.Application.Orders.Queries;

namespace RAGnaRock.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _mediator.Send(new GetMyOrdersQuery(CurrentUserId()));
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery(CurrentUserId(), id));
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create()
    {
        var result = await _mediator.Send(new CreateOrderCommand(CurrentUserId()));
        if (result.OrderId == null)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Index", "Cart");
        }

        TempData["Success"] = "Sipariş oluşturuldu.";
        return RedirectToAction(nameof(Details), new { id = result.OrderId });
    }

    private int CurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
