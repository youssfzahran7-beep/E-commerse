using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructur.Date;
using Microsoft.EntityFrameworkCore;

namespace Infrastructur.Repositories;

public class VendorRepository : GenericRepository<Vendor>, IVendorRepository
{
    public VendorRepository(ApplicationContext context) : base(context) { }

    public async Task<List<Vendor>> GetAllWithUserAsync() =>
        await _context.Vendors.Include(v => v.User).Include(v => v.Products).AsNoTracking().ToListAsync();

    public async Task<Vendor?> GetByIdWithProductsAsync(Guid id) =>
        await _context.Vendors.Include(v => v.User).Include(v => v.Products)
            .AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
}
