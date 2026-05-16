namespace PurchaseApp.Models.Entities;

public class Supplier : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? ContactPhone { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation Property
    public ICollection<PurchaseMaster> Purchases { get; set; }
        = new List<PurchaseMaster>();
}