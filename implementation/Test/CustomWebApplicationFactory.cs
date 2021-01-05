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

                services.AddDbContext<ZaaDbContext>(options =>
                {
                    options.UseSqlServer(
                        "Server=(localdb)\\mssqllocaldb;Database=ZAA-Test;Trusted_Connection=True;MultipleActiveResultSets=true");
                    // options.UseSqlite(CreateInMemoryDatabase());
                    // options.UseInMemoryDatabase("ZaaTestDB");
                    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                });

                // INSERT TEST DATA
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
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
                }
            });
            base.ConfigureWebHost(builder);
        }
        
        private static DbConnection CreateInMemoryDatabase()
        {
            //var connection = new SqliteConnection("DataSource=file::memory:?cache=shared");
            var connection = new SqliteConnection("Server=(localdb)\\mssqllocaldb;Database=ZAA-Test;Trusted_Connection=True;MultipleActiveResultSets=true");
            connection.Open();
            return connection;
        }
    }
}