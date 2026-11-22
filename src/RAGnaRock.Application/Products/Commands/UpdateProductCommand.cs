using AutoMapper;
using MediatR;
using RAGnaRock.Application.Common.Interfaces;

namespace RAGnaRock.Application.Products.Commands;

public record UpdateProductCommand(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    string Description,
    int CategoryId) : IRequest<bool>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync([request.Id], cancellationToken);
        if (product == null)
        {
            return false;
        }

        _mapper.Map(request, product);
        product.Name = product.Name.Trim();
        product.Description = product.Description.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
