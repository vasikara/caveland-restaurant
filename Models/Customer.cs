using System;
using System.ComponentModel.DataAnnotations;

namespace CavelandRestaurant.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        public string ? FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter valid email address")]
        [StringLength(100)]
        public string ? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(255)]
        [DataType(DataType.Password)]
        public string ? PasswordHash { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(15)]
        public string ? Phone { get; set; }

        [StringLength(250)]
        public string ? Address { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string ? Status { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
