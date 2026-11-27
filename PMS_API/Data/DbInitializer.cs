using Microsoft.EntityFrameworkCore;
using PMS_API.Models;

namespace PMS_API.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context, IWebHostEnvironment environment, ILogger logger)
        {
            try
            {
                // Ensure wwwroot/uploads folder exists
                string uploadsFolder = Path.Combine(
                    environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
                    "uploads"
                );
                Directory.CreateDirectory(uploadsFolder);

                // Ensure database and schema are created
                await context.Database.EnsureCreatedAsync();

                // Seed initial products if table is empty
                if (!await context.Products.AnyAsync())
                {
                    var seedProducts = new List<Product>
                    {
                        new()
                        {
                            Title = "Classic Denim Jacket",
                            Description = "Premium indigo denim outerwear",
                            Image = "/uploads/denim-jacket.jpg",
                            Price = 4500,
                            Quantity = 15,
                            Status = "Active"
                        },
                        new()
                        {
                            Title = "Silk Evening Gown",
                            Description = "Tailored elegant emerald gown",
                            Image = "/uploads/silk-gown.jpg",
                            Price = 12500,
                            Quantity = 8,
                            Status = "Active"
                        },
                        new()
                        {
                            Title = "Minimalist White Sneaker",
                            Description = "Full-grain calfskin leather sneaker",
                            Image = "/uploads/white-sneaker.jpg",
                            Price = 6200,
                            Quantity = 25,
                            Status = "Active"
                        }
                    };

                    await context.Products.AddRangeAsync(seedProducts);
                    await context.SaveChangesAsync();
                    logger.LogInformation("Database seeded with {Count} initial products.", seedProducts.Count);
                }
                else
                {
                    logger.LogInformation("Database already contains product records.");
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "DbInitializer non-blocking notice: Ensure SQL Server LocalDB is running for persistent storage.");
            }
        }
    }
}
