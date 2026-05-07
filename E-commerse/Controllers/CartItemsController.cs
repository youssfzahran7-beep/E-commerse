using Application.Services.Interfaces;
using Application.Dtos.CartItem;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

public class CartItemsController : Controller
{
    private readonly ICartItemService _cartItemService;
    public CartItemsController(ICartItemService cartItemService) => _cartItemService = cartItemService;

    public async Task<IActionResult> Index(Guid cartId)
    {
        ViewBag.CartId = cartId;
        return View(await _cartItemService.GetByCartIdAsync(cartId));
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var item = await _cartItemService.GetByIdAsync(id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create(Guid cartId) => View(new CreateCartItemDto(cartId, Guid.Empty, 1, 0));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCartItemDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _cartItemService.AddAsync(dto.CartId, dto.ProductId, dto.Quantity, dto.UnitPrice);
        return RedirectToAction(nameof(Index), new { cartId = dto.CartId });
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var item = await _cartItemService.GetByIdAsync(id);
        if (item == null) return NotFound();
        return View(new UpdateCartItemDto(item.Id, item.Quantity, item.UnitPrice));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateCartItemDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _cartItemService.UpdateAsync(dto.Id, dto.Quantity, dto.UnitPrice);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var item = await _cartItemService.GetByIdAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id, Guid cartId)
    {
        await _cartItemService.DeleteAsync(id);
        return RedirectToAction(nameof(Index), new { cartId });
    }
}
