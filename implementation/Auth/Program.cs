using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Management.Data;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Auth
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            await InitializeDatabase(host);
            await host.RunAsync();
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); });

        private static async Task InitializeDatabase(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<ZaaDbContext>();

            if (!await context.Database.GetService<IRelationalDatabaseCreator>().ExistsAsync())
            {
                Console.Out.WriteLine("The Database must be first created by the Management Server");
                Environment.Exit(1);
            }

            ProductManager applicationManager = services.GetRequiredService<ProductManager>();
            UserManager userManager = services.GetRequiredService<UserManager>();

            var admin = await userManager.Load("admin")??throw new Exception("no admin user is present");
            
            
            var existing = await applicationManager.FindByClientIdAsync("native");
            if (existing is null)
            {
                await applicationManager.Save(new Product
                {
                    ClientId = "native",
                    ConsentType = ConsentTypes.Implicit,
                    DisplayName = "Example Native Client",
                    RedirectUriStrings = new List<string> {"native.app://login"},
                    Users = {admin},
                });
            }

            existing = await applicationManager.FindByClientIdAsync("postman");

            if (existing is null)
            {
                await applicationManager.Save(new Product
                {
                    ClientId = "postman",
                    ConsentType = ConsentTypes.Implicit,
                    DisplayName = "Postman",
                    RedirectUriStrings = new List<string> {"https://oauth.pstmn.io/v1/callback"},
                    Users = {admin},
                });
            }
        }
    }
}