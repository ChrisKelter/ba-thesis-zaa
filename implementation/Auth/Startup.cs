using System;
using System.IO;
using Management.Data;
using Management.Data.Manager;
using Management.Data.Model;
using Management.Data.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using OpenIddict.EntityFrameworkCore.Models;

namespace Auth
{
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json",
                    optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            _configuration = builder.Build();
            // _configuration = configuration;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // database context
            services.AddDbContext<ZaaDbContext>(options =>
                {
                    options.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
                    options.UseOpenIddict<Product, Authorization, Scope, Token, string>();
                }
            );

            services.AddControllersWithViews()
                .AddJsonOptions(opt => opt.JsonSerializerOptions.IgnoreNullValues = true);

            /*
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo {Title = "Auth", Version = "v1"});
                c.CustomSchemaIds(type => type.FullName);
                c.DocumentFilter<SwaggerControllerFilter>();
            });
            */

            services.AddIdentity<User, UserRole>()
                .AddEntityFrameworkStores<ZaaDbContext>()
                .AddUserManager<UserManager>();

            services.AddOpenIddict()
                .AddCore(options => options
                    .UseEntityFrameworkCore()
                    .UseDbContext<ZaaDbContext>()
                    .ReplaceDefaultEntities<Product, Authorization, Scope, Token, string>())
                .AddServer(options =>
                {
                    options
                        .AllowAuthorizationCodeFlow()
                        .AllowRefreshTokenFlow();

                    options.SetAuthorizationEndpointUris("/connect/authorize", "/connect/windows-authorize",
                        "/connect/form-authorize");
                    options.SetTokenEndpointUris("/connect/token");
                    options.SetUserinfoEndpointUris("/connect/userinfo");

                    options.RegisterScopes("no-windows","scope1");

                    options
                        .AddEphemeralEncryptionKey()
                        .AddEphemeralSigningKey();

                    options.UseAspNetCore()
                        .EnableAuthorizationEndpointPassthrough()
                        .EnableStatusCodePagesIntegration();
                });

            services.AddAuthentication(IISDefaults.AuthenticationScheme);

            services.AddCors(o =>
                o.AddPolicy("any", builder => { builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); }));

            // DI
            // services.AddScoped<IService, Service>();
            // services.AddScoped<IPkceChallengeRepository, PkceChallengeRepository>();
            // services.AddScoped<IRefreshRepository, RefreshRepository>();
            // services.AddScoped<ProductRepository>();
            services.AddScoped<UserRepository>();

            // services.AddScoped<IKeyManager, KeyManager>();
            // services.AddScoped<ITokenManager, TokenManager>();
            // services.AddScoped<IChallengeManager, ChallengeManager>();
            services.AddScoped<ProductManager>();

            // services that run in background 
            // services.AddHostedService<DatabaseCleanupService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                /*
                app.UseSwagger();
                app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth v1"); });
                */
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCors();

            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        }
    }
}