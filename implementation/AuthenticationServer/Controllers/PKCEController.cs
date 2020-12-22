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
        //TODO: store in db
        private static readonly Dictionary<string, string> _challenges = new();
        private static readonly Dictionary<string, User> _challengeUsers = new();


        private readonly IProductRepository _productRepository;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<PkceController> _logger;
        private readonly IConfiguration _configuration;

        public PkceController(UserManager<User> userManager, IProductRepository productRepository,
            ILogger<PkceController> logger, IConfiguration configuration)
        {
            _userManager = userManager;
            _productRepository = productRepository;
            _logger = logger;
            _configuration = configuration;
        }

        [HttpGet("authorize")]
        public IActionResult Login([FromQuery] AuthorizationRequest request)
        {
            var product = _productRepository.Load(request.client_id);

            var model = new LoginViewModel
            {
                product = product?.Name,
                message = product == null ? "invalid product url!" : null
            };

            return View("login", model);
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> Login([FromForm] string user, [FromForm] string password,
            [FromQuery] AuthorizationRequest request)
        {
            _logger.LogInformation(request.ToString());
            _logger.LogInformation($"{user} {password}");

            string? error = null;
            if (request.response_type != "code")
                error = "invalid response_type";
            else if (request.code_challenge_method != "S256")
                error = "unsupported challenge method";
            else if (request.code_challenge.Length is < 43 or > 128)
                error = "unsupported challenge method";


            var product = _productRepository.Load(request.client_id);

            if (product == null)
                error = "invalid client_id";
            else
            {
                Uri.TryCreate(request.redirect_uri, UriKind.Absolute, out var uri);
                if (uri == null || !product.RedirectUris.Contains(uri))
                    error = "invalid redirect_uri";
            }

            string redirect;

            if (error != null)
            {
                _logger.LogError(error);
                return View("Login", new LoginViewModel {product = product?.Name, message = error});
            }


            //check if user exists and password matches

            var dbUser = await _userManager.FindByNameAsync(user);

            if (dbUser == null || !await _userManager.CheckPasswordAsync(dbUser, password))
            {
                _logger.LogWarning($"{user} tried to log in with invalid credentials");
                return View("Login", new LoginViewModel {product = product?.Name, message = "invalid credentials"});
            }

            // when authenticated generate authorisation code
            var code = CreateAuthorisationCode();
            // save challenge and code to verify later on
            _challenges.Add(request.code_challenge, code);
            _challengeUsers.Add(request.code_challenge, dbUser);

            // redirect to redirect uri with code and optional state as parameter
            redirect = AppendArguments(request.redirect_uri,
                new Dictionary<string, string?> {{"code", code}, {"state", request.state}});
            return Redirect(redirect);
        }

        [HttpPost("token")]
        public async Task<ActionResult> AuthorizationCodeExchange([FromForm] AccessTokenRequest request)
        {
            _logger.LogInformation(request.ToString());

            string? error = null;
            if (request.grant_type != "authorization_code")
                error = "invalid_grant";

            var sha256 = SHA256.Create();
            var hashed = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.code_verifier));
            var encoded = Base64UrlEncoder.Encode(hashed);

            var code = _challenges[encoded];
            if (code != request.code)
            {
                error = "invalid_grant code";
            }

            if (error != null)
            {
                _logger.LogError(error);
                _logger.LogError("redirecting back to calling page");
                return BadRequest(error);
                var uriBuilder = new UriBuilder(request.redirect_uri);
                NameValueCollection responseArguments = HttpUtility.ParseQueryString(uriBuilder.Query);
                responseArguments["error"] = error;
                uriBuilder.Query = responseArguments.ToString();
                var redirect = uriBuilder.ToString();
                return Redirect(redirect);
            }

            var user = _challengeUsers[encoded];
            if (user == null) return BadRequest();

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
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            _logger.LogInformation($"{user} exchanged token successfully");
            return Ok(new
            {
                access_token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo
            });
        }


        private string CreateAuthorisationCode() => RandomString(32);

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
        public string redirect_uri { get; set; } = null!;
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