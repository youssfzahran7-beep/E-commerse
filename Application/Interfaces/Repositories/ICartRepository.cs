using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<List<Cart>> GetAllWithDetailsAsync();
    Task<Cart?> GetByIdWithItemsAsync(Guid id);
}
