using System;
using System.ComponentModel.DataAnnotations;

namespace CavelandRestaurant.Models
{
    public class TableReservation
    {
        public int ReservationId { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(100)]
        public string ? CustomerName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(100)]
        public string ? Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(15)]
        public string ? Phone { get; set; }

        [Required(ErrorMessage = "Reservation date is required")]
        [DataType(DataType.Date)]
        public DateTime ReservationDate { get; set; }

        [Required(ErrorMessage = "Reservation time is required")]
        [DataType(DataType.Time)]
        public TimeSpan ReservationTime { get; set; }

        [Required(ErrorMessage = "Number of guests is required")]
        [Range(1, 50, ErrorMessage = "Guests must be between 1 and 50")]
        public int NumberOfGuests { get; set; }

        [Required(ErrorMessage = "Table type is required")]
        public string ? TableType { get; set; }   // AC / Non-AC / Family / VIP

        public string Status { get; set; } = "Pending";

        public DateTime CreatedDate { get; set; }
    }
}
