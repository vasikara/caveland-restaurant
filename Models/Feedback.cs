using System;
using System.ComponentModel.DataAnnotations;

namespace CavelandRestaurant.Models
{
    public class Feedback
    {
        public int FeedbackId { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(100)]
        public string ? CustomerName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(100)]
        public string ? Email { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int  Rating { get; set; }

        [Required(ErrorMessage = "Comments are required")]
        [StringLength(500)]
        public string ? Comments { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedDate { get; set; }
    }
}
