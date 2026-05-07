using Application.Services.Interfaces;
using Application.Dtos.Product;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    public ProductsController(IProductService productService) => _productService = productService;

    public async Task<IActionResult> Index() => View(await _productService.GetAllAsync());

    public async Task<IActionResult> Details(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);
        return product == null ? NotFound() : View(product);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _productService.AddAsync(dto.Name, dto.Description, dto.Price, dto.Stock, dto.Category);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var p = await _productService.GetByIdAsync(id);
        if (p == null) return NotFound();
        return View(new UpdateProductDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Category));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateProductDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _productService.UpdateAsync(dto.Id, dto.Name, dto.Description, dto.Price, dto.Stock, dto.Category);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var p = await _productService.GetByIdAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _productService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
