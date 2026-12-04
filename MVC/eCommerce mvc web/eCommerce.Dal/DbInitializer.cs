using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Dal;

/// <summary>Seeds a starter catalogue (only when the database has no categories).</summary>
public static class DbInitializer
{
    public static async Task SeedAsync(ECommerceDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        var boots = new Category { CategoryName = "Boots", Description = "Ankle and trail boots made for every season.", Picture = "Images/woodland_b_m_1.jpeg" };
        var casual = new Category { CategoryName = "Loafers & Casual", Description = "Easy slip-ons and loafers for everyday ease.", Picture = "Images/bata_c_m_2.jpeg" };
        var sneakers = new Category { CategoryName = "Sneakers", Description = "Lifestyle sneakers with a clean, modern look.", Picture = "Images/nike_l_w_1.jpg" };
        var football = new Category { CategoryName = "Football", Description = "Studs and boots built for grip and speed.", Picture = "Images/nike_soc_m_1.jpeg" };

        db.Categories.AddRange(boots, casual, sneakers, football);
        await db.SaveChangesAsync();

        Product Make(Category c, string name, string type, string gender, decimal mrp, int discount,
                     string picture, decimal rating, int reviews, int qty, string description) => new()
        {
            ProductName = name,
            ShoeType = type,
            Gender = gender,
            UnitPrice = mrp,
            Discount = discount,
            Picture = picture,
            Rating = rating,
            ReviewCount = reviews,
            Quantity = qty,
            Description = description,
            Category = c,
            ManufacturingDate = new DateTime(2026, 3, 1),
            MadeIn = "India",
            WarrantyPeriod = "6 months",
            ReturnPolicy = "7-day easy returns"
        };

        db.Products.AddRange(
            // Boots
            Make(boots, "Trail Hiker Boot", "Boot", "Men", 7999, 25, "Images/bata_b_m_1.jpg", 4.5m, 214, 18, "Leather hiking boot with red laces and a grippy, cushioned sole for weekend trails."),
            Make(boots, "Tan Lace-Up Ankle Boot", "Boot", "Women", 4999, 30, "Images/bata_b_w_1.jpg", 4.4m, 168, 25, "Soft tan leather ankle boot with a rounded toe and a flat, comfortable base."),
            Make(boots, "Teal Heeled Boot", "Boot", "Women", 5499, 20, "Images/bata_b_w_2.jpg", 4.2m, 96, 12, "Statement lace-up boot in washed teal with a stacked block heel and side zip."),
            Make(boots, "Shearling Winter Boot", "Boot", "Men", 6999, 35, "Images/campus_b_m_1.jpg", 4.6m, 322, 20, "Warm, fleece-lined winter boot with a sturdy lugged sole for cold-weather days."),
            Make(boots, "Cream Block-Heel Boot", "Boot", "Women", 4599, 15, "Images/campus_b_w_1.jpg", 4.1m, 74, 10, "Soft cream lace-up boot with a low block heel. Pairs well with denim and dresses."),
            Make(boots, "Rugged Trek Boot", "Boot", "Men", 8499, 40, "Images/woodland_b_m_1.jpeg", 4.7m, 540, 30, "Water-resistant trekking boot with a protective toe and deep-tread outsole."),
            Make(boots, "Buckle Ankle Boot", "Boot", "Women", 3999, 25, "Images/woodland_b_m_2.jpg", 4.3m, 131, 16, "Cognac leather ankle boot with a buckle strap and an easy pull-on fit."),
            Make(boots, "Fleece-Lined Ankle Boot", "Boot", "Women", 3499, 10, "Images/woodland_b_w_1.jpg", 4.0m, 58, 0, "Cosy suede-look ankle boot with a soft fleece collar."),

            // Loafers & Casual
            Make(casual, "Classic Penny Loafer", "Loafer", "Men", 3499, 20, "Images/bata_c_m_1.jpeg", 4.5m, 410, 40, "Timeless brown penny loafer in smooth leather with a flexible sole."),
            Make(casual, "Tassel Driving Loafer", "Loafer", "Men", 3999, 30, "Images/bata_c_m_2.jpeg", 4.3m, 187, 22, "Woven-leather loafer with tassel detail and a cushioned driving sole."),
            Make(casual, "Green Suede Moccasin", "Loafer", "Women", 2999, 15, "Images/bata_c_w_1.jpeg", 4.2m, 92, 14, "Light suede moccasin in soft green with a flexible, grippy sole."),
            Make(casual, "Blue Suede Boat Shoe", "Loafer", "Men", 3299, 25, "Images/campus_c_m_1.jpeg", 4.4m, 156, 19, "Slate-blue suede boat shoe with hand-stitched detailing."),
            Make(casual, "Ochre Tassel Loafer", "Loafer", "Women", 2799, 20, "Images/campus_c_w_2.jpeg", 4.3m, 143, 27, "Ochre leather loafer with a tassel accent. Smart enough for work."),
            Make(casual, "Coral Penny Loafer", "Loafer", "Women", 2599, 10, "Images/campus_c_w_3.jpeg", 4.1m, 66, 15, "Soft coral loafer with a padded insole for all-day comfort."),
            Make(casual, "Patent Fringe Loafer", "Loafer", "Women", 3199, 35, "Images/sparx_c_w_1.jpeg", 4.0m, 49, 11, "Glossy patent loafer with a fringe tongue and a low stacked heel."),
            Make(casual, "Slip-On Comfort Trainer", "Casual", "Men", 2499, 20, "Images/puma_c_m_1.jpg", 4.6m, 628, 60, "Lightweight knit slip-on with a cushioned sole. Ideal for travel days."),

            // Sneakers
            Make(sneakers, "Retro High-Top", "Sneaker", "Men", 8999, 20, "Images/campus_l_m_2.jpg", 4.5m, 276, 13, "Bold retro high-top with layered colour blocking and a chunky sole."),
            Make(sneakers, "Rose Runner", "Sneaker", "Women", 5999, 30, "Images/campus_l_w_1.jpg", 4.4m, 205, 24, "Breathable mesh runner in dusty rose with a supportive, bouncy midsole."),
            Make(sneakers, "Gold High-Top", "Sneaker", "Men", 9499, 25, "Images/nike_l_m_1.jpg", 4.7m, 489, 9, "Premium leather high-top in gold, black and white for a sharp street look."),
            Make(sneakers, "Court Low Black", "Sneaker", "Men", 5499, 15, "Images/nike_l_m_2.jpg", 4.3m, 132, 21, "Low-cut skate-style sneaker in black and white with a padded collar."),
            Make(sneakers, "Air Breeze Sneaker", "Sneaker", "Men", 6999, 40, "Images/nike_l_m_3.jpg", 4.2m, 88, 17, "Light white sneaker with a coral accent and a cushioned air sole."),
            Make(sneakers, "Aurora Air Runner", "Sneaker", "Women", 7499, 30, "Images/nike_l_w_1.jpg", 4.6m, 351, 28, "Everyday runner with a visible air unit and a soft, sock-like upper."),
            Make(sneakers, "Green Retro High", "Sneaker", "Women", 8499, 20, "Images/nike_l_w_2.jpg", 4.5m, 164, 8, "Classic high-top in forest green and black with a durable rubber sole."),
            Make(sneakers, "Court White Sneaker", "Sneaker", "Women", 4299, 10, "Images/puma_l_w_1.jpg", 4.4m, 237, 33, "Clean white court sneaker with a soft leather upper. Goes with everything."),

            // Football
            Make(football, "Tiger Stripe Studs", "Football", "Men", 6499, 20, "Images/adidas_soc_m_1.jpeg", 4.3m, 118, 15, "Firm-ground studs with a patterned knit upper for close ball control."),
            Make(football, "Red Strike Boot", "Football", "Women", 5999, 25, "Images/adidas_soc_w_1.jpeg", 4.4m, 97, 18, "Lightweight sock-fit boot in red and black, built for quick acceleration."),
            Make(football, "Pink Speed Boot", "Football", "Women", 4999, 30, "Images/adidas_soc_w_2.jpeg", 4.1m, 61, 12, "Bright pink and white boot with a stud pattern for sharp turns."),
            Make(football, "Volt Turf Shoe", "Football", "Men", 4499, 15, "Images/nike_soc_m_1.jpeg", 4.2m, 83, 20, "Turf trainer in electric green with a textured strike zone."),
            Make(football, "Frost Elite Boot", "Football", "Women", 8499, 35, "Images/nike_soc_w_1.jpeg", 4.6m, 142, 10, "Premium white and blue boot with a snug fit and a stable stud plate."),
            Make(football, "Midnight Control Boot", "Football", "Men", 5299, 20, "Images/puma_soc_m_1.jpeg", 4.3m, 105, 14, "All-black boot with a soft touch upper and a dependable stud pattern."),
            Make(football, "Grey Flame Boot", "Football", "Men", 5799, 25, "Images/puma_soc_m_2.png", 4.2m, 77, 9, "Grey and orange boot with a lightweight build and firm-ground traction."),
            Make(football, "Neon Pitch Boot", "Football", "Women", 4799, 40, "Images/reebook_soc_w1.jpeg", 4.0m, 54, 0, "Eye-catching pink and neon boot designed for fast play on firm pitches.")
        );

        await db.SaveChangesAsync();
    }
}
