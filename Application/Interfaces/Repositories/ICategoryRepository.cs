using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<List<Category>> GetAllWithProductsAsync();
    Task<Category?> GetByIdWithProductsAsync(Guid id);
}
