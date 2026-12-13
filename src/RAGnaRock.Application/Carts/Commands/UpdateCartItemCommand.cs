using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common;
using RAGnaRock.Application.Common.Interfaces;

namespace RAGnaRock.Application.Carts.Commands;

public record UpdateCartItemCommand(int UserId, int CartItemId, int Quantity) : IRequest<CartResult>;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, CartResult>
{
    private readonly IApplicationDbContext _context;

    public UpdateCartItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartResult> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var line = await _context.CartItems
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == request.CartItemId && item.Cart!.UserId == request.UserId, cancellationToken);

        if (line == null || line.Product == null)
        {
            return CartResult.NotFound;
        }

        if (request.Quantity < 1 || request.Quantity > line.Product.Stock)
        {
            return CartResult.NotEnoughStock;
        }

        line.Quantity = request.Quantity;
        await _context.SaveChangesAsync(cancellationToken);
        return CartResult.Ok;
    }
}
