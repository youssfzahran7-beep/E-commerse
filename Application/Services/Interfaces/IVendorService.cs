using Domain.Entities;

namespace Application.Services.Interfaces;

public interface IVendorService
{
    Task<List<Vendor>> GetAllAsync();
    Task<Vendor?> GetByIdAsync(Guid id);
    Task<bool> UpdateAsync(Guid id, string storeName, string? description);
    Task<bool> DeleteAsync(Guid id);
}
