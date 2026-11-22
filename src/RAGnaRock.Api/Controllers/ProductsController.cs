using MediatR;
using Microsoft.AspNetCore.Mvc;
using RAGnaRock.Application.Products;
using RAGnaRock.Application.Products.Queries;

namespace RAGnaRock.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] string? search, [FromQuery] int? categoryId)
    {
        return await _mediator.Send(new GetProductsQuery(search, categoryId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            return NotFound();
        }

        return product;
    }
}
