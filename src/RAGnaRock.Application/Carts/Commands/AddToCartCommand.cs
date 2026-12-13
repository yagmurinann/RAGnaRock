using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Carts.Commands;

public record AddToCartCommand(int UserId, int ProductId, int Quantity) : IRequest<CartResult>;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, CartResult>
{
    private readonly IApplicationDbContext _context;

    public AddToCartCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartResult> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == request.ProductId, cancellationToken);

        if (product == null)
        {
            return CartResult.NotFound;
        }

        if (request.Quantity < 1 || request.Quantity > product.Stock)
        {
            return CartResult.NotEnoughStock;
        }

        var cart = await _context.Carts
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.UserId == request.UserId, cancellationToken);

        if (cart == null)
        {
            cart = new Domain.Entities.Cart { UserId = request.UserId };
            _context.Carts.Add(cart);
        }

        var line = cart.Items.FirstOrDefault(item => item.ProductId == product.Id);
        if (line == null)
        {
            cart.Items.Add(new CartItem
            {
                ProductId = product.Id,
                Quantity = request.Quantity
            });
        }
        else
        {
            if (line.Quantity + request.Quantity > product.Stock)
            {
                return CartResult.NotEnoughStock;
            }

            line.Quantity += request.Quantity;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return CartResult.Ok;
    }
}
