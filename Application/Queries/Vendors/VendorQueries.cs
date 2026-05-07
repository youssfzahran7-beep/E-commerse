using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Vendors;

public record GetAllVendorsQuery : IRequest<List<Vendor>>;
public class GetAllVendorsQueryHandler : IRequestHandler<GetAllVendorsQuery, List<Vendor>>
{
    private readonly IApplicationDbContext _context;
    public GetAllVendorsQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<List<Vendor>> Handle(GetAllVendorsQuery request, CancellationToken cancellationToken) =>
        await _context.Vendors.Include(v => v.User).AsNoTracking().ToListAsync(cancellationToken);
}

public record GetVendorByIdQuery(Guid Id) : IRequest<Vendor?>;
public class GetVendorByIdQueryHandler : IRequestHandler<GetVendorByIdQuery, Vendor?>
{
    private readonly IApplicationDbContext _context;
    public GetVendorByIdQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<Vendor?> Handle(GetVendorByIdQuery request, CancellationToken cancellationToken) =>
        await _context.Vendors.Include(v => v.User).Include(v => v.Products)
            .AsNoTracking().FirstOrDefaultAsync(v => v.Id == request.Id, cancellationToken);
}
