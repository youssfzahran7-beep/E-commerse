using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Carts;

public record GetAllCartsQuery : IRequest<List<Cart>>;
public class GetAllCartsQueryHandler : IRequestHandler<GetAllCartsQuery, List<Cart>>
{
    private readonly IApplicationDbContext _context;
    public GetAllCartsQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<List<Cart>> Handle(GetAllCartsQuery request, CancellationToken cancellationToken) =>
        await _context.Carts.Include(c => c.Customer).AsNoTracking().ToListAsync(cancellationToken);
}

public record GetCartByIdQuery(Guid Id) : IRequest<Cart?>;
public class GetCartByIdQueryHandler : IRequestHandler<GetCartByIdQuery, Cart?>
{
    private readonly IApplicationDbContext _context;
    public GetCartByIdQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<Cart?> Handle(GetCartByIdQuery request, CancellationToken cancellationToken) =>
        await _context.Carts.Include(c => c.Customer).Include(c => c.Items).ThenInclude(i => i.Product)
            .AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
}
