using Domain.Entities;

namespace Application.Services.Interfaces;

public interface ICartService
{
    Task<List<Cart>> GetAllAsync();
    Task<Cart?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(Guid customerId);
    Task<bool> DeleteAsync(Guid id);
}
