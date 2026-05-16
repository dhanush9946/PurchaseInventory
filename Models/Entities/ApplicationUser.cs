using Microsoft.AspNetCore.Identity;

namespace PurchaseApp.Models.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
