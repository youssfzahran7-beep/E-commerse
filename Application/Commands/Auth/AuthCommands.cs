using Application.Dtos.Auth;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Auth;

// ─── Register Customer ───────────────────────────────────────────────────────

public record RegisterCustomerCommand(RegisterCustomerDto Dto) : IRequest<AuthResponseDto>;

public class RegisterCustomerCommandHandler : IRequestHandler<RegisterCustomerCommand, AuthResponseDto>
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public RegisterCustomerCommandHandler(
        UserManager<IdentityUser> userManager,
        IApplicationDbContext context,
        IJwtService jwtService)
    {
        _userManager = userManager;
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        // 1. Create Identity user
        var identityUser = new IdentityUser
        {
            UserName = dto.Email,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(identityUser, dto.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(identityUser, "Customer");

        // 2. Create domain User
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = identityUser.PasswordHash!
        };
        await _context.Users.AddAsync(user, cancellationToken);

        // 3. Create Customer profile
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber
        };
        await _context.Customers.AddAsync(customer, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Generate JWT
        var fullName = $"{dto.FirstName} {dto.LastName}";
        var token = _jwtService.GenerateToken(identityUser.Id, dto.Email, fullName, "Customer");

        return new AuthResponseDto(token, dto.Email, fullName, "Customer", DateTime.UtcNow.AddHours(24));
    }
}

// ─── Register Vendor ─────────────────────────────────────────────────────────

public record RegisterVendorCommand(RegisterVendorDto Dto) : IRequest<AuthResponseDto>;

public class RegisterVendorCommandHandler : IRequestHandler<RegisterVendorCommand, AuthResponseDto>
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public RegisterVendorCommandHandler(
        UserManager<IdentityUser> userManager,
        IApplicationDbContext context,
        IJwtService jwtService)
    {
        _userManager = userManager;
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(RegisterVendorCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var identityUser = new IdentityUser
        {
            UserName = dto.Email,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(identityUser, dto.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(identityUser, "Vendor");

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = identityUser.PasswordHash!
        };
        await _context.Users.AddAsync(user, cancellationToken);

        var vendor = new Vendor
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            StoreName = dto.StoreName,
            Description = dto.Description
        };
        await _context.Vendors.AddAsync(vendor, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var fullName = $"{dto.FirstName} {dto.LastName}";
        var token = _jwtService.GenerateToken(identityUser.Id, dto.Email, fullName, "Vendor");

        return new AuthResponseDto(token, dto.Email, fullName, "Vendor", DateTime.UtcNow.AddHours(24));
    }
}

// ─── Login ────────────────────────────────────────────────────────────────────

public record LoginCommand(LoginDto Dto) : IRequest<AuthResponseDto>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IJwtService jwtService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Dto.Email)
            ?? throw new Exception("Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Dto.Password, false);
        if (!result.Succeeded)
            throw new Exception("Invalid email or password.");

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Customer";
        var fullName = user.UserName ?? user.Email ?? "";
        var token = _jwtService.GenerateToken(user.Id, user.Email!, fullName, role);

        return new AuthResponseDto(token, user.Email!, fullName, role, DateTime.UtcNow.AddHours(24));
    }
}
