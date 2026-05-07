using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructur.Date;
using Microsoft.EntityFrameworkCore;

namespace Infrastructur.Repositories;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(ApplicationContext context) : base(context) { }

    public async Task<List<Cart>> GetAllWithDetailsAsync() =>
        await _context.Carts.Include(c => c.Customer).ThenInclude(cu => cu.User)
            .Include(c => c.Items).AsNoTracking().ToListAsync();

    public async Task<Cart?> GetByIdWithItemsAsync(Guid id) =>
        await _context.Carts.Include(c => c.Customer).ThenInclude(cu => cu.User)
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
}
