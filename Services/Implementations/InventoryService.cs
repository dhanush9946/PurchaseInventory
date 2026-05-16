using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.ViewModels;
using PurchaseApp.Services.Interfaces;

namespace PurchaseApp.Services.Implementations;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<StockViewModel>> GetAllStockAsync()
    {
        return await _db.InventoryStocks
            .AsNoTracking()
            .Include(s => s.Product)
            .OrderBy(s => s.ExpiryDate)
            .Select(s => new StockViewModel
            {
                ProductCode = s.Product.Code,
                ProductName = s.Product.Name,
                LotNumber = s.LotNumber,
                ExpiryDate = s.ExpiryDate,
                Quantity = s.Quantity,
                LastUpdated = s.LastUpdated
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<StockViewModel>> GetLowStockAsync()
    {
        return await _db.InventoryStocks
            .AsNoTracking()
            .Include(s => s.Product)
            .Where(s => s.Quantity < 10)
            .OrderBy(s => s.Quantity)
            .Select(s => new StockViewModel
            {
                ProductCode = s.Product.Code,
                ProductName = s.Product.Name,
                LotNumber = s.LotNumber,
                ExpiryDate = s.ExpiryDate,
                Quantity = s.Quantity,
                LastUpdated = s.LastUpdated
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<StockViewModel>> GetExpiringStockAsync()
    {
        var targetDate = DateTime.Today.AddDays(30);

        return await _db.InventoryStocks
            .AsNoTracking()
            .Include(s => s.Product)
            .Where(s => s.ExpiryDate.Date >= DateTime.Today && s.ExpiryDate.Date <= targetDate)
            .OrderBy(s => s.ExpiryDate)
            .Select(s => new StockViewModel
            {
                ProductCode = s.Product.Code,
                ProductName = s.Product.Name,
                LotNumber = s.LotNumber,
                ExpiryDate = s.ExpiryDate,
                Quantity = s.Quantity,
                LastUpdated = s.LastUpdated
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<StockViewModel>> SearchStockAsync(string search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return await GetAllStockAsync();

        return await _db.InventoryStocks
            .AsNoTracking()
            .Include(s => s.Product)
            .Where(s => s.Product.Name.Contains(search) || 
                        s.Product.Code.Contains(search) || 
                        s.LotNumber.Contains(search))
            .OrderBy(s => s.ExpiryDate)
            .Select(s => new StockViewModel
            {
                ProductCode = s.Product.Code,
                ProductName = s.Product.Name,
                LotNumber = s.LotNumber,
                ExpiryDate = s.ExpiryDate,
                Quantity = s.Quantity,
                LastUpdated = s.LastUpdated
            })
            .ToListAsync();
    }

    public async Task<InventoryDashboardViewModel> GetDashboardSummaryAsync()
    {
        var totalProducts = await _db.Products.CountAsync(p => p.IsActive);
        var totalLots = await _db.InventoryStocks.CountAsync();
        var lowStockCount = await _db.InventoryStocks.CountAsync(s => s.Quantity < 10);
        var expiredCount = await _db.InventoryStocks.CountAsync(s => s.ExpiryDate.Date < DateTime.Today);

        return new InventoryDashboardViewModel
        {
            TotalProducts = totalProducts,
            TotalStockLots = totalLots,
            LowStockCount = lowStockCount,
            ExpiredLotsCount = expiredCount
        };
    }
}
