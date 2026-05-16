namespace PurchaseApp.Models.Entities;

public class Tax : BaseEntity
{
    public string TaxName { get; set; } = string.Empty;

    public decimal Percentage { get; set; }

    public bool IsCompound { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}