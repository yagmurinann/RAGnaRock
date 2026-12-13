using MediatR;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Search;

namespace RAGnaRock.Web.Controllers;

public class SearchController : Controller
{
    private readonly IMediator _mediator;

    public SearchController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET /Search?q=kışlık sıcak tutan bot
    public async Task<IActionResult> Index(string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return View(new SemanticSearchResult());
        }

        var result = await _mediator.Send(new SemanticSearchQuery(q.Trim()));
        return View(result);
    }
}
