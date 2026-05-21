using System;

namespace CavelandRestaurant.Models.Reports
{
    public class DailySalesReport
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ? CustomerName { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal Tax { get; set; }
        public decimal GrandTotal { get; set; }
    }
}
