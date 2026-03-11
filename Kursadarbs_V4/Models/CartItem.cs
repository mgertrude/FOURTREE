namespace Kursadarbs_V4.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImagePath { get; set; }

        // Convenience computed property for views
        public decimal Total => Price * Quantity;
    }
}
