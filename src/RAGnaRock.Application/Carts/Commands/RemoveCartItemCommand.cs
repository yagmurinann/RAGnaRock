using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common;
using RAGnaRock.Application.Common.Interfaces;

namespace RAGnaRock.Application.Carts.Commands;

public record RemoveCartItemCommand(int UserId, int CartItemId) : IRequest<CartResult>;

public class RemoveCartItemCommandHandler : IRequestHandler<RemoveCartItemCommand, CartResult>
{
    private readonly IApplicationDbContext _context;

    public RemoveCartItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartResult> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
    {
        var line = await _context.CartItems
            .FirstOrDefaultAsync(item => item.Id == request.CartItemId && item.Cart!.UserId == request.UserId, cancellationToken);

        if (line == null)
        {
            return CartResult.NotFound;
        }

        _context.CartItems.Remove(line);
        await _context.SaveChangesAsync(cancellationToken);
        return CartResult.Ok;
    }
}
