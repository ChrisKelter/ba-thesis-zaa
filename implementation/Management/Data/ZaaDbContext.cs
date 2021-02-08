using System;
using System.Collections.Generic;
using System.Linq;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Management.Data
{
    public class ZaaDbContext : IdentityDbContext<User, UserRole, string>
    {
        public ZaaDbContext(DbContextOptions<ZaaDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().Property(p => p.RedirectUris)
                .HasConversion(
                    uris => string.Join(' ', uris.Select(u => u.ToString())),
                    uris => uris.Split(new[] {' '}).Select(u => new Uri(u, UriKind.Absolute)).ToList()
                ).Metadata.SetValueComparer(new ValueComparer<List<Uri>>(false));
            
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

        public DbSet<Product> Products => Set<Product>();
        public DbSet<PkceChallenge> Challenges => Set<PkceChallenge>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    }
}