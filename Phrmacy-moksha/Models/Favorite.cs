using System.ComponentModel.DataAnnotations;
using YourNamespace.Models;

namespace Pharmacy_management_system.Models
{
    public class Favorite
    {
        [Key]
        public long Id { get; set; }
       
        public long ProductId { get; set; }
        public long userId { get; set; }
        public User user { get; set; }
      
    }
}
