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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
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
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly IProductRepository _productRepository;

        private readonly IRefreshTokenManager _refreshTokenManager;
        private readonly ITokenManager _tokenManager;
        private readonly IChallengeManager _challengeManager;


        private readonly UserManager<User> _userManager;
        private readonly ILogger<AuthController> _logger;


        public AuthController(UserManager<User> userManager, IProductRepository productRepository,
            ILogger<AuthController> logger, IConfiguration configuration, IRefreshTokenManager refreshTokenManager,
            IChallengeManager challengeManager, ITokenManager tokenManager)
        {
            _userManager = userManager;
            _productRepository = productRepository;
            _logger = logger;
            _refreshTokenManager = refreshTokenManager;
            _challengeManager = challengeManager;
            _tokenManager = tokenManager;
        }

        [HttpGet("authorize")]
        public IActionResult Login([FromQuery] AuthorizationRequest request)
        {
            var product = request.client_id is not null ? _productRepository.Load(request.client_id) : null;

            return View("login", new LoginViewModel
            {
                product = product,
                message = product is null ? "invalid client_id!" : null
            });
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> Login([FromForm] string? user, [FromForm] string? password,
            [FromQuery] AuthorizationRequest req)
        {
            if (!ValidateRedirectUri(req, out var product, out var message))
                return View("login", new LoginViewModel {product = product, message = message});

            // Redirect url is valid -> other errors are returned in redirect
            if (!ValidateRequest(req, out var errorDescription))
                return OAuthError.InvalidRequest(errorDescription, req);

            if (user is null || password is null)
            {
                return View("Login", new LoginViewModel {product = product, message = "user and password required"});
            }

            // oauth parameters are all valid -> try to log in 
            //check if user exists and password matches
            var dbUser = await _userManager.FindByNameAsync(user);
            if (dbUser is null || !await _userManager.CheckPasswordAsync(dbUser, password))
            {
                _logger.LogWarning($"{user} tried to log in with invalid credentials");
                return View("Login", new LoginViewModel {product = product, message = "invalid credentials"});
            }

            // check if user is allowed to use product and generate challenge
            if (!_productRepository.HasUser(product!, dbUser))
            {
                _logger.LogWarning($"{dbUser} tried to access unauthorized product");
                return View("Login", new LoginViewModel {product = product, message = "invalid credentials"});
            }
            
            return RedirectToCode(req, dbUser, product);
        }

        [Authorize]
        [HttpPost("windows-authorize")]
        public async Task<IActionResult> WindowsAuth([FromQuery] AuthorizationRequest req)
        {
            if (!ValidateRedirectUri(req, out var product, out var message))
                return Unauthorized(message);

            // Redirect url is valid -> other errors are returned in redirect
            if (!ValidateRequest(req, out var errorDescription))
                return OAuthError.InvalidRequest(errorDescription, req);

            var identityName = User?.Identity?.Name;
            if (identityName is null) return Unauthorized();

            var split = identityName.Split('\\');
            var domain = split[0];
            var name = split[1];

            // TODO? assert domain is correct / store user with domain? or is it sufficiently handled by IIS and AD

            _logger.LogInformation($"User from domain {domain} with name {name} authenticated with windows auth");
            
            // oauth parameters are all valid -> try to log in 
            //check if user exists and password matches
            var dbUser = await _userManager.FindByNameAsync(name);
            if (dbUser is null)
            {
                _logger.LogWarning($"{identityName} tried to log in but is not in registered");
                return Unauthorized();
            }

            // check if user is allowed to use product and generate challenge

            if (!_productRepository.HasUser(product!, dbUser))
            {
                _logger.LogWarning($"{dbUser} tried to access unauthorized product");
                return Unauthorized();
            }
            
            return RedirectToCode(req, dbUser, product);
        }

        private RedirectResult RedirectToCode(AuthorizationRequest req, User dbUser, Product product)
        {
            var pkceChallenge = _challengeManager.Create(req.code_challenge!, dbUser, product);
            // redirect to redirect uri with code and optional state as parameter
            string redirectUrl = req.redirect_uri!.AppendArguments(
                new("code", pkceChallenge.Code),
                new("state", req.state)
            );
            return Redirect(redirectUrl);
        }

        private bool ValidateRequest(AuthorizationRequest request, out string? error)
        {
            if (request.response_type != "code")
            {
                error = "invalid response type";
                return false;
            }

            if (request.code_challenge_method != "S256")
            {
                error = "unsupported challenge method";
                return false;
            }

            if (request.code_challenge?.Length is null or < 43 or > 128)
            {
                error = "invalid challenge length";
                return false;
            }

            if (_challengeManager.Exists(request.code_challenge))
            {
                error = "duplicate challenge";
                return false;
            }


            error = null;
            return true;
        }

        private bool ValidateRedirectUri(AuthorizationRequest request, out Product? product, out string? message)
        {
            // check if product with given id exists
            if (request.client_id is null)
            {
                product = null;
                message = "invalid client_id";
                return false;
            }

            product = _productRepository.Load(request.client_id);
            if (product is null)
            {
                message = "invalid client_id";
                return false;
            }

            // check if redirect uri is valid
            if (request.redirect_uri is null || !product.RedirectUris.Contains(request.redirect_uri))
            {
                message = "invalid redirect_uri";
                return false;
            }

            message = null;
            return true;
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
            if (request.refresh_token is null)
                return OAuthError.InvalidRequest("refresh_token is required");

            var refreshToken = _refreshTokenManager.FindAndRemove(request.refresh_token);
            if (refreshToken is null)
                return OAuthError.InvalidGrant("refresh_token invalid");

            return Ok(await _tokenManager.GenerateTokenResponse(refreshToken.User, refreshToken.Product));
        }


        private async Task<ActionResult> AuthorizationCodeExchange(TokenRequest request)
        {
            if (request.code_verifier is null)
                return OAuthError.InvalidGrant();

            var sha256 = SHA256.Create();
            var hashed = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.code_verifier));
            var challenge = Base64UrlEncoder.Encode(hashed);

            var pkceChallenge = _challengeManager.Load(challenge);
            if (pkceChallenge is null)
                return OAuthError.InvalidRequest();

            if (pkceChallenge.Expiration < DateTime.Now)
                return OAuthError.InvalidGrant("challenge expired");

            if (pkceChallenge.Code != request.code)
                return OAuthError.InvalidGrant("invalid code");

            if (pkceChallenge.Product.Id != request.client_id)
                return OAuthError.InvalidGrant("invalid client_id");

            // challenge completed successfully -> delete one time challenge and return access/refresh tokens
            _challengeManager.Remove(pkceChallenge);

            return Ok(await _tokenManager.GenerateTokenResponse(pkceChallenge.User, pkceChallenge.Product));
        }
    }
}