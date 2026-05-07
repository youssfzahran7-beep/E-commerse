using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Infrastructur.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;
    public CustomerService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Customer>> GetAllAsync() =>
        await _uow.Customers.GetAllWithUserAsync();

    public async Task<Customer?> GetByIdAsync(Guid id) =>
        await _uow.Customers.GetByIdWithDetailsAsync(id);

    public async Task<bool> UpdateAsync(Guid id, string address, string phoneNumber)
    {
        var customer = await _uow.Customers.GetByIdAsync(id);
        if (customer == null) return false;
        customer.Address = address; customer.PhoneNumber = phoneNumber;
        _uow.Customers.Update(customer);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var customer = await _uow.Customers.GetByIdAsync(id);
        if (customer == null) return false;
        _uow.Customers.Remove(customer);
        await _uow.SaveChangesAsync();
        return true;
    }
}
