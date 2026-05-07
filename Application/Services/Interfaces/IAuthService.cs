using Application.Dtos.Auth;

namespace Application.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterCustomerAsync(RegisterCustomerDto dto);
    Task<AuthResponseDto> RegisterVendorAsync(RegisterVendorDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
