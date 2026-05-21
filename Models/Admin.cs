using System;
using System.ComponentModel.DataAnnotations;

namespace CavelandRestaurant.Models
{
    public class Admin
    {
        public int AdminId { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string ? FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(100)]
        public string ? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(255, MinimumLength = 6,
            ErrorMessage = "Password must be at least 6 characters")]
        public string ? PasswordHash { get; set; }

        [Required(ErrorMessage = "Role is required")]
        [StringLength(50)]
        public string ? Role { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Enter a valid phone number")]
        [StringLength(15)]
        public string ? Phone { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
