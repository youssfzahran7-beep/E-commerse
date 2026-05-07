using Application.Services.Interfaces;
using Application.Dtos.Cart;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

public class CartsController : Controller
{
    private readonly ICartService _cartService;
    public CartsController(ICartService cartService) => _cartService = cartService;

    public async Task<IActionResult> Index() => View(await _cartService.GetAllAsync());

    public async Task<IActionResult> Details(Guid id)
    {
        var cart = await _cartService.GetByIdAsync(id);
        return cart == null ? NotFound() : View(cart);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCartDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _cartService.CreateAsync(dto.CustomerId);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var cart = await _cartService.GetByIdAsync(id);
        return cart == null ? NotFound() : View(cart);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _cartService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
