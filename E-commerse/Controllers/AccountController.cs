using Application.Dtos.Auth;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;
    public AccountController(IAuthService authService) => _authService = authService;

    // ─── Login ────────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            var result = await _authService.LoginAsync(dto);
            // Store token in cookie for MVC session
            Response.Cookies.Append("jwt_token", result.Token, new CookieOptions
            {
                HttpOnly = true, Secure = true,
                Expires = result.Expires
            });
            TempData["Success"] = $"Welcome back, {result.FullName}!";
            return RedirectToLocal(returnUrl);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    // ─── Register Customer ────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult RegisterCustomer() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterCustomer(RegisterCustomerDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            var result = await _authService.RegisterCustomerAsync(dto);
            TempData["Success"] = $"Account created! Welcome, {result.FullName}.";
            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    // ─── Register Vendor ──────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult RegisterVendor() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterVendor(RegisterVendorDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            var result = await _authService.RegisterVendorAsync(dto);
            TempData["Success"] = $"Vendor account created! Welcome, {result.FullName}.";
            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    // ─── Logout ───────────────────────────────────────────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("jwt_token");
        TempData["Success"] = "Logged out successfully.";
        return RedirectToAction("Login");
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }
}
