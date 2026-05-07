using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Customers;

public record GetAllCustomersQuery : IRequest<List<Customer>>;
public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, List<Customer>>
{
    private readonly IApplicationDbContext _context;
    public GetAllCustomersQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<List<Customer>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken) =>
        await _context.Customers.Include(c => c.User).AsNoTracking().ToListAsync(cancellationToken);
}

public record GetCustomerByIdQuery(Guid Id) : IRequest<Customer?>;
public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Customer?>
{
    private readonly IApplicationDbContext _context;
    public GetCustomerByIdQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<Customer?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken) =>
        await _context.Customers.Include(c => c.User).Include(c => c.Cart)
            .AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
}
