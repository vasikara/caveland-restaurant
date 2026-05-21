using System;

namespace CavelandRestaurant.Models.Reports
{
    public class PaymentReport
    {
        public int PaymentId { get; set; }
        public int BillId { get; set; }

        public string ? PaymentMethod { get; set; }
        public decimal Amount { get; set; }

        public string ? PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
