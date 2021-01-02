using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace AuthenticationService.Data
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
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<PkceChallenge> Challenges => Set<PkceChallenge>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    }
}