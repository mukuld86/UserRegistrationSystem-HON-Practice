using Microsoft.EntityFrameworkCore;
using UserRegistrationSystem.DataAccessLayer.Models;

namespace UserRegistrationSystem.DataAccessLayer
{
    public class UserDetailDbContext:DbContext
    {
        public DbSet<UserDetail> UserDetails { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=MUKUL-PC\\SQLEXPRESS;DATABASE=URS;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserDetail>()
                .Property(u => u.IsActive)
                .HasDefaultValue(true);
        }
    }
}
