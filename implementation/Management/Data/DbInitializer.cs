using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Management.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider services)
        {
            var context = services.GetRequiredService<ZaaDbContext>();
            var logger = services.GetRequiredService<ILogger<Startup>>();
            UserManager userManager = services.GetRequiredService<UserManager>();
            ProductManager productManager = services.GetRequiredService<ProductManager>();

            await context.Database.EnsureCreatedAsync();

            // Look for any users.
            if (context.Users.Any())
            {
                logger.LogInformation("Database already initialized");
                return; // DB has been seeded
            }
            
            logger.LogInformation("Initializing database");

            var admin = await userManager.Load("admin") ?? await userManager.Save(new User
            {
                UserName = "admin",
                FirstName = "Admin",
                LastName = "Istrator",
                WindowsIdentity =
                    $"{Environment.GetEnvironmentVariable("UserDomain")}\\{Environment.GetEnvironmentVariable("UserName")}",
                Email = "admin@example.com",
            }, "Passwd1!") ?? throw new Exception("could not create admin");

            var max = await userManager.Load("max") ?? await userManager.Save(new User
            {
                UserName = "max",
                FirstName = "Max",
                LastName = "Mustermann",
                Email = "max@example.com",
            }, "Passwd1!") ?? throw new Exception("could not create max");

            var susi = await userManager.Load("susi") ?? await userManager.Save(new User
            {
                UserName = "susi",
                FirstName = "Susi",
                LastName = "Kaufgern",
                Email = "susi@example.com",
            }, "Passwd1!") ?? throw new Exception("could not create susi");


            if (await userManager.Count() < 5)
            {
                for (int i = 0; i < 300; i++)
                {
                    var name = Util.RandomString(8).ToLower();
                    await userManager.Save(new User
                    {
                        UserName = name,
                        FirstName = name,
                        LastName = name.ToUpper(),
                        Email = name + "@example.com"
                    }, name);
                }
            }
            
            
            if (await productManager.FindByClientIdAsync("management") is null)
            {
                const string managementUri = "https://localhost:44346";
                await productManager.Save(new Product
                {
                    ClientId = "management",
                    DisplayName = "User and Product Management",
                    RedirectUriStrings = ImmutableList.Create($"{managementUri}/swagger/oauth2-redirect.html",
                        $"{managementUri}/login"),
                    Users = {admin},
                });
            }

            if (await productManager.FindByClientIdAsync("native") is null)
            {
                await productManager.Save(new Product
                {
                    ClientId = "native",
                    DisplayName = "Example Native Client",
                    RedirectUriStrings = ImmutableList.Create("native.app://login"),
                    Users = {admin, max, susi},
                });
            }

            if (await productManager.FindByClientIdAsync("postman") is null)
            {
                await productManager.Save(new Product
                {
                    ClientId = "postman",
                    DisplayName = "Postman",
                    RedirectUriStrings = ImmutableList.Create("https://oauth.pstmn.io/v1/callback"),
                    Users = {admin, max},
                });
            }

            if (await productManager.Count() < 30)
            {
                for (var i = 1; i < 5; i++)
                {
                    await productManager.Save(new Product
                    {
                        ClientId = Util.RandomString(20),
                        DisplayName = $"The example product #{i}",
                        RedirectUriStrings = ImmutableList.Create($"https://{i}.example.com/redirect"),
                        Users = new HashSet<User> {admin, susi}
                    });
                }
            }
            
            logger.LogInformation("Database initialized");
        }
    }
}