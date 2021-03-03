/*using System.Collections.Generic;
using System.Threading.Tasks;
using Auth.Manager;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Controllers
{
    [EnableCors("any")]
    public class DiscoveryController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IKeyManager _keyManager;

        public DiscoveryController(IConfiguration configuration, IKeyManager keyManager)
        {
            _configuration = configuration;
            _keyManager = keyManager;
        }

        [HttpGet("/.well-known/jwks.json")]
        public async Task<ActionResult<JsonWebKeySet>> Jwks() => await _keyManager.Jwks();

        [HttpGet("/.well-known/openid-configuration")]
        public string OpenidConfiguration()
        {
            string host = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
            string issuer = _configuration["JWT:Issuer"];
            var openIdConnectConfiguration = new OpenIdConnectConfiguration
            {
                Issuer = issuer,
                AuthorizationEndpoint = $"{host}/auth/authorize",
                TokenEndpoint = $"{host}/auth/token",
                JwksUri = $"{host}/.well-known/jwks.json",
                IdTokenSigningAlgValuesSupported = {"RS256"},
                ResponseTypesSupported = {"code"},
                GrantTypesSupported = {"authorization_code", "refresh_token"},
                AdditionalData = {new("code_challenge_methods_supported", new List<string> {"S256"})},
            };
            return OpenIdConnectConfiguration.Write(openIdConnectConfiguration);
        }
    }
}*/