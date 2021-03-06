using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;

namespace Management.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider services)
        {
            var context = services.GetRequiredService<ZaaDbContext>();
            var logger = services.GetRequiredService<ILogger<Startup>>();
            await context.Database.EnsureCreatedAsync();

            // Look for any users.
            if (context.Users.Any())
            {
                logger.LogInformation("Database already initialized");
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
                DisplayName = "User and Product Management",
                Id = "management",
                ClientId = "management",
                CreateObjectUser = adminUser,
                UpdateObjectUser = adminUser,
                RedirectUriStrings = ImmutableList.Create<string>(
                    "https://localhost:44346/login",
                    "https://localhost:44346/swagger/oauth2-redirect.html"),
                Users = new HashSet<User> {adminUser}
            };
            // context.Products.Add(managementProduct);
            //
            // for (var i = 1; i < 5; i++)
            // {
            //     context.Products.Add(new Product
            //     {
            //         DisplayName = $"The example product #{i}",
            //         Id = $"example{i}",
            //         ClientId = $"exampleID-{i}",
            //         CreateObjectUser = adminUser,
            //         UpdateObjectUser = adminUser,
            //         RedirectUriStrings = new List<string> {$"https://{i}.example.com/redirect"},
            //         Users = new HashSet<User> {adminUser}
            //     });
            // }

            context.SaveChanges();
        }
    }
}