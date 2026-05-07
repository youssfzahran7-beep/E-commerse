using Application.Dtos.Customer;
using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.Customers;

// ─── Update Customer ──────────────────────────────
public record UpdateCustomerCommand(UpdateCustomerDto Dto) : IRequest<bool>;
public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public UpdateCustomerCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == request.Dto.Id, cancellationToken);
        if (customer == null) return false;
        customer.Address = request.Dto.Address;
        customer.PhoneNumber = request.Dto.PhoneNumber;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

// ─── Delete Customer ──────────────────────────────
public record DeleteCustomerCommand(Guid Id) : IRequest<bool>;
public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public DeleteCustomerCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (customer == null) return false;
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
