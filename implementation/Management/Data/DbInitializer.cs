using System;
using System.Collections.Generic;
using System.Linq;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;

namespace Management.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ZaaDbContext context)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Users.Any())
            {
                Console.WriteLine("Database already initialized");
                return; // DB has been seeded
            }

            Console.WriteLine("Initializing database");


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
                WindowsIdentity =
                    $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}",
                PasswordHash = passwordHash
            }).Entity;
            var adminRole = context.Roles.Add(new UserRole
                {Name = UserRole.Admin, NormalizedName = UserRole.Admin.ToUpper()}).Entity;

            context.UserRoles.Add(new IdentityUserRole<string>
            {
                RoleId = adminRole.Id,
                UserId = adminUser.Id
            });

            var managementProduct = new Product
            {
                Name = "User and Product Management",
                ID = "management",
                RedirectUris = new List<Uri>
                {
                    new("https://localhost:44346/login"),
                    new("https://localhost:44346/swagger/oauth2-redirect.html")
                },
                Users = new HashSet<User> {adminUser}
            };
            context.Products.Add(managementProduct);

            for (var i = 1; i < 5; i++)
            {
                context.Products.Add(new Product
                {
                    Name = $"The example product #{i}",
                    ID = $"example{i}",
                    RedirectUris = new List<Uri> {new($"https://{i}.example.com/redirect")},
                    Users = new HashSet<User> {adminUser}
                });
            }

            context.SaveChanges();
        }
    }
}