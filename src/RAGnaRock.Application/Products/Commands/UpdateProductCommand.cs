using AutoMapper;
using MediatR;
using RAGnaRock.Application.Common.Interfaces;
using RAGnaRock.Application.Embeddings;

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
    private readonly IEmbeddingService _embeddings;

    public UpdateProductCommandHandler(IApplicationDbContext context, IMapper mapper, IEmbeddingService embeddings)
    {
        _context = context;
        _mapper = mapper;
        _embeddings = embeddings;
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

        // Ad, kategori veya açıklama değişmiş olabilir: vektörü yeniden üret.
        await ProductEmbeddingUpdater.RefreshAsync(_context, _embeddings, product, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
