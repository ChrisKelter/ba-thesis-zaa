using System;
using System.Data.Common;
using System.Linq;
using Management.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Test
{
    public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                // remove the existing context configuration
                var descriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<ZaaDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                // database context
                services.AddDbContext<ZaaDbContext>(
                    options =>
                    {
                        // const string connectionString = "Server=(localdb)\\mssqllocaldb;Database=ZAA-Test;Trusted_Connection=True;MultipleActiveResultSets=true";
                        // options.UseSqlServer(connectionString);
                        options.UseInMemoryDatabase("ZaaTestDB");
                        // options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTrackingWithIdentityResolution);
                    });

                // INSERT TEST DATA
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<ZaaDbContext>();
                var logger = scopedServices
                    .GetRequiredService<ILogger<CustomWebApplicationFactory<TStartup>>>();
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
    }
}