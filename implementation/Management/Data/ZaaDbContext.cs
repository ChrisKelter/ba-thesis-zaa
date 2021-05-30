using Management.Data.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Management.Data
{
    /// <summary>
    /// The <c>ZaaDbContext</c> class
    /// Additional configuration of the Entity Framework Core Entities
    /// </summary>
    public class ZaaDbContext : IdentityDbContext<User, UserRole, string>
    {
        public ZaaDbContext(DbContextOptions<ZaaDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // build relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.CreateObjectUser)
                .WithMany()
                .HasForeignKey(p => p.CreateObjectUserForeignKey)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.UpdateObjectUser)
                .WithMany()
                .HasForeignKey(p => p.UpdateObjectUserForeignKey)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Users)
                .WithMany(u => u.Products);

            modelBuilder.Entity<User>()
                .HasOne(u => u.CreateObjectUser)
                .WithMany()
                .HasForeignKey(u => u.CreateObjectUserForeignKey)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasOne(u => u.UpdateObjectUser)
                .WithMany()
                .HasForeignKey(u => u.UpdateObjectUserForeignKey)
                .OnDelete(DeleteBehavior.NoAction);
        }

        /// <summary>
        /// Represents the Product Entities
        /// </summary>
        public DbSet<Product> Products => Set<Product>();
    }
}