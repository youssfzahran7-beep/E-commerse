using Domain.Entities;

namespace Application.Services.Interfaces;

public interface ICartItemService
{
    Task<List<CartItem>> GetByCartIdAsync(Guid cartId);
    Task<CartItem?> GetByIdAsync(Guid id);
    Task<Guid> AddAsync(Guid cartId, Guid productId, int quantity, decimal unitPrice);
    Task<bool> UpdateAsync(Guid id, int quantity, decimal unitPrice);
    Task<bool> DeleteAsync(Guid id);
}
