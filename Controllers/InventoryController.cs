using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseApp.Services.Interfaces;


namespace PurchaseApp.Controllers;

[Authorize]
public class InventoryController : Controller
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // GET: Inventory
    public async Task<IActionResult> Index()
    {
        var summary = await _inventoryService.GetDashboardSummaryAsync();
        summary.Stocks = (await _inventoryService.GetAllStockAsync()).ToList();
        
        return View(summary);
    }

    // GET: Inventory/LowStock
    public async Task<IActionResult> LowStock()
    {
        var stocks = await _inventoryService.GetLowStockAsync();
        return View(stocks);
    }

    // GET: Inventory/Expiring
    public async Task<IActionResult> Expiring()
    {
        var stocks = await _inventoryService.GetExpiringStockAsync();
        return View(stocks);
    }

    // GET: Inventory/Search?q=...
    public async Task<IActionResult> Search(string q)
    {
        ViewBag.SearchTerm = q;
        
        var summary = await _inventoryService.GetDashboardSummaryAsync();
        var searchResults = await _inventoryService.SearchStockAsync(q);
        
        summary.Stocks = searchResults.ToList();
        
        return View("Index", summary);
    }
}
