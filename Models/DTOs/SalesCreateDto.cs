using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.DTOs;

public class SalesCreateDto
{
    [Required(ErrorMessage = "Customer Name is required.")]
    [StringLength(100, ErrorMessage = "Customer Name cannot exceed 100 characters.")]
    [Display(Name = "Customer Name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Invoice Number is required.")]
    [StringLength(50, ErrorMessage = "Invoice Number cannot exceed 50 characters.")]
    [Display(Name = "Invoice Number")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Invoice Date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Invoice Date")]
    public DateTime InvoiceDate { get; set; } = DateTime.Today;

    [MinLength(1, ErrorMessage = "At least one sales line is required.")]
    public List<SalesLineDto> Lines { get; set; } = new();
}
