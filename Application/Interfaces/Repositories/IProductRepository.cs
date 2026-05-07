using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<List<Product>> GetAllWithImagesAsync();
    Task<Product?> GetByIdWithImagesAsync(Guid id);
}
