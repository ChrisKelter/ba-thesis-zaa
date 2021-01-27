using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using Management.Data;
using Management.Data.Manager;
using Management.Data.Model;
using Management.Data.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;

namespace Management
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json",
                    optional: true, reloadOnChange: false)
                .AddEnvironmentVariables();

            Configuration = builder.Build();

            //Configuration = configuration;
        }

        private IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // database context
            services.AddDbContext<ZaaDbContext>(
                options => { options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")); }
            );

            // provides helpful error information in the development environment
            services.AddDatabaseDeveloperPageExceptionFilter();

            services.AddSwaggerGen(c =>
            {
                try
                {
                    
                    c.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Version = Configuration["ProjectDetails:Version"],
                        Title = Configuration["ProjectDetails:Title"],
                        Description = Configuration["ProjectDetails:Description"],
                        Contact = new OpenApiContact
                        {
                            Name = Configuration["ProjectDetails:Authors"],
                            Email = string.Empty,
                            Url = new Uri(Configuration["ProjectDetails:Url"])
                        }
                    });
                    
                    const string swaggerAuthName = "swaggerAuth";
                    var discoveryUrl = new Uri(Configuration["Auth:Authority"] + "/.well-known/openid-configuration", UriKind.Absolute);
                    /*
                    c.AddSecurityDefinition(swaggerAuthName, new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.OpenIdConnect,
                        OpenIdConnectUrl = discoveryUrl,
                    });
                    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = swaggerAuthName,
                                    Type = ReferenceType.SecurityScheme
                                }
                            },
                            new List<string>()
                        }
                    });
                    */
                    
                
                    // discovery works only with swagger ui >= 3.38.0 but swashbuckle 5.6 only includes swagger ui 3.32.5
                    // this means we have to manually load auth config
                    using var httpClient = new HttpClient();
                    var responseMessage = httpClient.GetAsync(discoveryUrl).Result;
                    var config = new OpenIdConnectConfiguration(responseMessage.Content.ReadAsStringAsync().Result);
                    var authUrl = config.AuthorizationEndpoint ?? throw new Exception("Could not retrieve authorization endpoint");
                    var tokenUrl = config.TokenEndpoint ?? throw new Exception("Could not retrieve token endpoint");;
                
                    c.AddSecurityDefinition(swaggerAuthName, new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.OAuth2,
                        Flows = new OpenApiOAuthFlows
                        {
                            AuthorizationCode = new OpenApiOAuthFlow
                            {
                                AuthorizationUrl = new Uri(authUrl),
                                TokenUrl = new Uri(tokenUrl),
                                RefreshUrl = new Uri(tokenUrl) 
                            }
                        }
                    });
                    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = swaggerAuthName,
                                    Type = ReferenceType.SecurityScheme
                                }
                            },
                            new List<string>()
                        }
                    });
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    Console.WriteLine("could not configure swagger");
                }
            });

            services.AddIdentity<User, UserRole>()
                .AddEntityFrameworkStores<ZaaDbContext>()
                .AddUserManager<UserManager>()
                .AddDefaultTokenProviders();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.IncludeErrorDetails = true; // TODO: remove me (just for debugging)
                options.Authority = Configuration["Auth:Authority"];
                options.Audience = Configuration["Auth:Audience"];
                options.AutomaticRefreshInterval = TimeSpan.FromHours(Configuration.GetValue<double>("Auth:RefreshIntervalHours"));
            });


            // DI
            // services.AddScoped<IService, Service>();
            services.AddScoped<ProductRepository>();
            services.AddScoped<IProductManager, ProductManager>();

            services.AddControllers().AddNewtonsoftJson(x =>
                x.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

            // new config to ignore loop references 
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                Formatting = Newtonsoft.Json.Formatting.None,
                ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            };

            // In production, the Angular files will be served from this directory
            services.AddSpaStaticFiles(configuration => { configuration.RootPath = "ClientApp/dist"; });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                // Enable middleware to serve generated Swagger as a JSON endpoint.
                app.UseSwagger();

                // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
                // specifying the Swagger JSON endpoint.
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json",
                        Configuration.GetSection("ProjectDetails").GetValue<string>("Title"));
                    // sets swagger to root path: 
                    // c.RoutePrefix = string.Empty;
                    c.OAuthUsePkce();
                    c.OAuthClientId("management");
                    c.OAuthClientSecret("");
                });
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            if (!env.IsDevelopment())
            {
                app.UseSpaStaticFiles();
            }

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });


            app.UseSpa(spa =>
            {
                // To learn more about options for serving an Angular SPA from ASP.NET Core,
                // see https://go.microsoft.com/fwlink/?linkid=864501

                spa.Options.SourcePath = "ClientApp";
                if (env.IsDevelopment())
                {
                    spa.UseProxyToSpaDevelopmentServer("http://localhost:4200");
                    // spa.UseAngularCliServer(npmScript: "start");    
                }
            });
        }
    }
}