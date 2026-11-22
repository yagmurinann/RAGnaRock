using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common;
using RAGnaRock.Application.Common.Interfaces;

namespace RAGnaRock.Application.Products.Commands;

public record DeleteProductCommand(int Id) : IRequest<DeleteResult>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, DeleteResult>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DeleteResult> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync([request.Id], cancellationToken);
        if (product == null)
        {
            return DeleteResult.NotFound;
        }

        // Siparişlerde geçen ürünü silersek sipariş geçmişi de cascade ile silinir.
        var isOrdered = await _context.OrderItems.AnyAsync(item => item.ProductId == request.Id, cancellationToken);
        if (isOrdered)
        {
            return DeleteResult.InUse;
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);

        return DeleteResult.Deleted;
    }
}
