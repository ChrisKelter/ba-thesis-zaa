using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Auth.DTO;
using Auth.Manager;
using AuthenticationService;
using AuthenticationService.Data.Manager;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Controllers
{
    [ApiController]
    [Route("auth")]
    [AllowAnonymous]
    public class AuthController : Controller
    {
        // TODO: use product manager?
        private readonly IProductManager _productManager;

        private readonly ITokenManager _tokenManager;
        private readonly IChallengeManager _challengeManager;
        private readonly UserManager<User> _userManager;

        private readonly ILogger<AuthController> _logger;

        public AuthController(UserManager<User> userManager, IProductManager productManager,
            ILogger<AuthController> logger, IChallengeManager challengeManager, ITokenManager tokenManager)
        {
            _userManager = userManager;
            _productManager = productManager;
            _logger = logger;
            _challengeManager = challengeManager;
            _tokenManager = tokenManager;
        }

        [HttpGet("authorize")]
        public async Task<IActionResult> Login([FromQuery] AuthorizationRequest request)
        {
            var product = request.client_id is not null ? await _productManager.Load(request.client_id) : null;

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
            (var validRedirectUrl, Product product, string message) = await ValidateRedirectUri(req);
            if (!validRedirectUrl)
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
            if (!_productManager.HasUser(product!, dbUser).Result)
            {
                _logger.LogWarning($"{dbUser} tried to access unauthorized product");
                return View("Login", new LoginViewModel {product = product, message = "invalid credentials"});
            }

            return RedirectToCode(req, dbUser, product);
        }

        [Authorize]
        [HttpPost("windows-authorize")]
        [HttpGet("windows-authorize")]
        public async Task<IActionResult> WindowsAuth([FromQuery] AuthorizationRequest req)
        {
            (var validRedirectUrl, Product product, string message) = await ValidateRedirectUri(req);
            if (!validRedirectUrl)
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

            if (!_productManager.HasUser(product!, dbUser).Result)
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

        private async Task<Tuple<bool, Product, string>> ValidateRedirectUri(AuthorizationRequest request)
        {
            // check if product with given id exists
            if (request.client_id is null)
            {
                return new Tuple<bool, Product, string>(false, null!, "invalid client_id");
            }

            try
            {
                Product product = await _productManager.Load(request.client_id);
                
                // check if redirect uri is valid
                if (request.redirect_uri is null || !product.RedirectUris.Contains(request.redirect_uri))
                {
                    return new Tuple<bool, Product, string>(false, null!, "invalid redirect_uri");
                }
                
                return new Tuple<bool, Product, string>(false, product, null!);
            }

            catch (Exception e)
            {
                return new Tuple<bool, Product, string>(false, null!, "invalid client_id");
            }
        }


        [HttpPost("token")]
        [EnableCors("any")]
        public async Task<ActionResult> Token([FromForm] TokenRequest request) =>
            request.grant_type switch
            {
                "refresh_token" => await Refresh(request),
                "authorization_code" => await AuthorizationCodeExchange(request),
                _ => OAuthError.UnsupportedGrantType()
            };

        private async Task<ActionResult> Refresh(TokenRequest request)
        {
            if (request.refresh_token is null)
                return OAuthError.InvalidRequest("refresh_token is required");

            var refreshToken = _tokenManager.FindAndRemoveRefreshToken(request.refresh_token);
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