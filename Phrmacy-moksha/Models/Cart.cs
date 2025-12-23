using System.ComponentModel.DataAnnotations;
using YourNamespace.Models;

namespace Pharmacy_management_system.Models
{
    public class Cart
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long productId { get; set; } 
        public int quantity { get; set; }  
        

        public long userId { get; set; }
        public User? User { get; set; }
    }
}
