using System;
using System.Collections.Generic;

namespace CavelandRestaurant.Models
{
    public class Billing
    {
        public int BillId { get; set; }

        public int OrderId { get; set; }

        public string ? CustomerName { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal Tax { get; set; }

        public decimal GrandTotal { get; set; }

        public string ? PaymentMode { get; set; }

        public string ? PaymentStatus { get; set; }

        public DateTime CreatedDate { get; set; }

        // For billing items
        public List <BillingItem> ? Items { get; set; }
    }
}
