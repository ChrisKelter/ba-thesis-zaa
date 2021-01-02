using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AuthenticationService.Controllers.DTO;
using AuthenticationService.Data.Manager;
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
        private readonly IProductRepository _productRepository;

        private readonly IRefreshTokenManager _refreshTokenManager;
        private readonly IChallengeManager _challengeManager;


        private readonly UserManager<User> _userManager;
        private readonly ILogger<PkceController> _logger;
        private readonly IConfiguration _configuration;

        private readonly TimeSpan _accessTokenLifespan;

        public PkceController(UserManager<User> userManager, IProductRepository productRepository,
            ILogger<PkceController> logger, IConfiguration configuration, IRefreshTokenManager refreshTokenManager,
            IChallengeManager challengeManager)
        {
            _userManager = userManager;
            _productRepository = productRepository;
            _logger = logger;
            _configuration = configuration;
            _refreshTokenManager = refreshTokenManager;
            _challengeManager = challengeManager;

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
                return View("Login",
                    new LoginViewModel {product = product.Name, message = "user and password required"});
            }

            // oauth parameters are all valid -> try to log in 
            //check if user exists and password matches
            var dbUser = await _userManager.FindByNameAsync(user);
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

            if (_challengeManager.Exists(request.code_challenge))
                return OAuthError.InvalidRequest("duplicate challenge", request);

            var pkceChallenge = _challengeManager.Create(request.code_challenge, dbUser, product);

            // redirect to redirect uri with code and optional state as parameter
            string redirectUrl =
                request.redirect_uri.AppendArguments(new("code", pkceChallenge.Code), new("state", request.state));
            return Redirect(redirectUrl);
        }

        [HttpPost("token")]
        public async Task<ActionResult> Token([FromForm] TokenRequest request) =>
            request.grant_type switch
            {
                "refresh_token" => await Refresh(request),
                "authorization_code" => await AuthorizationCodeExchange(request),
                _ => OAuthError.InvalidGrant()
            };

        private async Task<ActionResult> Refresh(TokenRequest request)
        {
            if (request.refresh_token == null)
                return OAuthError.InvalidRequest("refresh_token is required");

            var refreshToken = _refreshTokenManager.FindAndRemove(request.refresh_token);
            if (refreshToken == null)
                return OAuthError.InvalidGrant("refresh_token invalid");

            var newAccessToken = await GenerateAccessToken(refreshToken.User, refreshToken.Product);
            var newRefreshToken = _refreshTokenManager.Create(refreshToken.User, refreshToken.Product);

            return Ok(new
            {
                access_token = new JwtSecurityTokenHandler().WriteToken(newAccessToken),
                refresh_token = newRefreshToken,
                expiration = newAccessToken.ValidTo
            });
        }


        private async Task<ActionResult> AuthorizationCodeExchange(TokenRequest request)
        {
            if (request.code_verifier == null)
                return OAuthError.InvalidGrant();

            var sha256 = SHA256.Create();
            var hashed = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.code_verifier));
            var challenge = Base64UrlEncoder.Encode(hashed);

            var pkceChallenge = _challengeManager.Load(challenge);
            if (pkceChallenge == null)
                return OAuthError.InvalidRequest();

            if (pkceChallenge.Expiration < DateTime.Now)
                return OAuthError.InvalidGrant("challenge expired");

            if (pkceChallenge.Code != request.code)
                return OAuthError.InvalidGrant("invalid code");

            if (pkceChallenge.Product.Id != request.client_id)
                return OAuthError.InvalidGrant("invalid client_id");

            // challenge completed successfully -> delete one time challenge and return access/refresh tokens
            _challengeManager.Remove(pkceChallenge);

            var accessToken = await GenerateAccessToken(pkceChallenge.User, pkceChallenge.Product);
            var refreshToken = _refreshTokenManager.Create(pkceChallenge.User, pkceChallenge.Product);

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
    }
}