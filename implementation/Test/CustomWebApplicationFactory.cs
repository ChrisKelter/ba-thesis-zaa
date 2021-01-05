using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using AuthenticationService.Data;
using AuthenticationService.Data.Manager;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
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
                    options.UseSqlite(CreateInMemoryDatabase());
                    //options.UseInMemoryDatabase("ZaaTestDB");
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
            var connection = new SqliteConnection("DataSource=file::memory:?cache=shared");
            //var connection = new SqliteConnection("DataSource=zaaDB.db");
            connection.Open();
            return connection;
        }
    }
}