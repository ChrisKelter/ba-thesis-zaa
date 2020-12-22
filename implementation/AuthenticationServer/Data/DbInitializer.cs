using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ZaaDbContext context)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Users.Any())
            {
                Console.WriteLine("EXISTS");
                return; // DB has been seeded
            }

            // Passwd1!
            const string passwordHash =
                "AQAAAAEAACcQAAAAEDNz3AvRCsDjgzrMoub805HoYicuNJM788Qdiv5u7FgdTiztfbyJTnc4LbeF6QLKLA==";

            var userNames = new[] {"max", "susi"};
            var users = userNames.Select(u => new User
            {
                UserName = u, NormalizedUserName = u.ToUpper(), Email = $"{u}@example.com", PasswordHash = passwordHash
            }).ToList();
            context.Users.AddRange(users);


            var adminUser = context.Users.Add(new User
            {
                UserName = "admin", NormalizedUserName = "admin".ToUpper(), Email = "admin@example.com",
                PasswordHash = passwordHash
            });
            var adminRole = context.Roles.Add(new UserRole {Name = UserRole.Admin});

            context.UserRoles.Add(new IdentityUserRole<string>
            {
                RoleId = adminRole.Entity.Id,
                UserId = adminUser.Entity.Id
            });

            var swaggerProduct = new Product
            {
                Name = "swagger",
                Id = "swagger",
                RedirectUris = new List<Uri> {new("https://localhost:5001/swagger/oauth2-redirect.html")},
                Users = new HashSet<User> {adminUser.Entity}
            };
            context.Products.Add(swaggerProduct);

            context.SaveChanges();
        }
    }
}