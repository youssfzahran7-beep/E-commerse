namespace Application.Dtos.Product;

public record UpdateProductDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string Category
);
