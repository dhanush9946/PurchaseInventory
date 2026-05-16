using System.ComponentModel.DataAnnotations;

namespace PurchaseApp.Models.DTOs;

public class PurchaseCreateDto
{
    [Required(ErrorMessage = "Supplier is required.")]
    [Display(Name = "Supplier")]
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Invoice Number is required.")]
    [StringLength(50, ErrorMessage = "Invoice Number cannot exceed 50 characters.")]
    [Display(Name = "Invoice Number")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Invoice Date is required.")]
    [Display(Name = "Invoice Date")]
    [DataType(DataType.Date)]
    public DateTime InvoiceDate { get; set; }

    public List<PurchaseLineDto> Lines { get; set; }
        = new();
}