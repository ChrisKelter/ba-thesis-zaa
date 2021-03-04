using System;
using System.Threading.Tasks;
using Management.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Auth
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            InitializeDatabase(host).Wait();
            host.Run();
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); });

        private static async Task InitializeDatabase(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<ZaaDbContext>();
            await context.Database.EnsureCreatedAsync();

            IOpenIddictApplicationManager applicationManager =
                services.GetRequiredService<IOpenIddictApplicationManager>();
            if (await applicationManager.FindByClientIdAsync("example") is null)
            {
                await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = "example",
                    ConsentType = ConsentTypes.Implicit,
                    DisplayName = "Example Client",
                    RedirectUris = {new("https://oidcdebugger.com/debug")},
                    // Requirements = {Requirements.Features.ProofKeyForCodeExchange},
                    Permissions =
                    {
                        Permissions.Endpoints.Authorization,
                        Permissions.Endpoints.Token,

                        GrantTypes.AuthorizationCode,
                        GrantTypes.RefreshToken,

                        ResponseTypes.Code,
                    },
                });
            }


            if (await applicationManager.FindByClientIdAsync("postman") is null)
            {
                await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = "postman",
                    ClientSecret = "postman-secret",
                    DisplayName = "Postman",
                    RedirectUris = {new Uri("https://oauth.pstmn.io/v1/callback")},
                    Permissions =
                    {
                        OpenIddictConstants.Permissions.Endpoints.Authorization,
                        OpenIddictConstants.Permissions.Endpoints.Token,

                        OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                        OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                        OpenIddictConstants.Permissions.GrantTypes.RefreshToken,

                        OpenIddictConstants.Permissions.Prefixes.Scope + "api",
                        OpenIddictConstants.Permissions.ResponseTypes.Code
                    }
                });
            }
        }
    }
}   