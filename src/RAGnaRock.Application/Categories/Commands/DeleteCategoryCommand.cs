using MediatR;
using Microsoft.EntityFrameworkCore;
using RAGnaRock.Application.Common;
using RAGnaRock.Application.Common.Interfaces;

namespace RAGnaRock.Application.Categories.Commands;

public record DeleteCategoryCommand(int Id) : IRequest<DeleteResult>;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, DeleteResult>
{
    private readonly IApplicationDbContext _context;

    public DeleteCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DeleteResult> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories.FindAsync([request.Id], cancellationToken);
        if (category == null)
        {
            return DeleteResult.NotFound;
        }

        // Kategori silinince ürünleri de cascade ile silinir, bu yüzden ürünü olan kategoriyi silmiyoruz.
        var hasProducts = await _context.Products.AnyAsync(product => product.CategoryId == request.Id, cancellationToken);
        if (hasProducts)
        {
            return DeleteResult.InUse;
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);

        return DeleteResult.Deleted;
    }
}
