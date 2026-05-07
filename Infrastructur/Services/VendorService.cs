using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Infrastructur.Services;

public class VendorService : IVendorService
{
    private readonly IUnitOfWork _uow;
    public VendorService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Vendor>> GetAllAsync() =>
        await _uow.Vendors.GetAllWithUserAsync();

    public async Task<Vendor?> GetByIdAsync(Guid id) =>
        await _uow.Vendors.GetByIdWithProductsAsync(id);

    public async Task<bool> UpdateAsync(Guid id, string storeName, string? description)
    {
        var vendor = await _uow.Vendors.GetByIdAsync(id);
        if (vendor == null) return false;
        vendor.StoreName = storeName; vendor.Description = description;
        _uow.Vendors.Update(vendor);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var vendor = await _uow.Vendors.GetByIdAsync(id);
        if (vendor == null) return false;
        _uow.Vendors.Remove(vendor);
        await _uow.SaveChangesAsync();
        return true;
    }
}
