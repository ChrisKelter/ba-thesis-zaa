using System;
using System.Diagnostics;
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
            builder.UseStartup<TStartup>();
            return builder;
        }


        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                // fixed quarz logging error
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
                _process?.CloseMainWindow(); //Be sure to stop Selenium Standalone
            }
        }
    }
}