
using Microsoft.EntityFrameworkCore;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Dal
{
    public class BajajEventsDbContext : DbContext
    {
        public BajajEventsDbContext()
        {
        }

        public BajajEventsDbContext(
            DbContextOptions<BajajEventsDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<EventCategory> EventCategories { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventSession> EventSessions { get; set; }

        public DbSet<EventRegistration> EventRegistrations { get; set; }
        public DbSet<EventFeedback> EventFeedbacks { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString =
                "Server=localhost\\SQLEXPRESS;Database=BajajEventdb;Integrated Security=True;" +
                "Encrypt=True;TrustServerCertificate=True;";

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(connectionString);
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Organization - Department (One-to-Many)
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Organization)
                .WithMany(o => o.Departments)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Organization - Employee (One-to-Many)
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Organization)
                .WithMany(o => o.Employees)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Organization - EventCategory (One-to-Many)
            modelBuilder.Entity<EventCategory>()
                .HasOne(c => c.Organization)
                .WithMany(o => o.EventCategories)
                .HasForeignKey(c => c.OrganizationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Organization - Venue (One-to-Many)
            modelBuilder.Entity<Venue>()
                .HasOne(v => v.Organization)
                .WithMany(o => o.Venues)
                .HasForeignKey(v => v.OrganizationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Organization - Event (One-to-Many)
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Organization)
                .WithMany(o => o.Events)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Department - Employee (One-to-Many)
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // Employee - User (One-to-One)
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.User)
                .WithOne(u => u.Employee)
                .HasForeignKey<User>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Role - User (One-to-Many)
            modelBuilder.Entity<Role>()
                .HasMany(r => r.Users)
                .WithOne(u => u.role)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.NoAction);

            // Employee - Event (Organizer) (One-to-Many)
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Organizer)
                .WithMany(e => e.OrganizedEvents)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.NoAction);

            // EventCategory - Event (One-to-Many)
            modelBuilder.Entity<Event>()
                .HasOne(e => e.EventCategory)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            // Venue - Event (One-to-Many)
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Venue)
                .WithMany(v => v.Events)
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.NoAction);

            // Event - EventSession (One-to-Many)
            modelBuilder.Entity<EventSession>()
                .HasOne(s => s.Event)
                .WithMany(e => e.EventSessions)
                .HasForeignKey(s => s.EventId)
                .OnDelete(DeleteBehavior.NoAction);


            // Event - EventRegistration (One-to-Many)
            modelBuilder.Entity<EventRegistration>()
                .HasOne(r => r.Event)
                .WithMany(e => e.EventRegistrations)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.NoAction);

            // Employee - EventRegistration (One-to-Many)
            modelBuilder.Entity<EventRegistration>()
                .HasOne(r => r.Employee)
                .WithMany(e => e.EventRegistrations)
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            // Event - EventFeedback (One-to-Many)
            modelBuilder.Entity<EventFeedback>()
                .HasOne(f => f.Event)
                .WithMany(e => e.EventFeedbacks)
                .HasForeignKey(f => f.EventId)
                .OnDelete(DeleteBehavior.NoAction);

            // Employee - EventFeedback (One-to-Many)
            modelBuilder.Entity<EventFeedback>()
                .HasOne(f => f.Employee)
                .WithMany(e => e.EventFeedbacks)
                .HasForeignKey(f => f.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
