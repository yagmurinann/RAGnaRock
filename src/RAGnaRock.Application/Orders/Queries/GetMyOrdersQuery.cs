using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Orders;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Orders.Queries;

public record GetMyOrdersQuery(int UserId) : IRequest<List<OrderDto>>;

public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, List<OrderDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMyOrdersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Where(order => order.UserId == request.UserId)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync(cancellationToken);

        return orders.Select(order => new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            StatusText = StatusText(order.Status),
            ItemCount = order.Items.Sum(item => item.Quantity)
        }).ToList();
    }

    private static string StatusText(OrderStatus status)
    {
        if (status == OrderStatus.Completed)
        {
            return "Tamamlandı";
        }

        if (status == OrderStatus.Cancelled)
        {
            return "İptal";
        }

        return "Bekliyor";
    }
}
