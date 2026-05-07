using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructur.Date;
using Microsoft.EntityFrameworkCore;

namespace Infrastructur.Repositories;

public class CartItemRepository : GenericRepository<CartItem>, ICartItemRepository
{
    public CartItemRepository(ApplicationContext context) : base(context) { }

    public async Task<List<CartItem>> GetByCartIdAsync(Guid cartId) =>
        await _context.CartItems.Include(ci => ci.Product)
            .Where(ci => ci.CartId == cartId).AsNoTracking().ToListAsync();

    public async Task<CartItem?> GetByIdWithProductAsync(Guid id) =>
        await _context.CartItems.Include(ci => ci.Product)
            .AsNoTracking().FirstOrDefaultAsync(ci => ci.Id == id);
}
