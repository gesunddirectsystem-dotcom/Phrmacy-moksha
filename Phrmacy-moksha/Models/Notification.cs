using System;

namespace YourProjectNamespace.Models
{
    public class Notification
    {
        public long Id { get; set; }
        public int DeliveryId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }
}
