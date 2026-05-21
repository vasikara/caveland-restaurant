using System;
using System.ComponentModel.DataAnnotations;

namespace CavelandRestaurant.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        [Required]
        public string ? CustomerName { get; set; }
        [Required]
        public string ? PaymentMethod { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string ? TransactionNumber { get; set; }

        public string ? Remarks { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}