namespace Application.Dtos.Auth;

public record RegisterCustomerDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string Address,
    string PhoneNumber
);

public record RegisterVendorDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string StoreName,
    string? Description
);

public record LoginDto(
    string Email,
    string Password
);

public record AuthResponseDto(
    string Token,
    string Email,
    string FullName,
    string Role,
    DateTime Expires
);
