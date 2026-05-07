using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.CartItems;

public record DeleteCartItemCommand(Guid Id) : IRequest<bool>;

public class DeleteCartItemCommandHandler : IRequestHandler<DeleteCartItemCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteCartItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.Id == request.Id, cancellationToken);

        if (item == null) return false;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
