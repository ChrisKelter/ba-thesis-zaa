using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AuthenticationService.Controllers.DTO;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Product = AuthenticationService.Data.Model.Product;
using User = AuthenticationService.Data.Model.User;

namespace AuthenticationService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PkceController : Controller
    {
        private readonly IPkceChallengeRepository _challengeRepository;
        private readonly IProductRepository _productRepository;
        private readonly IRefreshRepository _refreshRepository;

        private readonly UserManager<User> _userManager;
        private readonly ILogger<PkceController> _logger;
        private readonly IConfiguration _configuration;

        private readonly TimeSpan _pkceLifespan;
        private readonly TimeSpan _accessTokenLifespan;

        public PkceController(UserManager<User> userManager, IProductRepository productRepository,
            ILogger<PkceController> logger, IConfiguration configuration, IPkceChallengeRepository challengeRepository, IRefreshRepository refreshRepository)
        {
            _userManager = userManager;
            _productRepository = productRepository;
            _logger = logger;
            _configuration = configuration;
            _challengeRepository = challengeRepository;
            _refreshRepository = refreshRepository;
            _pkceLifespan = TimeSpan.FromMinutes(_configuration.GetSection("Oauth:PkceLifespanMinutes").Get<double>());
            _accessTokenLifespan =
                TimeSpan.FromMinutes(_configuration.GetSection("Oauth:AccessTokenLifespanMinutes").Get<double>());
        }

        [HttpGet("authorize")]
        public IActionResult Login([FromQuery] AuthorizationRequest request)
        {
            var product = request.client_id != null ? _productRepository.Load(request.client_id) : null;

            return View("login", new LoginViewModel
            {
                product = product?.Name,
                message = product == null ? "invalid client_id!" : null
            });
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> Login([FromForm] string? user, [FromForm] string? password,
            [FromQuery] AuthorizationRequest request)
        {
            // check if product with given id exists
            if (request.client_id == null)
                return View("login", new LoginViewModel {message = "invalid client_id"});
            var product = _productRepository.Load(request.client_id);
            if (product == null)
                return View("login", new LoginViewModel {message = "invalid client_id"});

            // check if redirect uri is valid
            if (request.redirect_uri == null || !product.RedirectUris.Contains(request.redirect_uri))
                return View("login", new LoginViewModel {product = product.Name, message = "invalid redirect_uri"});

            // Redirect url is valid -> other errors are returned in redirect

            if (request.response_type != "code")
                return OAuthError.InvalidRequest("invalid response type", request);

            if (request.code_challenge_method != "S256")
                return OAuthError.InvalidRequest("unsupported challenge method", request);

            if (request.code_challenge?.Length is null or < 43 or > 128)
                return OAuthError.InvalidRequest("invalid challenge length", request);

            if (user == null || password == null)
            {
                return View("Login", new LoginViewModel {product = product.Name, message = "user and password required"});
            }
            
            // oauth parameters are all valid -> try to log in 
            //check if user exists and password matches
            var dbUser =await _userManager.FindByNameAsync(user);
            if (dbUser == null || !await _userManager.CheckPasswordAsync(dbUser, password))
            {
                _logger.LogWarning($"{user} tried to log in with invalid credentials");
                return View("Login", new LoginViewModel {product = product.Name, message = "invalid credentials"});
            }

            
            if (!_productRepository.HasUser(product, dbUser))
            {
                _logger.LogWarning($"{user} tried to access unauthorized product");
                return View("Login", new LoginViewModel {product = product.Name, message = "invalid credentials"});
            }

            // when authenticated generate authorisation code
            var code = CreateAuthorisationCode();
            // save challenge and code to verify later on
            if (_challengeRepository.Exists(request.code_challenge))
                return OAuthError.InvalidRequest("duplicate challenge", request);

            _challengeRepository.Save(new PkceChallenge
            {
                CodeChallenge = request.code_challenge,
                Code = code,
                User = dbUser,
                Product = product,
                Expiration = DateTime.Now.Add(_pkceLifespan)
            });

            // redirect to redirect uri with code and optional state as parameter
            string redirectUrl = request.redirect_uri.AppendArguments(new("code", code), new("state", request.state));
            return Redirect(redirectUrl);
        }

        [HttpPost("token")]
        public async Task<ActionResult> AuthorizationCodeExchange([FromForm] AccessTokenRequest request)
        {
            _logger.LogInformation(request.ToString());

            if (request.grant_type != "authorization_code" || request.code_verifier == null)
                return OAuthError.InvalidGrant();

            var sha256 = SHA256.Create();
            var hashed = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.code_verifier));
            var challenge = Base64UrlEncoder.Encode(hashed);

            var pkceChallenge = _challengeRepository.Load(challenge);
            if (pkceChallenge == null)
                return OAuthError.InvalidRequest();

            if (pkceChallenge.Expiration < DateTime.Now)
                return OAuthError.InvalidGrant("challenge expired");

            if (pkceChallenge.Code != request.code)
                return OAuthError.InvalidGrant("invalid code");

            if (pkceChallenge.Product.Id != request.client_id)
                return OAuthError.InvalidGrant("invalid client_id");
            
            // challenge completed successfully -> delete one time challenge and return access/refresh tokens
            _challengeRepository.Remove(challenge);

            var product = pkceChallenge.Product;
            var accessToken = await GenerateAccessToken(pkceChallenge.User, product);
            var refreshToken = await GenerateRefreshToken(pkceChallenge.User, product);

            _logger.LogInformation($"{pkceChallenge.User} exchanged token successfully");
            return Ok(new
            {
                access_token = new JwtSecurityTokenHandler().WriteToken(accessToken),
                refresh_token = refreshToken,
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

        private async Task<string> GenerateRefreshToken(User user, Product product)
        {
            var token = RandomString(128);
            _refreshRepository.Save(token, user, product);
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
    }
}