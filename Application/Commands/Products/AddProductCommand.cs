using Application.Dtos.Product;
using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Commands.Products;

public record AddProductCommand(CreateProductDto ProductDto) : IRequest<Guid>;

public class AddProductCommandHandler : IRequestHandler<AddProductCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public AddProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.ProductDto.Name,
            Description = request.ProductDto.Description,
            Price = request.ProductDto.Price,
            Stock = request.ProductDto.Stock,
            Category = request.ProductDto.Category,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
