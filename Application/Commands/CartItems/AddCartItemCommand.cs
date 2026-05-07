using Application.Dtos.CartItem;
using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Commands.CartItems;

public record AddCartItemCommand(CreateCartItemDto CartItemDto) : IRequest<Guid>;

public class AddCartItemCommandHandler : IRequestHandler<AddCartItemCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public AddCartItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var item = new CartItem
        {
            Id = Guid.NewGuid(),
            CartId = request.CartItemDto.CartId,
            ProductId = request.CartItemDto.ProductId,
            Quantity = request.CartItemDto.Quantity,
            UnitPrice = request.CartItemDto.UnitPrice
        };

        await _context.CartItems.AddAsync(item, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return item.Id;
    }
}
