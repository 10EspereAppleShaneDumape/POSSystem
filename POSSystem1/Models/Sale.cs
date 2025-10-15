using System.ComponentModel.DataAnnotations;

namespace POSSystem1.Models
{
    public class Sale
    {
        public int SaleId { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        public decimal TotalAmount { get; set; }

        // ✅ Add this missing property
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Completed";  // Default value

        public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
