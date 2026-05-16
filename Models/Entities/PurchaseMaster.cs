namespace PurchaseApp.Models.Entities;

public class PurchaseMaster : BaseEntity
{
    public int SupplierId { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal NetAmount { get; set; }

    public string Status { get; set; } = "Draft";

    // Navigation
    public Supplier Supplier { get; set; } = null!;

    public ICollection<PurchaseDetail> PurchaseDetails { get; set; }
        = new List<PurchaseDetail>();
}