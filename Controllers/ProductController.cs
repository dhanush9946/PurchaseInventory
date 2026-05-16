using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.DTOs;
using PurchaseApp.Services.Interfaces;


namespace PurchaseApp.Controllers;

[Authorize]
public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly AppDbContext _db;

    public ProductController(IProductService productService, AppDbContext db)
    {
        _productService = productService;
        _db = db;
    }

    // GET: Product
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync();
        return View(products);
    }

    // GET: Product/Create
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadDropdowns();
        return View(new ProductCreateDto());
    }

    // POST: Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(dto);
        }

        try
        {
            await _productService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadDropdowns();
            return View(dto);
        }
    }

    // GET: Product/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        
        if (product == null)
        {
            return NotFound();
        }

        var dto = new ProductEditDto
        {
            Id = product.Id,
            Code = product.Code,
            Name = product.Name,
            Category = product.Category,
            CostPrice = product.CostPrice,
            SellingPrice = product.SellingPrice,
            TaxId = product.TaxId,
            IsLotTracking = product.IsLotTracking,
            IsActive = product.IsActive
        };

        await LoadDropdowns();
        return View(dto);
    }

    // POST: Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, ProductEditDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(dto);
        }

        try
        {
            await _productService.UpdateAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadDropdowns();
            return View(dto);
        }
    }

    // POST: Product/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _productService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            // You can optionally pass this error to the view using TempData
            // TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private async Task LoadDropdowns()
    {
        var taxes = await _db.Taxes
            .Where(t => t.IsActive)
            .Select(t => new { t.Id, DisplayName = $"{t.TaxName} ({t.Percentage}%)" })
            .ToListAsync();

        ViewBag.Taxes = new SelectList(taxes, "Id", "DisplayName");
    }
}
