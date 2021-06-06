using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http;
using IntelliTect.AspNetCore.TestHost.WindowsAuth;
using Management;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.Negotiate;

namespace Test.System
{
    public class SeleniumWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        public string? RootUri { get; set; } //Save this use by tests

        Process? _process;
        IWebHost? _host;

        public SeleniumWebApplicationFactory()
        {
            if (typeof(TStartup) == typeof(Startup))
            {
                ClientOptions.BaseAddress = new Uri("https://localhost:44346"); //will follow redirects by default
                CreateServer(CreateWebHostBuilder());
            }

            else
            {
                // Auth
                ClientOptions.BaseAddress = new Uri("https://localhost:44320"); //will follow redirects by default
                CreateServer(CreateWebHostBuilder());
            }
        }

        protected override TestServer CreateServer(IWebHostBuilder builder)
        {
            if (typeof(TStartup) == typeof(Startup))
            {
                builder.UseUrls("https://localhost:44346");
            }

            else
            {
                builder.UseUrls("https://localhost:44320");
                /*builder.ConfigureTestServices(services =>
                {
                    /*
                    services.AddWindowsAuthenticationForTesting();

                    // ONLY IF AuthenticationMiddleware (UseAuthentication) isn't normally part of your pipeline:
                    services.AddScoped<IStartupFilter, AddAuthenticationStartupFilter>();
                    */
                    /*services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
                        .AddNegotiate();
                    services.AddCors(o =>
                        o.AddPolicy("any", builder => { builder.AllowAnyOrigin().WithMethods(HttpMethod.Options.Method,HttpMethod.Get.Method).AllowAnyHeader(); }));
                });*/
            }

            _host = builder.Build();
            _host.Start();
            RootUri = _host.ServerFeatures.Get<IServerAddressesFeature>().Addresses.LastOrDefault();
            // not used but needed in the CreateServer method logic
            return new TestServer(new WebHostBuilder().UseStartup<TStartup>());
        }


        protected override IWebHostBuilder CreateWebHostBuilder()
        {
            var builder = WebHost.CreateDefaultBuilder(Array.Empty<string>());
            builder.UseEnvironment("Selenium");
            builder.UseIISIntegration();
            builder.UseStartup<TStartup>();
            return builder;
        }

        /*
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Selenium");
            /*builder.ConfigureTestServices(services =>
            {
                // fixed quarz loggin error
                var quarz = services.SingleOrDefault(d =>
                    d.ServiceType.Namespace != null && d.ServiceType.Namespace.Contains("Quartz.Simpl"));
                if (quarz is not null)
                {
                    services.Remove(quarz);
                }
                
                // remove the existing context configuration
                var descriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<ZaaDbContext>));
                if (descriptor is not null)
                    services.Remove(descriptor);

                // database context
                services.AddDbContext<ZaaDbContext>(
                    options =>
                    {
                        const string connectionString = "Server=(localdb)\\mssqllocaldb;Database=selenium;Trusted_Connection=True;MultipleActiveResultSets=true";
                        options.UseSqlServer(connectionString);
                        options.UseOpenIddict<Product, Authorization, Scope, Token, string>();
                    });

                // INSERT TEST DATA
                /*using var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                using var db = scopedServices.GetRequiredService<ZaaDbContext>();

                var logger = scopedServices.GetRequiredService<ILogger<CustomWebApplicationFactory<TStartup>>>();
                if (typeof(TStartup) == typeof(Management.Startup))
                {
                    //db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                    try
                    {
                        Utilities.InitializeDbForTests(db);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "An error occurred seeding the " +
                                            "database with test messages. Error: {Message}", ex.Message);
                    }
                }

                else
                {
                    logger.LogInformation("The Auth service is does not init the data");
                }
        });

            base.ConfigureWebHost(builder);
        }
*/
        [ExcludeFromCodeCoverage]
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                _host?.Dispose();
                _process?.CloseMainWindow(); //Be sure to stop Selenium Standalone
            }
        }
    }
}