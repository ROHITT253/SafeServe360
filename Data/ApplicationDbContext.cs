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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = "Admin", RoleName = "Administrator" },
                new Role { RoleId = "QA Manager", RoleName = "Quality Assurance Manager" },
                new Role { RoleId = "Kitchen Staff", RoleName = "Kitchen Staff" },
                new Role { RoleId = "Supplier", RoleName = "Supplier" },
                new Role { RoleId = "Auditor", RoleName = "Auditor" } 
            );
        }
    }

}
