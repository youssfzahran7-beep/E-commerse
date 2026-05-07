using Domain.Entities;

namespace Application.Services.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(Guid id);
    Task<Guid> AddAsync(string name, string? description, decimal price, int stock, string category);
    Task<bool> UpdateAsync(Guid id, string name, string? description, decimal price, int stock, string category);
    Task<bool> DeleteAsync(Guid id);
}
