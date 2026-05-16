using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.DTOs;
using PurchaseApp.Services.Interfaces;


namespace PurchaseApp.Controllers;

[Authorize]
public class PurchaseController : Controller
{
    private readonly IPurchaseService _purchaseService;
    private readonly AppDbContext _db;

    public PurchaseController(
        IPurchaseService purchaseService,
        AppDbContext db)
    {
        _purchaseService = purchaseService;
        _db = db;
    }

    // =========================
    // PURCHASE LIST
    // =========================

    public async Task<IActionResult> Index()
    {
        var purchases = await _db.PurchaseMasters
            .Include(x => x.Supplier)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();

        return View(purchases);
    }

    // =========================
    // CREATE - GET
    // =========================

    
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDropdowns();

        var dto = new PurchaseCreateDto
        {
            InvoiceDate = DateTime.Today,

            Lines = new List<PurchaseLineDto>
        {
            new PurchaseLineDto()
        }
        };

        return View(dto);
    }

    // =========================
    // CREATE - POST
    // =========================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();

                return View(dto);
            }

            int purchaseId =
                await _purchaseService.CreatePurchaseAsync(dto);

            return RedirectToAction(
                nameof(Detail),
                new { id = purchaseId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);

            await LoadDropdowns();

            return View(dto);
        }
    }

    // =========================
    // DETAIL VIEW
    // =========================

    public async Task<IActionResult> Detail(int id)
    {
        var purchase = await _db.PurchaseMasters
            .Include(x => x.Supplier)
            .Include(x => x.PurchaseDetails)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (purchase == null)
        {
            return NotFound();
        }

        return View(purchase);
    }

    // =========================
    // LOAD DROPDOWNS
    // =========================

    private async Task LoadDropdowns()
    {
        ViewBag.Suppliers = await _db.Suppliers
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();

        ViewBag.Products = await _db.Products
            .Include(x => x.Tax)
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}