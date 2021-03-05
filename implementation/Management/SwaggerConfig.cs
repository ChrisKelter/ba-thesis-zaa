using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Management
{
    public static class SwaggerConfig
    {
        public static Action<SwaggerGenOptions> SwaggerGenOptions(IConfiguration configuration) => c =>
        {
            try
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = configuration["ProjectDetails:Version"],
                    Title = configuration["ProjectDetails:Title"],
                    Description = configuration["ProjectDetails:Description"],
                    Contact = new OpenApiContact
                    {
                        Name = configuration["ProjectDetails:Authors"],
                        Email = string.Empty,
                        Url = new Uri(configuration["ProjectDetails:Url"])
                    }
                });

                const string swaggerAuthName = "swaggerAuth";
                var discoveryUrl = new Uri(configuration["Auth:Authority"] + ".well-known/openid-configuration",
                    UriKind.Absolute);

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
                var authUrl = config.AuthorizationEndpoint ??
                              throw new Exception("Could not retrieve authorization endpoint");
                var tokenUrl = config.TokenEndpoint ?? throw new Exception("Could not retrieve token endpoint");
                

                c.AddSecurityDefinition(swaggerAuthName, new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        AuthorizationCode = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri(authUrl),
                            TokenUrl = new Uri(tokenUrl),
                            RefreshUrl = new Uri(tokenUrl),
                            Scopes = new Dictionary<string, string>{{"openid", "required for user data"}, {"windows-auth", "tries to authorize with windows credentials if present"}}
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
        };
        
        public static void SwaggerUiConfig(IApplicationBuilder app, IConfiguration configuration)
        {
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json",
                    configuration.GetSection("ProjectDetails").GetValue<string>("Title"));
                // sets swagger to root path: 
                // c.RoutePrefix = string.Empty;
                c.OAuthScopes("openid");
                c.OAuthUsePkce();
                c.OAuthClientId("management");
                c.OAuthClientSecret("");
            });
        }
    }
}