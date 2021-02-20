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

            // add admin user
            var adminUser = context.Users.Add(new User
            {
                UserName = "admin", 
                FirstName = "Admin",
                LastName = "Istrator",
                WindowsIdentity =
                    $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}",
                NormalizedUserName = "admin".ToUpper(), 
                Email = "admin@example.com",
                PasswordHash = passwordHash
            }).Entity;
            // add roles to roles
            var adminRole = context.Roles.Add(new UserRole
                {Name = UserRole.Admin, NormalizedName = UserRole.Admin.ToUpper()}).Entity;
            
            // add admin role to admin user
            context.UserRoles.Add(new IdentityUserRole<string>
            {
                RoleId = adminRole.Id,
                UserId = adminUser.Id
            });
            
            // add non admin users to db
            var userNames = new[] {"max", "susi"};
            var firstNames = new[] {"Max", "Susi"};
            var lastNames = new[] {"Mustermann", "Kaufgern"};
            var users = userNames.Select((u, i) => new User
            {
                UserName = u,
                FirstName = firstNames[i],
                LastName = lastNames[i],
                CreateObjectUser = adminUser,
                NormalizedUserName = u.ToUpper(), 
                Email = $"{u}@example.com", 
                PasswordHash = passwordHash
            }).ToList();
            context.Users.AddRange(users);

            var managementProduct = new Product
            {
                Name = "User and Product Management",
                ID = "management",
                ClientID = "management",
                CreateObjectUser = adminUser,
                UpdateObjectUser = adminUser,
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