using Application.Dtos.Product;
using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.Products;

public record UpdateProductCommand(UpdateProductDto ProductDto) : IRequest<bool>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductDto.Id, cancellationToken);

        if (product == null) return false;

        product.Name = request.ProductDto.Name;
        product.Description = request.ProductDto.Description;
        product.Price = request.ProductDto.Price;
        product.Stock = request.ProductDto.Stock;
        product.Category = request.ProductDto.Category;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
