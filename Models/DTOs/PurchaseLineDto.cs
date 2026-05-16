using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.DTOs;

public class PurchaseLineDto
{
    [Required(ErrorMessage = "Product is required.")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Lot Number is required.")]
    [StringLength(50, ErrorMessage = "Lot Number cannot exceed 50 characters.")]
    public string LotNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Expiry Date is required.")]
    [DataType(DataType.Date)]
    public DateTime ExpiryDate { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "Rate is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Rate must be greater than zero.")]
    public decimal Rate { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Discount cannot be negative.")]
    public decimal DiscountAmount { get; set; }
}