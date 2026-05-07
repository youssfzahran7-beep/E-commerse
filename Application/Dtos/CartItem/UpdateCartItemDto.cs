namespace Application.Dtos.CartItem;

public record UpdateCartItemDto(
    Guid Id,
    int Quantity,
    decimal UnitPrice
);
