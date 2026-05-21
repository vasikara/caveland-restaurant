using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CavelandRestaurant.Models
{
    public class Menu
    {
        public int MenuId { get; set; }

        [Required(ErrorMessage = "Item name required")]
        public string ? ItemName { get; set; }

        public string ? Category { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string ? Description { get; set; }

        public string ? ImagePath { get; set; }

        public bool IsAvailable { get; set; }

        // for upload only
        public IFormFile ? ImageFile { get; set; }
    }
}
