using Application.Interfaces;
using Application.Interfaces.Repositories;
using Infrastructur.Date;
using Infrastructur.Repositories;

namespace Infrastructur;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationContext _context;

    // Lazy-initialized repositories
    private IProductRepository? _products;
    private ICategoryRepository? _categories;
    private ICartRepository? _carts;
    private ICartItemRepository? _cartItems;
    private ICustomerRepository? _customers;
    private IVendorRepository? _vendors;

    public UnitOfWork(ApplicationContext context)
    {
        _context = context;
    }

    public IProductRepository Products =>
        _products ??= new ProductRepository(_context);

    public ICategoryRepository Categories =>
        _categories ??= new CategoryRepository(_context);

    public ICartRepository Carts =>
        _carts ??= new CartRepository(_context);

    public ICartItemRepository CartItems =>
        _cartItems ??= new CartItemRepository(_context);

    public ICustomerRepository Customers =>
        _customers ??= new CustomerRepository(_context);

    public IVendorRepository Vendors =>
        _vendors ??= new VendorRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
