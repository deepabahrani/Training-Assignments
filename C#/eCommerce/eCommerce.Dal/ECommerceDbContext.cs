using Microsoft.EntityFrameworkCore;
namespace eCommerce.Dal
{
    public class eCommerceDbContext
    {
        public eCommerceDbContext()
        {
            
        }
        public eCommerceDbContext(DbContextOptions<eCommerceDbContext> options) : base(options)
        {
            
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=eCommerceDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

    }
}
