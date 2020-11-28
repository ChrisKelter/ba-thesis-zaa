using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SpaServices.AngularCli;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using authentication_service.Data;
using Microsoft.EntityFrameworkCore;
using authentication_service.Data.Service;
using authentication_service.Data.Service.Implementation;
using System;
using Microsoft.OpenApi.Models;
using System.Collections.Generic;

namespace authentication_service
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // database context
            services.AddDbContext<AuthenticationServiceContext>(options =>
                    {
                        options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
                    },
                    ServiceLifetime.Singleton
                );

            // provides helpful error information in the development environment
            services.AddDatabaseDeveloperPageExceptionFilter();

            // Register the Swagger generator, defining 1 or more Swagger documents
            /*services.AddSwaggerGen(c =>
            {
                IConfigurationSection projectDetails = Configuration.GetSection("PojektDetails");
                c.SwaggerDoc(projectDetails.GetValue<string>("Version"), new OpenApiInfo
                {
                    Version = projectDetails.GetValue<string>("Version"),
                    Title = projectDetails.GetValue<string>("Title"),
                    Description = projectDetails.GetValue<string>("Description"),
                    Contact = new OpenApiContact
                    {
                        Name = "Oskar Neuhber & Christopher Kelter",
                        Email = string.Empty,
                        Url = new Uri("https://twitter.com/spboyer")

                    },
                    License = new OpenApiLicense
                    {
                        Name = "Use under LICX",
                        Url = new Uri("https://example.com/license"),
                    }

                }); 

              
            });*/
            services.AddSwaggerGen(c =>
            {
                IConfigurationSection projectDetails = Configuration.GetSection("PojektDetails");
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = projectDetails.GetValue<string>("Version"),
                    Title = projectDetails.GetValue<string>("Title"),
                    Description = projectDetails.GetValue<string>("Description"),
                    Contact = new OpenApiContact
                    {
                        Name = projectDetails.GetValue<string>("Authors"),
                        Email = string.Empty,
                        Url = new Uri("http://ifi-smb.uibk.ac.at")
                    }
                });
            });

            // DI
            services.AddSingleton<IUserService, UserService>();

            services.AddControllersWithViews();
            // In production, the Angular files will be served from this directory
            services.AddSpaStaticFiles(configuration =>
            {
                configuration.RootPath = "ClientApp/dist";
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            /* change to this, if we want to allow beward compatility because std JSON verison = 3.0
             * app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });*/

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", Configuration.GetSection("PojektDetails").GetValue<String>("Title"));
                // sets swagger to root path: 
                // c.RoutePrefix = string.Empty;
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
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

            app.UseEndpoints(endpoints =>
            {
                /*endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller}/{action=Index}/{id?}");
                */
                endpoints.MapControllers();

            });

            

            app.UseSpa(spa =>
            {
                // To learn more about options for serving an Angular SPA from ASP.NET Core,
                // see https://go.microsoft.com/fwlink/?linkid=864501

                spa.Options.SourcePath = "ClientApp";
                if (env.IsDevelopment())
                {
                    spa.UseAngularCliServer(npmScript: "start");
                }
            });
        }
    }
}
