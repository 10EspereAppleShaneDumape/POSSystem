using System.ComponentModel.DataAnnotations;

namespace POSSystem1.Models;

public class SaleItem
{
    public int SaleItemId { get; set; }

    [Required]
    public int SaleId { get; set; }
    public virtual Sale? Sale { get; set; }

    [Required]
    public int ProductId { get; set; }
    public virtual Product? Product { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    public decimal Subtotal { get; set; }
}
