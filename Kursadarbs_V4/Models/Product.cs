namespace Kursadarbs_V4.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }

        // FK
        public int CategoryId { get; set; }
        public Category? Category { get; set; } 

        public bool IsActive { get; set; } = true;
    }
}
