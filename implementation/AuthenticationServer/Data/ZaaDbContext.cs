using AuthenticationService.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Data
{
    public class ZaaDbContext : DbContext
    {
        public ZaaDbContext(DbContextOptions<ZaaDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("User");
        }
    }
}
