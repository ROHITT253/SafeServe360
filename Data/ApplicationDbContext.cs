using Microsoft.EntityFrameworkCore;
using SafeServe360.Models;

namespace SafeServe360.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Certification> Certifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = "ADMIN", RoleName = "Administrator" },
                new Role { RoleId = "QA", RoleName = "Quality Assurance Manager" },
                new Role { RoleId = "KITCH", RoleName = "Kitchen Staff" },
                new Role { RoleId = "SUP", RoleName = "Supplier" },
                new Role { RoleId = "AUD", RoleName = "Auditor" } 
            );
        }
    }

}
