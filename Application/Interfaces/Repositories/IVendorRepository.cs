using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IVendorRepository : IGenericRepository<Vendor>
{
    Task<List<Vendor>> GetAllWithUserAsync();
    Task<Vendor?> GetByIdWithProductsAsync(Guid id);
}
