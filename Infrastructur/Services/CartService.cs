using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Infrastructur.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _uow;
    public CartService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Cart>> GetAllAsync() =>
        await _uow.Carts.GetAllWithDetailsAsync();

    public async Task<Cart?> GetByIdAsync(Guid id) =>
        await _uow.Carts.GetByIdWithItemsAsync(id);

    public async Task<Guid> CreateAsync(Guid customerId)
    {
        var cart = new Cart { Id = Guid.NewGuid(), CustomerId = customerId };
        await _uow.Carts.AddAsync(cart);
        await _uow.SaveChangesAsync();
        return cart.Id;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var cart = await _uow.Carts.GetByIdAsync(id);
        if (cart == null) return false;
        _uow.Carts.Remove(cart);
        await _uow.SaveChangesAsync();
        return true;
    }
}
