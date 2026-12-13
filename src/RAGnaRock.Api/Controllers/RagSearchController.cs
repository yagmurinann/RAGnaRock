using MediatR;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Search;

namespace RAGnaRock.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RagSearchController : ControllerBase
{
    private readonly IMediator _mediator;

    public RagSearchController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET /api/ragsearch?q=kışlık sıcak tutan bot&top=5
    [HttpGet]
    public async Task<ActionResult<SemanticSearchResult>> Get([FromQuery] string? q, [FromQuery] int top = 5)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest("q parametresi zorunludur.");
        }

        return await _mediator.Send(new SemanticSearchQuery(q.Trim(), Math.Clamp(top, 1, 10)));
    }
}
