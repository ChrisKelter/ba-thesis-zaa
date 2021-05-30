using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using Auth;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Management
{
    public static class SwaggerConfig
    {
        public static Action<SwaggerGenOptions> SwaggerGenOptions(IConfiguration configuration) => c =>
        {
            try
            {
                var appInfo = configuration.GetSection(SwaggerAppInfo.Key).Get<SwaggerAppInfo>();
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = appInfo.Version,
                    Title = appInfo.Title,
                    Description = appInfo.Description,
                    Contact = new OpenApiContact
                    {
                        Name = appInfo.Authors,
                        Email = appInfo.Email,
                        Url = appInfo.Url
                    }
                });
                
                // Include API documentation from code
                var filePath = Path.Combine(System.AppContext.BaseDirectory, "Management.xml");
                c.IncludeXmlComments(filePath);
                
                var authOptions = configuration.GetSection(AuthOptions.Key).Get<AuthOptions>();
                
                // swagger ui can retrieve the openid configuration automatically 
                const string swaggerAuthName = "swaggerAuth";
                var discoveryUrl = new Uri(authOptions.Authority + ".well-known/openid-configuration");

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
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine("could not configure swagger");
            }
        };
        
        public static void SwaggerUiConfig(IApplicationBuilder app, IConfiguration configuration)
        {
            var appInfo = configuration.GetSection(SwaggerAppInfo.Key).Get<SwaggerAppInfo>();
            var authOptions = configuration.GetSection(AuthOptions.Key).Get<AuthOptions>();
            
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json",appInfo.Title);
                c.OAuthScopes(Scopes.OpenId, CustomScopes.WindowsAuth); //  preselected scopes
                c.OAuthUsePkce();
                c.OAuthClientId(authOptions.ClientId);
                c.OAuthClientSecret("");
            });
        }
    }
}