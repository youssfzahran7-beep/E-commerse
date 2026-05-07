using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.CartItems;

public record GetCartItemsByCartIdQuery(Guid CartId) : IRequest<List<CartItem>>;

public class GetCartItemsByCartIdQueryHandler : IRequestHandler<GetCartItemsByCartIdQuery, List<CartItem>>
{
    private readonly IApplicationDbContext _context;

    public GetCartItemsByCartIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CartItem>> Handle(GetCartItemsByCartIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.CartItems
            .Include(ci => ci.Product)
            .Where(ci => ci.CartId == request.CartId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}

public record GetCartItemByIdQuery(Guid Id) : IRequest<CartItem?>;

public class GetCartItemByIdQueryHandler : IRequestHandler<GetCartItemByIdQuery, CartItem?>
{
    private readonly IApplicationDbContext _context;

    public GetCartItemByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartItem?> Handle(GetCartItemByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.CartItems
            .Include(ci => ci.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(ci => ci.Id == request.Id, cancellationToken);
    }
}
