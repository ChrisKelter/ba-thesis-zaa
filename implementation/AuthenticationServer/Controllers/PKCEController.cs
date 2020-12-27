using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace AuthenticationService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PkceController : Controller
    {
        private readonly IPkceChallengeRepository _challengeRepository;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<PkceController> _logger;
        private readonly IConfiguration _configuration;

        private readonly TimeSpan _pkceLifespan;
        private readonly TimeSpan _accessTokenLifespan;

        public PkceController(UserManager<User> userManager, IProductRepository productRepository,
            ILogger<PkceController> logger, IConfiguration configuration, IPkceChallengeRepository challengeRepository)
        {
            _userManager = userManager;
            _productRepository = productRepository;
            _logger = logger;
            _configuration = configuration;
            _challengeRepository = challengeRepository;
            _pkceLifespan = TimeSpan.FromMinutes(_configuration.GetSection("Oauth:PkceLifespanMinutes").Get<double>());
            _accessTokenLifespan = TimeSpan.FromMinutes(_configuration.GetSection("Oauth:AccessTokenLifespanMinutes").Get<double>());
        }

        [HttpGet("authorize")]
        public IActionResult Login([FromQuery] AuthorizationRequest request)
        {
            var product = _productRepository.Load(request.client_id);

            return View("login", new LoginViewModel
            {
                product = product?.Name,
                message = product == null ? "invalid client_id!" : null
            });
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> Login([FromForm] string user, [FromForm] string password,
            [FromQuery] AuthorizationRequest request)
        {
            string? error = null;
            if (request.response_type != "code")
                error = "invalid response_type";
            else if (request.code_challenge_method != "S256")
                error = "unsupported challenge method";
            else if (request.code_challenge.Length is < 43 or > 128)
                error = "unsupported challenge method";


            var product = _productRepository.Load(request.client_id);

            if (product == null)
            {
                error = "invalid client_id";
                _logger.LogError(error);
                return View("Login", new LoginViewModel {message = error});
            }

            if (request.redirect_uri == null || !product.RedirectUris.Contains(request.redirect_uri))
            {
                error = "invalid redirect_uri";
                _logger.LogError(error);
                return View("Login", new LoginViewModel {message = error});
            }


            //check if user exists and password matches

            var dbUser = await _userManager.FindByNameAsync(user);

            if (dbUser == null || !await _userManager.CheckPasswordAsync(dbUser, password))
            {
                _logger.LogWarning($"{user} tried to log in with invalid credentials");
                return View("Login", new LoginViewModel {product = product.Name, message = "invalid credentials"});
            }

            // when authenticated generate authorisation code
            var code = CreateAuthorisationCode();
            // save challenge and code to verify later on


            _challengeRepository.Save(new PkceChallenge
            {
                CodeChallenge = request.code_challenge,
                Code = code,
                User = dbUser,
                Product = product,
                Expiration = DateTime.Now.Add(_pkceLifespan)
            });

            // redirect to redirect uri with code and optional state as parameter
            string redirect = AppendArguments(request.redirect_uri.ToString(),
                new Dictionary<string, string?> {{"code", code}, {"state", request.state}});
            return Redirect(redirect);
        }

        [HttpPost("token")]
        public async Task<ActionResult> AuthorizationCodeExchange([FromForm] AccessTokenRequest request)
        {
            _logger.LogInformation(request.ToString());

            if (request.grant_type != "authorization_code")
            {
                const string error = "invalid_grant";
                _logger.LogError(error);
                return BadRequest(error);
            }

            var sha256 = SHA256.Create();
            var hashed = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.code_verifier));
            var challenge = Base64UrlEncoder.Encode(hashed);

            var pkceChallenge = _challengeRepository.Load(challenge);
            if (pkceChallenge == null)
            {
                const string error = "invalid_grant verifier";
                _logger.LogError(error);
                return BadRequest(error);
            }

            if (pkceChallenge.Expiration < DateTime.Now)
            {
                const string error = "invalid_grant verifier";
                _logger.LogError(error);
                return BadRequest(error);
            }
            
            if (pkceChallenge.Code != request.code)
            {
                const string error = "invalid_grant code";
                _logger.LogError(error);
                return BadRequest(error);
            }

            var product = pkceChallenge.Product;
            var accessToken = await GenerateAccessToken(pkceChallenge.User, product);

            _logger.LogInformation($"{pkceChallenge.User} exchanged token successfully");
            return Ok(new
            {
                access_token = new JwtSecurityTokenHandler().WriteToken(accessToken),
                expiration = accessToken.ValidTo
            });
        }

        private async Task<JwtSecurityToken> GenerateAccessToken(User user, Product product)
        {
            var authClaims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName),
                new(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString())
            };

            var userRoles = await _userManager.GetRolesAsync(user);
            authClaims.AddRange(userRoles.Select(userRole => new Claim(ClaimTypes.Role, userRole)));

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));


            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: product.Id,
                expires: DateTime.Now.Add(_accessTokenLifespan),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );
            return token;
        }


        private static string CreateAuthorisationCode() => RandomString(32);

        private static string RandomString(int length)
        {
            using var rng = new RNGCryptoServiceProvider();
            byte[] randomBytes = new byte[length];
            rng.GetBytes(randomBytes);

            var builder = new StringBuilder(length);
            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
            for (var i = 0; i < length; i++)
            {
                builder.Append(chars[randomBytes[i] % length]);
            }

            return builder.ToString();
        }

        private static string AppendArguments(string uri, Dictionary<string, string?> args)
        {
            var uriBuilder = new UriBuilder(uri);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
            foreach (var (key, value) in args)
            {
                if (value != null)
                    query[key] = value;
            }

            uriBuilder.Query = query.ToString();
            return uriBuilder.ToString();
        }
    }


    [BindProperties]
    // ReSharper disable class InconsistentNaming
    public record AccessTokenRequest
    {
        public string grant_type { get; set; } = null!;
        public string code { get; set; } = null!;
        public string redirect_uri { get; set; } = null!;
        public string client_id { get; set; } = null!;
        public string code_verifier { get; set; } = null!;
    }


    [BindProperties]
    public record AuthorizationRequest
    {
        public string response_type { get; set; } = null!;
        public string client_id { get; set; } = null!;
        public Uri redirect_uri { get; set; } = null!;
        public string code_challenge { get; set; } = null!;
        public string code_challenge_method { get; set; } = null!;
        public string? state { get; set; } = null!;
        public string? scope { get; set; } = null!;
    }

    public record LoginViewModel
    {
        public string? product { get; set; }
        public string? message { get; set; }
    }
}