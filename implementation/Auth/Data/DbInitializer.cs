using System;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Management.Data;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Auth.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeDatabase(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<ZaaDbContext>();

            if (!await context.Database.GetService<IRelationalDatabaseCreator>().ExistsAsync())
            {
                Console.Out.WriteLine("The Database must be first created by the Management Server");
                Environment.Exit(1);
            }

            ProductManager productManager = services.GetRequiredService<ProductManager>();
            UserManager userManager = services.GetRequiredService<UserManager>();

            var admin = await userManager.Load("admin") ?? throw new Exception("no admin user is present");


            if (await productManager.FindByClientIdAsync("native") is null)
            {
                await productManager.Save(new Product
                {
                    ClientId = "native",
                    DisplayName = "Example Native Client",
                    RedirectUriStrings = ImmutableList.Create("native.app://login"),
                    Users = {admin},
                });
            }

            if (await productManager.FindByClientIdAsync("postman") is null)
            {
                await productManager.Save(new Product
                {
                    ClientId = "postman",
                    DisplayName = "Postman",
                    RedirectUriStrings = ImmutableList.Create("https://oauth.pstmn.io/v1/callback"),
                    Users = {admin},
                });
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
        }
    }
}