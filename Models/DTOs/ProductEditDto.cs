using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.DTOs;

public class ProductEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product Code is required.")]
    [StringLength(50, ErrorMessage = "Product Code cannot exceed 50 characters.")]
    [Display(Name = "Product Code")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Product Name is required.")]
    [StringLength(100, ErrorMessage = "Product Name cannot exceed 100 characters.")]
    [Display(Name = "Product Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters.")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "Cost Price is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Cost Price must be greater than zero.")]
    [Display(Name = "Cost Price")]
    public decimal CostPrice { get; set; }

    [Required(ErrorMessage = "Selling Price is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Selling Price must be greater than zero.")]
    [Display(Name = "Selling Price")]
    public decimal SellingPrice { get; set; }

    [Display(Name = "Tax Type")]
    public int? TaxId { get; set; }

    [Display(Name = "Enable Lot Tracking")]
    public bool IsLotTracking { get; set; } = true;

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
