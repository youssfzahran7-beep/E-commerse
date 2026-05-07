using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructur.Date;
using Microsoft.EntityFrameworkCore;

namespace Infrastructur.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationContext context) : base(context) { }

    public async Task<List<Category>> GetAllWithProductsAsync() =>
        await _context.Categories.Include(c => c.Products).AsNoTracking().ToListAsync();

    public async Task<Category?> GetByIdWithProductsAsync(Guid id) =>
        await _context.Categories.Include(c => c.Products).AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
}
