using System;

namespace CavelandRestaurant.Models.Reports
{
    public class ReservationReport
    {
        public int ReservationId { get; set; }
        public string ? CustomerName { get; set; }

        public int TableNumber { get; set; }
        public DateTime ReservationDate { get; set; }

        public string ? Status { get; set; }
    }
}
