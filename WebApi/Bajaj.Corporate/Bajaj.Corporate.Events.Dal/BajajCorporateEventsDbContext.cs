using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Events.Domain;


namespace Bajaj.Corporate.Events.Dal;


public class BajajCorporateEventsDbContext : DbContext
{
    public BajajCorporateEventsDbContext()
    {

    }
    public BajajCorporateEventsDbContext(DbContextOptions<BajajCorporateEventsDbContext> options) : base(options)
    {

    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "Server=localhost\\SQLEXPRESS;Database=BajajEventdb;Integrated Security=True;" +
            "Encrypt=True;TrustServerCertificate=True;";

        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

}