using Application.Interfaces.Repositories;

namespace Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    ICartRepository Carts { get; }
    ICartItemRepository CartItems { get; }
    ICustomerRepository Customers { get; }
    IVendorRepository Vendors { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
