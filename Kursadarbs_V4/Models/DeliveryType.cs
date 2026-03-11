namespace Kursadarbs_V4.Models
{
    public class DeliveryType
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public decimal Price { get; set; }

        // Soft-delete / visibility flag used by controllers/views
        public bool IsActive { get; set; } = true;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
