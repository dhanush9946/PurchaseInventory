using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.DTOs;
using PurchaseApp.Services.Interfaces;


namespace PurchaseApp.Controllers;

[Authorize]
public class SalesController : Controller
{
    private readonly ISalesService _salesService;
    private readonly AppDbContext _db;

    public SalesController(ISalesService salesService, AppDbContext db)
    {
        _salesService = salesService;
        _db = db;
    }

    // =========================
    // SALES LIST
    // =========================
    public async Task<IActionResult> Index()
    {
        var sales = await _salesService.GetAllSalesAsync();
        return View(sales);
    }

    // =========================
    // CREATE - GET
    // =========================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadProducts();

        var dto = new SalesCreateDto
        {
            InvoiceDate = DateTime.Today,
            Lines = new List<SalesLineDto> { new SalesLineDto() }
        };

        return View(dto);
    }

    // =========================
    // CREATE - POST
    // =========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SalesCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await LoadProducts();
                return View(dto);
            }

            int saleId = await _salesService.CreateSaleAsync(dto);

            return RedirectToAction(nameof(Detail), new { id = saleId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            await LoadProducts();
            return View(dto);
        }
        catch (Exception)
        {
            ModelState.AddModelError("", "An unexpected error occurred while posting the sale.");
            await LoadProducts();
            return View(dto);
        }
    }

    // =========================
    // DETAIL VIEW
    // =========================
    public async Task<IActionResult> Detail(int id)
    {
        var sale = await _salesService.GetSaleDetailAsync(id);
        if (sale == null)
        {
            return NotFound();
        }
        return View(sale);
    }

    // =========================
    // HELPERS
    // =========================
    private async Task LoadProducts()
    {
        ViewBag.Products = await _db.Products
            .AsNoTracking()
            .Include(p => p.Tax)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}
