using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.Entities;

public class SalesMaster : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal NetAmount { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Posted"; // Default to Posted for simplicity, or "Draft"

    // Navigation
    public ICollection<SalesDetail> SalesDetails { get; set; } = new List<SalesDetail>();
}
