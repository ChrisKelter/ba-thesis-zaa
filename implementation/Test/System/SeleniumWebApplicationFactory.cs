using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Management;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

namespace Test.System
{
    /// <summary>
    /// Creates instance of the server given in <typeparamref name="TStartup"/> startup file.
    /// With this instance Selenium can interact with.
    /// </summary>
    /// <typeparam name="TStartup">Type of the Startup.cs of which the TestServer should be created.</typeparam>
    public class SeleniumWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        public string? RootUri { get; set; } //Save this use by tests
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

        /// <summary>
        /// Creates the TestServer Selenium can interact with
        /// </summary>
        /// <param name="builder">WebHostBuilder to create and set properties/services of the TestServer</param>
        /// <returns></returns>
        protected override TestServer CreateServer(IWebHostBuilder builder)
        {
            if (typeof(TStartup) == typeof(Startup))
            {
                builder.UseUrls("https://localhost:44346");
            }

            else
            {
                builder.UseUrls("https://localhost:44320");
            }

            _host = builder.Build();
            _host.Start();
            RootUri = _host.ServerFeatures.Get<IServerAddressesFeature>().Addresses.LastOrDefault();
            // not used but needed in the CreateServer method logic
            return new TestServer(new WebHostBuilder().UseStartup<TStartup>());
        }


        /// <summary>
        /// Creates the WebHostBuilder to create the TestServer
        /// </summary>
        /// <returns>WebHostBuilder</returns>
        protected override IWebHostBuilder CreateWebHostBuilder()
        {
            var builder = WebHost.CreateDefaultBuilder(Array.Empty<string>());
            builder.UseEnvironment("Selenium");
            builder.UseStartup<TStartup>();
            return builder;
        }

        
        /// <summary>
        /// Method to add or remove properties of the TestServer.
        /// </summary>
        /// <param name="builder">WebHostBuilder to set or remove properties/services of the TestServer</param>
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Selenium");
            builder.ConfigureTestServices(services =>
            {
                // fixed quarz loggin error
                var quarz = services.SingleOrDefault(d =>
                    d.ServiceType.Namespace != null && d.ServiceType.Namespace.Contains("Quartz.Simpl"));
                if (quarz is not null)
                {
                    services.Remove(quarz);
                }
            });
            base.ConfigureWebHost(builder);
        }
        
        [ExcludeFromCodeCoverage]
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                _host?.Dispose();
            }
        }

    }
}