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

namespace Auth
{
    public class Startup
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public Startup(IWebHostEnvironment env)
        {
            _env = env;
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json",
                    optional: true, reloadOnChange: false)
                .AddEnvironmentVariables();

            _config = builder.Build();
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // database context
            services.AddDbContext<ZaaDbContext>(options =>
                {
                    options.UseSqlServer(_config.GetConnectionString("DefaultConnection"));
                    options.UseOpenIddict<Product, Authorization, Scope, Token, string>();
                }
            );

            services.AddControllersWithViews()
                .AddJsonOptions(opt => opt.JsonSerializerOptions.IgnoreNullValues = true);

            if (_env.IsDevelopment())
            {
                services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo {Title = "Auth", Version = "v1"});
                    c.CustomSchemaIds(type => type.FullName);
                    c.DocumentFilter<SwaggerControllerFilter>();
                });
            }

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

                    options.RegisterScopes("windows-auth");


                    var settings = _config.GetSection(AuthOptions.Key).Get<AuthOptions>();

                    options.SetAccessTokenLifetime(settings.AccessTokenLifetime);
                    options.SetRefreshTokenLifetime(settings.RefreshTokenLifetime);


                    // TODO: enable by using an encryption key that is accessible by all products
                    options.DisableAccessTokenEncryption();

                    if (_env.IsDevelopment())
                    {
                        options.AddEphemeralSigningKey().AddEphemeralEncryptionKey();
                    }
                    else
                    {
                        // TODO: Use Keys from machine store
                        options.AddEphemeralSigningKey().AddEphemeralEncryptionKey();
                    }

                    options.UseAspNetCore()
                        .EnableAuthorizationEndpointPassthrough()
                        .EnableStatusCodePagesIntegration();
                });

            services.AddAuthentication(IISDefaults.AuthenticationScheme);

            services.AddCors(o =>
                o.AddPolicy("any", builder => { builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); }));

            // DI
            services.AddScoped<UserRepository>();
            services.AddScoped<ProductManager>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app)
        {
            if (_env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth v1"); });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // enable cross origin requests for all requests. cors is disabled for auth requests in AuthController
            app.UseCors(options => options
                .AllowAnyOrigin()
                .AllowAnyHeader());

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        }
    }
}