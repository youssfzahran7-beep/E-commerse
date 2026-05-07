using Application.Services.Interfaces;
using Application.Dtos.Vendor;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

public class VendorsController : Controller
{
    private readonly IVendorService _vendorService;
    public VendorsController(IVendorService vendorService) => _vendorService = vendorService;

    public async Task<IActionResult> Index() => View(await _vendorService.GetAllAsync());

    public async Task<IActionResult> Details(Guid id)
    {
        var v = await _vendorService.GetByIdAsync(id);
        return v == null ? NotFound() : View(v);
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var v = await _vendorService.GetByIdAsync(id);
        if (v == null) return NotFound();
        return View(new UpdateVendorDto(v.Id, v.StoreName, v.Description));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateVendorDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _vendorService.UpdateAsync(dto.Id, dto.StoreName, dto.Description);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var v = await _vendorService.GetByIdAsync(id);
        return v == null ? NotFound() : View(v);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _vendorService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
