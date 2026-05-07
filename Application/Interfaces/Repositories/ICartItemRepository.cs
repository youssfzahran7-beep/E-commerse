using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICartItemRepository : IGenericRepository<CartItem>
{
    Task<List<CartItem>> GetByCartIdAsync(Guid cartId);
    Task<CartItem?> GetByIdWithProductAsync(Guid id);
}
