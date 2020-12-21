using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Data
{
    public class ZaaDbContext : IdentityDbContext<User, UserRole, string>
    {
        public ZaaDbContext(DbContextOptions<ZaaDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products => Set<Product>();
    }
}