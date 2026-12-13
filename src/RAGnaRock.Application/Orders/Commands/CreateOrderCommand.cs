using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Orders.Commands;

public class CreateOrderResult
{
    public int? OrderId { get; set; }
    public string? Error { get; set; }
}

public record CreateOrderCommand(int UserId) : IRequest<CreateOrderResult>;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{
    private readonly IApplicationDbContext _context;

    public CreateOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CreateOrderResult> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(item => item.UserId == request.UserId, cancellationToken);

        if (cart == null || cart.Items.Count == 0)
        {
            return new CreateOrderResult { Error = "Sepet boş." };
        }

        if (cart.Items.Any(item => item.Product == null || item.Quantity > item.Product.Stock))
        {
            return new CreateOrderResult { Error = "Sepette stokta kalmayan bir ürün var." };
        }

        var order = new Order
        {
            UserId = request.UserId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            TotalAmount = cart.Items.Sum(item => item.Product!.Price * item.Quantity)
        };

        foreach (var item in cart.Items)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Product!.Price
            });

            item.Product.Stock -= item.Quantity;
        }

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart.Items);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateOrderResult { OrderId = order.Id };
    }
}
