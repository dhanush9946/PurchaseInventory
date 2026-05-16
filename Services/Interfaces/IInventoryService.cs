using PurchaseApp.Models.ViewModels;

namespace PurchaseApp.Services.Interfaces;

public interface IInventoryService
{
    Task<IEnumerable<StockViewModel>> GetAllStockAsync();
    Task<IEnumerable<StockViewModel>> GetLowStockAsync();
    Task<IEnumerable<StockViewModel>> GetExpiringStockAsync();
    Task<IEnumerable<StockViewModel>> SearchStockAsync(string search);
    Task<InventoryDashboardViewModel> GetDashboardSummaryAsync();
}
