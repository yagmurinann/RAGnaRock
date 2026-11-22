using MediatR;
using RAGnaRock.Application.Common.Interfaces;

namespace RAGnaRock.Application.Categories.Commands;

public record UpdateCategoryCommand(int Id, string Name) : IRequest<bool>;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories.FindAsync([request.Id], cancellationToken);
        if (category == null)
        {
            return false;
        }

        category.Name = request.Name.Trim();
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
