using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Infrastructur.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    public ProductService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Product>> GetAllAsync() =>
        await _uow.Products.GetAllWithImagesAsync();

    public async Task<Product?> GetByIdAsync(Guid id) =>
        await _uow.Products.GetByIdWithImagesAsync(id);

    public async Task<Guid> AddAsync(string name, string? description, decimal price, int stock, string category)
    {
        var product = new Product { Id = Guid.NewGuid(), Name = name, Description = description, Price = price, Stock = stock, Category = category, CreatedAt = DateTime.UtcNow };
        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();
        return product.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, string name, string? description, decimal price, int stock, string category)
    {
        var product = await _uow.Products.GetByIdAsync(id);
        if (product == null) return false;
        product.Name = name; product.Description = description;
        product.Price = price; product.Stock = stock; product.Category = category;
        _uow.Products.Update(product);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _uow.Products.GetByIdAsync(id);
        if (product == null) return false;
        _uow.Products.Remove(product);
        await _uow.SaveChangesAsync();
        return true;
    }
}
