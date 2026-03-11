using Kursadarbs_V4.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kursadarbs_V4.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
            public DbSet<Category> Categories { get; set; } = default!;
            public DbSet<Product> Products { get; set; } = default!;
            public DbSet<DeliveryType> DeliveryTypes { get; set; } = default!;
            public DbSet<Order> Orders { get; set; } = default!;
            public DbSet<OrderItem> OrderItems { get; set; } = default!;

        public DbSet<OrderStatus> OrderStatuses { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // automātiski filtrē neaktīvus produktus
                modelBuilder.Entity<Product>()
                    .HasQueryFilter(p => p.IsActive);
            }
        

    }
}
    

