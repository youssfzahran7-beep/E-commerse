using Application.Dtos.Vendor;
using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.Vendors;

// ─── Update Vendor ────────────────────────────────
public record UpdateVendorCommand(UpdateVendorDto Dto) : IRequest<bool>;
public class UpdateVendorCommandHandler : IRequestHandler<UpdateVendorCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public UpdateVendorCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(UpdateVendorCommand request, CancellationToken cancellationToken)
    {
        var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.Id == request.Dto.Id, cancellationToken);
        if (vendor == null) return false;
        vendor.StoreName = request.Dto.StoreName;
        vendor.Description = request.Dto.Description;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

// ─── Delete Vendor ────────────────────────────────
public record DeleteVendorCommand(Guid Id) : IRequest<bool>;
public class DeleteVendorCommandHandler : IRequestHandler<DeleteVendorCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public DeleteVendorCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(DeleteVendorCommand request, CancellationToken cancellationToken)
    {
        var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.Id == request.Id, cancellationToken);
        if (vendor == null) return false;
        _context.Vendors.Remove(vendor);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
