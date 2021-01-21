using System;
using System.Threading.Tasks;
using Auth.Manager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Controllers
{
    public class Discovery : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IKeyManager _keyManager;


        public Discovery(IConfiguration configuration, IKeyManager keyManager)
        {
            _configuration = configuration;
            _keyManager = keyManager;
        }

        private async Task<JsonWebKeySet> CreateJwks(IConfiguration configuration)
        {
            var jsonWebKeySet = new JsonWebKeySet();

            var publicKey = await _keyManager.PublicKey();
            var jsonWebKey = JsonWebKeyConverter.ConvertFromRSASecurityKey(publicKey);

            jsonWebKeySet.Keys.Add(jsonWebKey);
            return jsonWebKeySet;
        }

        [HttpGet("/.well-known/openid-configuration")]
        public ActionResult<DiscoveryDocument> OpenidConfiguration()
        {
            string host = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
            return new DiscoveryDocument(host, _configuration);
        }

        [HttpGet("/.well-known/jwks.json")]
        public async Task<ActionResult<JsonWebKeySet>> Jwks() => await CreateJwks(_configuration);
    }


    public record DiscoveryDocument
    {
        public DiscoveryDocument(string host, IConfiguration configuration)
        {
            issuer = configuration["JWT:Issuer"];
            authorization_endpoint = $"{host}/auth/authorize";
            token_endpoint = $"{host}/auth/token";
            jwks_uri = $"{host}/.well-known/jwks.json";
        }

        public string issuer { get; }
        public string authorization_endpoint { get; }
        public string token_endpoint { get; }
        public string jwks_uri { get; }
        public string[] id_token_signing_alg_values_supported { get; } = {"RS256"};
        public string[] subject_types_supported { get; } = Array.Empty<string>();
        public string[] response_types_supported { get; } = {"code"};
        public string[] code_challenge_methods_supported { get; } = {"S256"};
        public string[] grant_types_supported { get; } = {"authorization_code", "refresh_token"};
    }
}