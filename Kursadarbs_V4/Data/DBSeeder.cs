using Kursadarbs_V4.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Kursadarbs_V4.Data;
using Kursadarbs_V4.Models;

namespace Kursadarbs_V4.Data
{
    public class DBSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider service)
        {
            try
            {
                var context = service.GetService<ApplicationDbContext>();

                // apply pending migrations if any
                if ((await context.Database.GetPendingMigrationsAsync()).Any())
                {
                    await context.Database.MigrateAsync();
                }

                var userMgr = service.GetService<UserManager<IdentityUser>>();
                var roleMgr = service.GetService<RoleManager<IdentityRole>>();

                // create roles if not exist
                if (!await roleMgr.RoleExistsAsync("Admin"))
                    await roleMgr.CreateAsync(new IdentityRole("Admin"));

                if (!await roleMgr.RoleExistsAsync("User"))
                    await roleMgr.CreateAsync(new IdentityRole("User"));

                // create admin user
                var adminEmail = "admin@gmail.com";
                var admin = await userMgr.FindByEmailAsync(adminEmail);
                if (admin == null)
                {
                    admin = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };
                    await userMgr.CreateAsync(admin, "Admin@123");
                    await userMgr.AddToRoleAsync(admin, "Admin");
                }

                // Seed categories
                if (!context.Categories.Any())
                {
                    var categories = new[]
                    {
                    new Category { Name = "Galdi", Description = "Koka galdi" },
                    new Category { Name = "Gultas", Description = "Ērtas un kvalitatīvas gultas" },
                    new Category { Name = "Krēsli", Description = "Koka krēsli" },
                    new Category { Name = "Dekoratīvie šķīvji", Description = "Dekoratīvie un mākslinieciski šķīvji" }
                };
                    await context.Categories.AddRangeAsync(categories);
                    await context.SaveChangesAsync();
                }

                // Seed delivery types
                if (!context.DeliveryTypes.Any())
                {
                    var deliveries = new[]
                    {
                    new DeliveryType { Name = "Piegāde Rīgā", Description = "Piegāde Rīgas pilsētā", Price = 5m },
                    new DeliveryType { Name = "Piegāde Latvijā", Description = "Piegāde visā Latvijā", Price = 15m },
                    new DeliveryType { Name = "Pašizvešana", Description = "Pašizvešana no noliktavas", Price = 0m }
                };
                    await context.DeliveryTypes.AddRangeAsync(deliveries);
                    await context.SaveChangesAsync();
                }

                // Seed products
                if (!context.Products.Any())
                {
                    var categories = context.Categories.ToList();

                    var products = new List<Product>
                {
                    new Product { Name = "Koka galda komplekts", Description = "Elegants koka galda komplekts 4 personām", Price = 199.99m, CategoryId = categories.First(c=>c.Name=="Galdi").Id, ImagePath="galdse.png"},
                    new Product { Name = "Divstāvīga bērnu gulta", Description = "Divstāvīga koka gulta bērnu istabai", Price = 149.99m, CategoryId = categories.First(c=>c.Name=="Gultas").Id, ImagePath="gulta2v.png" },
                    new Product { Name = "Eleganti krēsls", Description = "Elegants dizains", Price = 59.99m, CategoryId = categories.First(c=>c.Name=="Krēsli").Id, ImagePath="kresls.png" },
                    new Product { Name = "Dekoratīvs šķīvis", Description = "Elegants dekoratīvs šķīvis", Price = 29.99m, CategoryId = categories.First(c=>c.Name=="Dekoratīvie šķīvji").Id, ImagePath="skivis.png" },
                    new Product { Name = "Rakstāmgalds", Description = "Elegants rakstāmgalds", Price = 249.99m, CategoryId = categories.First(c=>c.Name=="Galdi").Id, ImagePath="rakstamgalds.png" },
                    new Product { Name = "Divvietīga gulta", Description = "Ērta divvietīga gulta ar matraču atbalstu", Price = 179.99m, CategoryId = categories.First(c=>c.Name=="Gultas").Id, ImagePath="gulta.png"},
                    
                };

                    await context.Products.AddRangeAsync(products);
                    await context.SaveChangesAsync();

                    if (!context.OrderStatuses.Any())
                    {
                        context.OrderStatuses.AddRange(
                            new OrderStatus { StatusName = "New" },
                            new OrderStatus { StatusName = "Processing" },
                            new OrderStatus { StatusName = "Shipped" },
                            new OrderStatus { StatusName = "Completed" }
                        );
                        context.SaveChanges();
                    }

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Seeding error: " + ex.Message);
            }
        }
    }
}