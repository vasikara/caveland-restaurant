using System;

namespace CavelandRestaurant.Models.Reports
{
    public class CustomRangeReport
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        public string ? CustomerName { get; set; }
        public decimal GrandTotal { get; set; }

        public string ? PaymentMethod { get; set; }
        public string ? PaymentStatus { get; set; }
    }
}
