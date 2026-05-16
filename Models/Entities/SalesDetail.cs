using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.Entities;

public class SalesDetail : BaseEntity
{
    public int SalesMasterId { get; set; }

    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal Rate { get; set; }

    public decimal TaxPercentage { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal LineTotal { get; set; }

    public decimal NetAmount { get; set; }

    // Navigation
    public SalesMaster SalesMaster { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
