using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PO.DAL;

public class POContextFactory : IDesignTimeDbContextFactory<POContext>
{
    public POContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<POContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost\\SQLEXPRESS;Database=PO_A_DB;Trusted_Connection=True;TrustServerCertificate=True;");

        return new POContext(optionsBuilder.Options);
    }
}