namespace PurchaseApp.Models.Entities;

public class Product : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Category { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public int? TaxId { get; set; }

    public bool IsLotTracking { get; set; } = true;

    public bool IsActive { get; set; } = true;

    // Navigation
    public Tax? Tax { get; set; }

    public ICollection<PurchaseDetail> PurchaseDetails { get; set; }
        = new List<PurchaseDetail>();
}