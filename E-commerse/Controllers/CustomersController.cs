using Application.Services.Interfaces;
using Application.Dtos.Customer;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

public class CustomersController : Controller
{
    private readonly ICustomerService _customerService;
    public CustomersController(ICustomerService customerService) => _customerService = customerService;

    public async Task<IActionResult> Index() => View(await _customerService.GetAllAsync());

    public async Task<IActionResult> Details(Guid id)
    {
        var c = await _customerService.GetByIdAsync(id);
        return c == null ? NotFound() : View(c);
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var c = await _customerService.GetByIdAsync(id);
        if (c == null) return NotFound();
        return View(new UpdateCustomerDto(c.Id, c.Address, c.PhoneNumber));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateCustomerDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _customerService.UpdateAsync(dto.Id, dto.Address, dto.PhoneNumber);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var c = await _customerService.GetByIdAsync(id);
        return c == null ? NotFound() : View(c);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _customerService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
