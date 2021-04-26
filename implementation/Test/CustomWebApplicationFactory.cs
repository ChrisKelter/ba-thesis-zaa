using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using Management.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Test.Authentication;

namespace Test
{
    public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        private AuthType _authType = AuthType.NO_AUTH;

        public CustomWebApplicationFactory()
        {
        }

        private CustomWebApplicationFactory(AuthType authType)
        {
            _authType = authType;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                if (_authType != AuthType.NO_AUTH)
                {
                    switch (_authType)
                    {
                        case AuthType.USER_AUTH:
                            services.AddScoped<TestClaimsProvider>(_ => TestClaimsProvider.WithUserClaims());
                            break;
                        case AuthType.ADMIN_AUTH:
                            services.AddScoped<TestClaimsProvider>(_ => TestClaimsProvider.WithAdminClaims());
                            break;
                        case AuthType.WINDOWS_AUTH:
                            services.AddScoped<TestClaimsProvider>(_ => TestClaimsProvider.WithWindowsAuth());
                            break;
                    }

                    services.AddAuthentication(x =>
                    {
                        x.DefaultAuthenticateScheme = TestAuthHandler.DefaultScheme;
                        x.DefaultScheme = TestAuthHandler.DefaultScheme;
                    }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                        TestAuthHandler.DefaultScheme, options => { });
                    
                }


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
                        // const string connectionString = "Server=(localdb)\\mssqllocaldb;Database=ZAA-Test;Trusted_Connection=True;MultipleActiveResultSets=true";
                        // options.UseSqlServer(connectionString);
                        options.UseInMemoryDatabase("ZaaTestDB");
                    });

                // INSERT TEST DATA
                using var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                using var db = scopedServices.GetRequiredService<ZaaDbContext>();

                var logger = scopedServices.GetRequiredService<ILogger<CustomWebApplicationFactory<TStartup>>>();
                db.Database.EnsureDeleted();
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
            });
            base.ConfigureWebHost(builder);
        }

        public static CustomWebApplicationFactory<TStartup> CreateFactoryWithUser()
        {
            return new(AuthType.USER_AUTH);
        }

        public static CustomWebApplicationFactory<TStartup> CreateFactoryWithAdmin()
        {
            return new(AuthType.ADMIN_AUTH);
        }

        public static CustomWebApplicationFactory<TStartup> CreateFactoryWithWindowsAdmin() =>
            new(AuthType.WINDOWS_AUTH);

        public HttpClient CreateClientWithTestAuth()
        {
            var client = CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost")
            });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Test");
            return client;
        }

        public HttpClient CreateClientWithoutTestAuth()
        {
            return CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost")
            });
        }
    }

    enum AuthType
    {
        NO_AUTH,
        USER_AUTH,
        ADMIN_AUTH,
        WINDOWS_AUTH
    }
}