namespace CavelandRestaurant.Models.Reports
{
    public class MonthlySalesReport
    {
        public string ? MonthName { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
