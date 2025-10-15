using System.Collections.Generic;
using POSSystem1.Models; 

namespace POSSystem1.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalSales { get; set; }
        public int TotalProducts { get; set; }
        public decimal TodaySales { get; set; }  // ✅ Add this for today’s sales

        // ✅ Add this list for low stock products
        public List<Product> LowStockProducts { get; set; } = new List<Product>();

        // ✅ Keep this for recent sales
        public List<Sale> RecentSales { get; set; } = new List<Sale>();
    }
}
