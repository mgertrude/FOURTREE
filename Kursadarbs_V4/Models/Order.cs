using Microsoft.AspNetCore.Identity;

namespace Kursadarbs_V4.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public IdentityUser User { get; set; } = null!;

        // Customer info (stored on order)
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;

        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Saņemts";

        public int DeliveryTypeId { get; set; }
        public DeliveryType DeliveryType { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

}
