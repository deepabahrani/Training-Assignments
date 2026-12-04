using eCommerce.Dal;
using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace eCommerce.Infrastructure.Seeding;

/// <summary>
/// Development-only starter catalogue so the storefront has something to show on a fresh database.
/// It is switched on by "Seed:Enabled" in appsettings.Development.json, applies pending migrations
/// first, and does nothing when categories already exist - so it never touches real data.
/// Every picture below is a file that ships in wwwroot/Images.
/// </summary>
public static class CatalogSeeder
{
    public static async Task SeedCatalogAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();
        var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("CatalogSeeder");

        try
        {
            await db.Database.MigrateAsync();

            if (await db.Categories.AnyAsync())
            {
                log.LogInformation("Catalogue already has categories - seeding skipped.");
                return;
            }

            var categories = new[]
            {
                new Category { CategoryName = "Boots", Description = "Leather and suede boots for trails, cold mornings and city streets.", Picture = "Images/woodland_b_m_1.jpeg" },
                new Category { CategoryName = "Casual", Description = "Loafers, moccasins and slip-ons that go with almost everything.", Picture = "Images/bata_c_m_2.jpeg" },
                new Category { CategoryName = "Sneakers", Description = "Everyday trainers and court shoes, built for comfort.", Picture = "Images/nike_l_m_3.jpg" },
                new Category { CategoryName = "Football", Description = "Studs and turf shoes for firm ground and artificial pitches.", Picture = "Images/nike_soc_w_1.jpeg" }
            };

            var products = BuildProducts(categories);

            db.Categories.AddRange(categories);
            db.Products.AddRange(products);
            await db.SaveChangesAsync();

            log.LogInformation("Seeded {Categories} categories and {Products} products.", categories.Length, products.Count);
        }
        catch (Exception ex)
        {
            log.LogError(ex,
                "Could not prepare the database. If this is the first run, create the pending migration once: " +
                "dotnet ef migrations add AddStorefrontFluentApi --project eCommerce.Dal --startup-project eCommerce.Mvc.UI --output-dir Migrations");
        }
    }

    // c = index into the categories array: 0 Boots, 1 Casual, 2 Sneakers, 3 Football.
    private record Row(string File, string Name, int C, string Gender, string Type, decimal Mrp, int Off,
        decimal Rating, int Reviews, int Qty, string MadeIn, string About);

    private static List<Product> BuildProducts(Category[] categories)
    {
        Row[] rows =
        {
            // Boots
            new("bata_b_m_1.jpg", "Bata Ridge Hiking Boot", 0, "Men", "Hiking boot", 6499, 15, 4.6m, 212, 14, "India", "Full-grain leather upper with a contrast sole and red laces. Made for uneven ground."),
            new("campus_b_m_1.jpg", "Campus Winter Trek Boot", 0, "Men", "Trek boot", 3299, 30, 4.3m, 340, 22, "India", "Fleece-lined collar and a grippy rubber outsole for cold-weather walks."),
            new("woodland_b_m_1.jpeg", "Woodland Leather Trail Boot", 0, "Men", "Trail boot", 7995, 10, 4.7m, 518, 9, "India", "Oiled leather with a padded ankle and a durable lugged sole."),
            new("woodland_b_m_2.jpg", "Woodland Buckle Ankle Boot", 0, "Men", "Ankle boot", 5495, 20, 4.4m, 96, 6, "India", "Soft tan leather with a side buckle and a flexible walking sole."),
            new("bata_b_w_1.jpeg", "Bata Lace-up Ankle Boot", 0, "Women", "Ankle boot", 3999, 20, 4.5m, 187, 18, "India", "Rounded toe, lace-up front and a low block heel in warm brown leather."),
            new("bata_b_w_2.jpg", "Bata Zip Heeled Boot", 0, "Women", "Heeled boot", 4499, 25, 4.2m, 64, 5, "India", "Blue suede with a side zip and a stacked heel."),
            new("campus_b_w_1.jpg", "Campus Suede Block-Heel Boot", 0, "Women", "Heeled boot", 2999, 20, 4.1m, 75, 12, "India", "Lace-up suede boot with a stable block heel in a soft neutral shade."),
            new("woodland_b_w_1.jpg", "Woodland Shearling Ankle Boot", 0, "Women", "Ankle boot", 5495, 15, 4.6m, 143, 8, "India", "Warm shearling trim around the ankle with a cushioned footbed."),

            // Casual
            new("bata_c_m_1.jpeg", "Bata Suede Penny Loafer", 1, "Men", "Loafer", 2799, 10, 4.4m, 301, 25, "India", "Classic penny loafer in brown suede with a flexible leather sole."),
            new("bata_c_m_2.jpeg", "Bata Tassel Loafer", 1, "Men", "Loafer", 3199, 15, 4.3m, 128, 16, "India", "Textured leather with tassel detail. Smart enough for the office."),
            new("campus_c_m_1.jpeg", "Campus Blue Boat Shoe", 1, "Men", "Boat shoe", 2299, 25, 4.2m, 254, 30, "India", "Light slip-on with a soft lining and a non-marking sole."),
            new("puma_c_m_1.jpg", "Puma Black Slip-on", 1, "Men", "Slip-on sneaker", 3999, 20, 4.5m, 410, 40, "Vietnam", "Easy slip-on with a stretch collar and a lightweight cushioned sole."),
            new("bata_c_w_1.jpeg", "Bata Green Moccasin", 1, "Women", "Moccasin", 2499, 20, 4.0m, 58, 11, "India", "Perforated leather moccasin with a flexible rubber sole."),
            new("campus_c_w_2.jpeg", "Campus Tan Tassel Loafer", 1, "Women", "Loafer", 2699, 15, 4.3m, 172, 19, "India", "Soft tan loafer with a tassel and a cushioned insole."),
            new("campus_c_w_3.jpeg", "Campus Coral Slip-on", 1, "Women", "Slip-on", 1999, 30, 4.1m, 89, 21, "India", "Coral leather slip-on with a padded footbed for all-day wear."),
            new("sparx_c_w_1.jpeg", "Sparx Patent Tassel Loafer", 1, "Women", "Loafer", 1799, 10, 3.9m, 47, 13, "India", "Glossy patent finish with tassel detail and a comfortable low heel."),

            // Sneakers
            new("nike_l_m_1.jpg", "Nike Retro High-Top", 2, "Men", "High-top sneaker", 11995, 10, 4.4m, 920, 7, "Vietnam", "Leather high-top in gold, white and black with a cushioned midsole."),
            new("nike_l_m_2.jpg", "Nike Court Low Black", 2, "Men", "Low-top sneaker", 8995, 15, 4.5m, 366, 17, "Vietnam", "Black low-top with a cupsole and a padded collar."),
            new("nike_l_m_3.jpg", "Nike Air Runner", 2, "Men", "Running shoe", 9995, 20, 4.6m, 705, 20, "Vietnam", "Breathable mesh upper with a visible air cushion for everyday running."),
            new("campus_l_m_2.jpg", "Campus Street Sneaker", 2, "Men", "High-top sneaker", 2499, 30, 4.0m, 133, 26, "India", "Mixed-material high-top with a chunky sole."),
            new("nike_l_w_1.jpg", "Nike Air Cushion Trainer", 2, "Women", "Running shoe", 10995, 10, 4.3m, 488, 10, "Vietnam", "Lightweight trainer with a thick air-cushioned heel."),
            new("nike_l_w_2.jpg", "Nike Retro High Green", 2, "Women", "High-top sneaker", 11495, 0, 4.2m, 275, 0, "Vietnam", "High-top in green and black with a classic leather build."),
            new("campus_l_w_1.jpg", "Campus Pastel Trainer", 2, "Women", "Trainer", 2799, 25, 4.2m, 91, 15, "India", "Suede and mesh trainer in soft pink and grey."),
            new("puma_l_w_1.jpg", "Puma Court Classic White", 2, "Women", "Low-top sneaker", 4499, 25, 4.4m, 322, 24, "Vietnam", "Perforated white leather with a clean court silhouette."),

            // Football
            new("adidas_soc_m_1.jpeg", "Adidas Firm-Ground Boot", 3, "Men", "Firm-ground boot", 7999, 20, 4.5m, 198, 12, "Indonesia", "Textured striker boot with a snug sock-like fit and a studded plate."),
            new("nike_soc_m_1.jpeg", "Nike Green Volt Football Boot", 3, "Men", "Firm-ground boot", 8499, 10, 4.6m, 264, 9, "Vietnam", "Bright synthetic upper with a lightweight stud plate."),
            new("puma_soc_m_1.jpeg", "Puma Black Turf Shoe", 3, "Men", "Turf shoe", 4999, 30, 4.2m, 142, 18, "Vietnam", "Low-profile black turf shoe with a dense stud pattern for artificial pitches."),
            new("puma_soc_m_2.png", "Puma Orange Grey Boot", 3, "Men", "Firm-ground boot", 5999, 15, 4.3m, 77, 14, "Vietnam", "Orange and grey boot with a flexible forefoot for quick turns."),
            new("adidas_soc_w_1.jpeg", "Adidas Red Black Football Boot", 3, "Women", "Firm-ground boot", 6999, 15, 4.4m, 112, 11, "Indonesia", "Red and black boot with a laceless-look upper and a firm-ground plate."),
            new("adidas_soc_w_2.jpeg", "Adidas Pink Speed Boot", 3, "Women", "Firm-ground boot", 6499, 25, 4.3m, 83, 8, "Indonesia", "Light pink speed boot built for sprinting on firm ground."),
            new("nike_soc_w_1.jpeg", "Nike White Blue Football Boot", 3, "Women", "Firm-ground boot", 7999, 20, 4.5m, 156, 13, "Vietnam", "White boot with blue accents and a responsive stud layout."),
            new("reebook_soc_w1.jpeg", "Reebok Pink Lime Football Boot", 3, "Women", "Firm-ground boot", 5499, 20, 4.1m, 64, 10, "India", "High-visibility pink and lime boot with a cushioned insole.")
        };

        var made = new DateTime(2026, 3, 1);

        return rows.Select((r, i) => new Product
        {
            ProductName = r.Name,
            Description = r.About,
            UnitPrice = r.Mrp,
            Discount = r.Off,
            Rating = r.Rating,
            ReviewCount = r.Reviews,
            Quantity = r.Qty,
            Gender = r.Gender,
            ShoeType = r.Type,
            MadeIn = r.MadeIn,
            WarrantyPeriod = r.Mrp >= 8000 ? "1 year" : "6 months",
            ReturnPolicy = r.Mrp >= 8000 ? "15-day returns" : "7-day returns",
            ManufacturingDate = made.AddDays(-(i % 6) * 30),
            Picture = $"Images/{r.File}",
            Category = categories[r.C]
        }).ToList();
    }
}
