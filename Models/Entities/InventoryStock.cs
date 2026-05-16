namespace PurchaseApp.Models.Entities;

public class InventoryStock : BaseEntity
{
    public int ProductId { get; set; }

    public string LotNumber { get; set; } = string.Empty;

    public DateTime ExpiryDate { get; set; }

    public decimal Quantity { get; set; }

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product Product { get; set; } = null!;
}