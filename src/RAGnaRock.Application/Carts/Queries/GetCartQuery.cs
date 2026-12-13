using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Carts;

namespace RAGnaRock.Application.Carts.Queries;

public record GetCartQuery(int UserId) : IRequest<CartDto>;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
{
    private readonly IApplicationDbContext _context;

    public GetCartQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .AsNoTracking()
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(item => item.UserId == request.UserId, cancellationToken);

        if (cart == null)
        {
            return new CartDto();
        }

        return new CartDto
        {
            Items = cart.Items
                .OrderBy(item => item.Product?.Name)
                .Select(item => new CartItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product?.Name ?? string.Empty,
                    Price = item.Product?.Price ?? 0,
                    Quantity = item.Quantity,
                    Stock = item.Product?.Stock ?? 0
                })
                .ToList()
        };
    }
}
