using Application.Dtos.Auth;
using Application.Interfaces;
using Application.Services.Interfaces;
using Domain.Entities;
using Infrastructur.Date;
using Microsoft.AspNetCore.Identity;

namespace Infrastructur.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly ApplicationContext _context;

    public AuthService(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IJwtService jwtService,
        ApplicationContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _context = context;
    }

    public async Task<AuthResponseDto> RegisterCustomerAsync(RegisterCustomerDto dto)
    {
        var identityUser = new IdentityUser { UserName = dto.Email, Email = dto.Email };
        var result = await _userManager.CreateAsync(identityUser, dto.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(identityUser, "Customer");

        var user = new User { Id = Guid.NewGuid(), FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, PasswordHash = identityUser.PasswordHash! };
        await _context.Users.AddAsync(user);

        var customer = new Customer { Id = Guid.NewGuid(), UserId = user.Id, Address = dto.Address, PhoneNumber = dto.PhoneNumber };
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();

        var fullName = $"{dto.FirstName} {dto.LastName}";
        var token = _jwtService.GenerateToken(identityUser.Id, dto.Email, fullName, "Customer");
        return new AuthResponseDto(token, dto.Email, fullName, "Customer", DateTime.UtcNow.AddHours(24));
    }

    public async Task<AuthResponseDto> RegisterVendorAsync(RegisterVendorDto dto)
    {
        var identityUser = new IdentityUser { UserName = dto.Email, Email = dto.Email };
        var result = await _userManager.CreateAsync(identityUser, dto.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(identityUser, "Vendor");

        var user = new User { Id = Guid.NewGuid(), FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, PasswordHash = identityUser.PasswordHash! };
        await _context.Users.AddAsync(user);

        var vendor = new Vendor { Id = Guid.NewGuid(), UserId = user.Id, StoreName = dto.StoreName, Description = dto.Description };
        await _context.Vendors.AddAsync(vendor);
        await _context.SaveChangesAsync();

        var fullName = $"{dto.FirstName} {dto.LastName}";
        var token = _jwtService.GenerateToken(identityUser.Id, dto.Email, fullName, "Vendor");
        return new AuthResponseDto(token, dto.Email, fullName, "Vendor", DateTime.UtcNow.AddHours(24));
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new Exception("Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded) throw new Exception("Invalid email or password.");

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Customer";
        var fullName = user.Email ?? "";
        var token = _jwtService.GenerateToken(user.Id, user.Email!, fullName, role);
        return new AuthResponseDto(token, user.Email!, fullName, role, DateTime.UtcNow.AddHours(24));
    }
}
