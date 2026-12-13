using AutoMapper;
using MediatR;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Embeddings;
using RAGnaRock.Domain.Entities;

namespace RAGnaRock.Application.Products.Commands;

public record CreateProductCommand(
    string Name,
    decimal Price,
    int Stock,
    string Description,
    int CategoryId) : IRequest<int>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = _mapper.Map<Product>(request);
        product.Name = product.Name.Trim();
        product.Description = product.Description.Trim();
        product.Embeddings.Add(new ProductEmbedding
        {
            Vector = DescriptionEmbedder.Create(product.Description)
        });

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
