using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Infrastructur.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Category>> GetAllAsync() =>
        await _uow.Categories.GetAllWithProductsAsync();

    public async Task<Category?> GetByIdAsync(Guid id) =>
        await _uow.Categories.GetByIdWithProductsAsync(id);

    public async Task<Guid> AddAsync(string name, string? description)
    {
        var category = new Category { Id = Guid.NewGuid(), Name = name, Description = description };
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return category.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, string name, string? description)
    {
        var category = await _uow.Categories.GetByIdAsync(id);
        if (category == null) return false;
        category.Name = name; category.Description = description;
        _uow.Categories.Update(category);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var category = await _uow.Categories.GetByIdAsync(id);
        if (category == null) return false;
        _uow.Categories.Remove(category);
        await _uow.SaveChangesAsync();
        return true;
    }
}
