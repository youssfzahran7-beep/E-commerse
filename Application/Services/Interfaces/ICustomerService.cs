using Domain.Entities;

namespace Application.Services.Interfaces;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(Guid id);
    Task<bool> UpdateAsync(Guid id, string address, string phoneNumber);
    Task<bool> DeleteAsync(Guid id);
}
