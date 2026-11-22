using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Products;

namespace RAGnaRock.Application.Admin.Queries;

public class DashboardStatsDto
{
    public const int LowStockLimit = 5;

    public int CategoryCount { get; set; }
    public int ProductCount { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public List<ProductDto> LowStockProducts { get; set; } = new();
}

public record GetDashboardStatsQuery : IRequest<DashboardStatsDto>;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetDashboardStatsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        const int limit = DashboardStatsDto.LowStockLimit;

        return new DashboardStatsDto
        {
            CategoryCount = await _context.Categories.CountAsync(cancellationToken),
            ProductCount = await _context.Products.CountAsync(cancellationToken),
            LowStockCount = await _context.Products.CountAsync(p => p.Stock > 0 && p.Stock <= limit, cancellationToken),
            OutOfStockCount = await _context.Products.CountAsync(p => p.Stock == 0, cancellationToken),
            LowStockProducts = await _context.Products
                .AsNoTracking()
                .Where(p => p.Stock <= limit)
                .OrderBy(p => p.Stock)
                .Take(5)
                .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }
}
