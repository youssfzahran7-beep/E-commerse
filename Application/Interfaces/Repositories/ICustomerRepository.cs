using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<List<Customer>> GetAllWithUserAsync();
    Task<Customer?> GetByIdWithDetailsAsync(Guid id);
}
