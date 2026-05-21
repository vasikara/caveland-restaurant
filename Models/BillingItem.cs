namespace CavelandRestaurant.Models
{
    public class BillingItem
    {
        public int BillingItemId { get; set; }

        public int BillId { get; set; }

        public string ? ItemName { get; set; }

        public decimal ? Price { get; set; }

        public int ? Quantity { get; set; }

        public decimal  Total { get; set; }
    }
}
