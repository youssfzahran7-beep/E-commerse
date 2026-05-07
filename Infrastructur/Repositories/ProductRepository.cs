using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructur.Date;
using Microsoft.EntityFrameworkCore;

namespace Infrastructur.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationContext context) : base(context) { }

    public async Task<List<Product>> GetAllWithImagesAsync() =>
        await _context.Products.Include(p => p.Images).AsNoTracking().ToListAsync();

    public async Task<Product?> GetByIdWithImagesAsync(Guid id) =>
        await _context.Products.Include(p => p.Images).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
}
