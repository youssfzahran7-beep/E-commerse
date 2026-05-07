using Application.Dtos.CartItem;
using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.CartItems;

public record UpdateCartItemCommand(UpdateCartItemDto CartItemDto) : IRequest<bool>;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateCartItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.Id == request.CartItemDto.Id, cancellationToken);

        if (item == null) return false;

        item.Quantity = request.CartItemDto.Quantity;
        item.UnitPrice = request.CartItemDto.UnitPrice;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
