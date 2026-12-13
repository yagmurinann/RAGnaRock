using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Orders;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Orders.Queries;

public record GetOrderByIdQuery(int UserId, int OrderId) : IRequest<OrderDto?>;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly IApplicationDbContext _context;

    public GetOrderByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == request.OrderId && item.UserId == request.UserId, cancellationToken);

        if (order == null)
        {
            return null;
        }

        return new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            StatusText = order.Status == OrderStatus.Completed ? "Tamamlandı"
                : order.Status == OrderStatus.Cancelled ? "İptal"
                : "Bekliyor",
            ItemCount = order.Items.Sum(item => item.Quantity),
            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductName = item.Product?.Name ?? string.Empty,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList()
        };
    }
}
