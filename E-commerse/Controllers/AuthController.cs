using Application.Commands.Auth;
using Application.Dtos.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Register as a Customer
    /// </summary>
    [HttpPost("register/customer")]
    public async Task<IActionResult> RegisterCustomer([FromBody] RegisterCustomerDto dto)
    {
        try
        {
            var result = await _mediator.Send(new RegisterCustomerCommand(dto));
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Register as a Vendor
    /// </summary>
    [HttpPost("register/vendor")]
    public async Task<IActionResult> RegisterVendor([FromBody] RegisterVendorDto dto)
    {
        try
        {
            var result = await _mediator.Send(new RegisterVendorCommand(dto));
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Login (Customer or Vendor)
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        try
        {
            var result = await _mediator.Send(new LoginCommand(dto));
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}
