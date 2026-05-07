namespace Application.Dtos.CartItem;

public record CreateCartItemDto(
    Guid CartId,
    Guid ProductId,
    int Quantity,
    decimal UnitPrice
);
