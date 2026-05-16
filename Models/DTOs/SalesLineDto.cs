using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.DTOs;

public class SalesLineDto
{
    [Required(ErrorMessage = "Product is required.")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "Rate is required.")]
    [Range(0, double.MaxValue, ErrorMessage = "Rate cannot be negative.")]
    public decimal Rate { get; set; }
}
