using System;
using System.Collections.Generic;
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
                var authOptions = configuration.GetSection(AuthOptions.Key).Get<AuthOptions>();
                
                string swaggerAuthName = "swaggerAuth";
                var discoveryUrl = new Uri(authOptions.Authority + ".well-known/openid-configuration");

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
                
                swaggerAuthName = "manualSwaggerAuth";
                
                // pkce with oidc only works on  ui >= 3.43.0 but swashbuckle 6.1.0 only includes swagger ui 3.42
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
                            Scopes = new Dictionary<string, string>
                            {
                                {Scopes.OpenId, "required for identity token"},
                                {Scopes.OfflineAccess, "required for refresh token"},
                                {CustomScopes.WindowsAuth, "tries to authorize with windows credentials if present"},
                                {Scopes.Profile, "user profile information in id_token"},
                                {Scopes.Email, "user email in id_token"},
                            }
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