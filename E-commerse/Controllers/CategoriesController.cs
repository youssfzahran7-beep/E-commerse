using Application.Services.Interfaces;
using Application.Dtos.Category;
using Microsoft.AspNetCore.Mvc;

namespace E_commerse.Controllers;

public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService) => _categoryService = categoryService;

    public async Task<IActionResult> Index() => View(await _categoryService.GetAllAsync());

    public async Task<IActionResult> Details(Guid id)
    {
        var cat = await _categoryService.GetByIdAsync(id);
        return cat == null ? NotFound() : View(cat);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _categoryService.AddAsync(dto.Name, dto.Description);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var cat = await _categoryService.GetByIdAsync(id);
        if (cat == null) return NotFound();
        return View(new UpdateCategoryDto(cat.Id, cat.Name, cat.Description));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _categoryService.UpdateAsync(dto.Id, dto.Name, dto.Description);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var cat = await _categoryService.GetByIdAsync(id);
        return cat == null ? NotFound() : View(cat);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _categoryService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
