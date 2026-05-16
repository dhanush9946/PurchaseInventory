namespace PurchaseApp.Models.Entities;

public class PurchaseDetail : BaseEntity
{
    public int PurchaseMasterId { get; set; }

    public int ProductId { get; set; }

    public string LotNumber { get; set; } = string.Empty;

    public DateTime ExpiryDate { get; set; }

    public decimal Quantity { get; set; }

    public decimal Rate { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxPercentage { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal LineTotal { get; set; }

    public decimal NetAmount { get; set; }

    // Navigation
    public PurchaseMaster PurchaseMaster { get; set; } = null!;

    public Product Product { get; set; } = null!;
}