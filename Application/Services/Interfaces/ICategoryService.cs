using Domain.Entities;

namespace Application.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(Guid id);
    Task<Guid> AddAsync(string name, string? description);
    Task<bool> UpdateAsync(Guid id, string name, string? description);
    Task<bool> DeleteAsync(Guid id);
}
