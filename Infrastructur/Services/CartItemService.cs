using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Infrastructur.Services;

public class CartItemService : ICartItemService
{
    private readonly IUnitOfWork _uow;
    public CartItemService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CartItem>> GetByCartIdAsync(Guid cartId) =>
        await _uow.CartItems.GetByCartIdAsync(cartId);

    public async Task<CartItem?> GetByIdAsync(Guid id) =>
        await _uow.CartItems.GetByIdWithProductAsync(id);

    public async Task<Guid> AddAsync(Guid cartId, Guid productId, int quantity, decimal unitPrice)
    {
        var item = new CartItem { Id = Guid.NewGuid(), CartId = cartId, ProductId = productId, Quantity = quantity, UnitPrice = unitPrice };
        await _uow.CartItems.AddAsync(item);
        await _uow.SaveChangesAsync();
        return item.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, int quantity, decimal unitPrice)
    {
        var item = await _uow.CartItems.GetByIdAsync(id);
        if (item == null) return false;
        item.Quantity = quantity; item.UnitPrice = unitPrice;
        _uow.CartItems.Update(item);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var item = await _uow.CartItems.GetByIdAsync(id);
        if (item == null) return false;
        _uow.CartItems.Remove(item);
        await _uow.SaveChangesAsync();
        return true;
    }
}
