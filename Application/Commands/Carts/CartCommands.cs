using Application.Dtos.Cart;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.Carts;

// ─── Create Cart ──────────────────────────────────
public record CreateCartCommand(CreateCartDto Dto) : IRequest<Guid>;
public class CreateCartCommandHandler : IRequestHandler<CreateCartCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    public CreateCartCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Guid> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var cart = new Cart { Id = Guid.NewGuid(), CustomerId = request.Dto.CustomerId };
        await _context.Carts.AddAsync(cart, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return cart.Id;
    }
}

// ─── Delete Cart ──────────────────────────────────
public record DeleteCartCommand(Guid Id) : IRequest<bool>;
public class DeleteCartCommandHandler : IRequestHandler<DeleteCartCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public DeleteCartCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (cart == null) return false;
        _context.Carts.Remove(cart);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
