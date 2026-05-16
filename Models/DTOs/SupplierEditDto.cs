using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.DTOs;

public class SupplierEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Supplier Code is required.")]
    [StringLength(50, ErrorMessage = "Supplier Code cannot exceed 50 characters.")]
    [Display(Name = "Supplier Code")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Supplier Name is required.")]
    [StringLength(100, ErrorMessage = "Supplier Name cannot exceed 100 characters.")]
    [Display(Name = "Supplier Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(10, MinimumLength = 10, ErrorMessage = "Contact Phone must be exactly 10 digits.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Contact Phone must contain only 10 numeric digits.")]
    [Display(Name = "Contact Phone")]
    public string? ContactPhone { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
