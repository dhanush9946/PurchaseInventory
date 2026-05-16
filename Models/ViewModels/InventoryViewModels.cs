namespace PurchaseApp.Models.ViewModels;

public class StockViewModel
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string LotNumber { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public decimal Quantity { get; set; }
    public DateTime LastUpdated { get; set; }

    public bool IsExpired => ExpiryDate.Date < DateTime.Today;
    
    // Low stock threshold - in a real app, this might come from the Product entity
    public bool IsLowStock => Quantity < 10; 
    
    public bool IsExpiringSoon => !IsExpired && (ExpiryDate.Date - DateTime.Today).TotalDays <= 30;
}

public class InventoryDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalStockLots { get; set; }
    public int LowStockCount { get; set; }
    public int ExpiredLotsCount { get; set; }
    
    public List<StockViewModel> Stocks { get; set; } = new();
}
