using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructur.Date;
using Microsoft.EntityFrameworkCore;

namespace Infrastructur.Repositories;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationContext context) : base(context) { }

    public async Task<List<Customer>> GetAllWithUserAsync() =>
        await _context.Customers.Include(c => c.User).AsNoTracking().ToListAsync();

    public async Task<Customer?> GetByIdWithDetailsAsync(Guid id) =>
        await _context.Customers.Include(c => c.User).Include(c => c.Cart)
            .AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
}
