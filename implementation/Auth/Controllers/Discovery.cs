using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Auth.Controllers
{
    public class Discovery : Controller
    {
        private readonly DiscoveryDocument _discoveryDocument;
        private readonly JWKSDocument _jwksDocument;

        public Discovery(IConfiguration configuration)
        {
            string host = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Scheme}";
            _discoveryDocument = new DiscoveryDocument(host, configuration);
            _jwksDocument = new JWKSDocument();
        }

        [HttpGet("/.well-known/openid-configuration")]
        public ActionResult<DiscoveryDocument> OpenidConfiguration() => _discoveryDocument;

        [HttpGet("/.well-known/jwks.json")]
        public ActionResult<JWKSDocument> JWKS() => _jwksDocument;
    }

    public record JWKSDocument
    {
        public JWKSDocument()
        {
            // TODO fill me
            keys = Array.Empty<JWK>();
        }

        public JWK[] keys { get; }

        public record JWK
        {
            // TODO define me
        }
    }


    public record DiscoveryDocument
    {
        public DiscoveryDocument(string host, IConfiguration configuration)
        {
            issuer = host;
            authorization_endpoint = $"{host}/auth/authorize";
            token_endpoint = $"{host}/auth/token";
            jwks_uri = $"{host}/jwks";
        }

        public string issuer { get; }
        public string authorization_endpoint { get; }
        public string token_endpoint { get; }
        public string jwks_uri { get; }
        public string[] id_token_signing_alg_values_supported = {"RS256"};
        public string[] subject_types_supported = Array.Empty<string>();
        public string[] response_types_supported = {"code"};
        public string[] code_challenge_methods_supported = {"S256"};
        public string[] grant_types_supported = {"authorization_code", "refresh_token"};
    }
}