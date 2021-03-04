using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Security.Claims;
using System.Threading.Tasks;
using Auth.DTO;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;
using OpenIddict.Core;
using OpenIddict.Server.AspNetCore;

namespace Auth.Controllers
{
    [ApiController]
    [Route("~/connect/")]
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly UserManager _userManager;
        private readonly IProductManager _productManager;

        private readonly IOpenIddictApplicationManager _applicationManager;
        private readonly SignInManager<User> _signInManager;


        private readonly ILogger<AuthController> _logger;

        public AuthController(
        UserManager userManager,
        IProductManager productManager,
        ILogger<AuthController> logger, 
        //     // IChallengeManager challengeManager, ITokenManager tokenManager,
        IOpenIddictApplicationManager applicationManager,
        SignInManager<User> signInManager
        )
        {
            _userManager = userManager;
            _productManager = productManager;
            _logger = logger;
            // _challengeManager = challengeManager;
            // _tokenManager = tokenManager;
            _applicationManager = applicationManager;
            _signInManager = signInManager;
        }

        [HttpGet("hello")]
        public string Hello()
        {
            _logger.LogInformation("{Time}",DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
            return "hello world " + DateTime.UtcNow;
        }

        [HttpGet("authorize")]
        public RedirectResult Authorize()
        {
            var request = RequireOpenIddictRequest();
        
            var queryString = Request.HasFormContentType
                ? QueryString.Create(Request.Form.ToList())
                : Request.QueryString;
            return request.HasScope("no-windows")
                ? Redirect("form-authorize" + queryString)
                : Redirect("windows-authorize" + queryString);
        }
        //
        //
        // [HttpGet("form-authorize")]
        // public async Task<IActionResult> Login()
        // {
        //     var request = RequireOpenIddictRequest();
        //
        //     var product = request.ClientId is not null
        //         ? await _applicationManager.FindByClientIdAsync(request.ClientId)
        //         : null;
        //
        //     return View("Login", new LoginViewModel
        //     {
        //         product = product,
        //         message = product is null ? "invalid client_id!" : null
        //     });
        // }
        //
        //
        // [HttpPost("form-authorize")]
        // public async Task<IActionResult> Login([FromForm] string? user, [FromForm] string? password)
        // {
        //     var request = RequireOpenIddictRequest();
        //
        //     var (product, productError) = await ValidateProduct(request.RedirectUri, request.ClientId);
        //     if (productError is not null || product is null)
        //         return View("Login", new LoginViewModel {product = product, message = productError});
        //
        //     if (!await _applicationManager.HasConsentTypeAsync(product, OpenIddictConstants.ConsentTypes.Implicit))
        //     {
        //         return Forbid(
        //             authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
        //             properties: new AuthenticationProperties(new Dictionary<string, string?>
        //             {
        //                 [OpenIddictServerAspNetCoreConstants.Properties.Error] = OpenIddictConstants.Errors.ServerError,
        //                 [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
        //                     "The specified client application is not correctly configured."
        //             }));
        //     }
        //
        //     if (user is null || password is null)
        //     {
        //         return View("Login", new LoginViewModel {product = product, message = "user and password required"});
        //     }
        //
        //     // oauth parameters are all valid -> try to log in 
        //     //check if user exists and password matches
        //     var dbUser = await _userManager.Load(user);
        //     if (dbUser is null || !await _userManager.CheckPasswordAsync(dbUser, password))
        //     {
        //         _logger.LogWarning("{User} tried to log in with invalid credentials", user);
        //         return View("Login", new LoginViewModel {product = product, message = "invalid credentials"});
        //     }
        //
        //     // check if user is allowed to use product and generate challenge
        //     if (!_productManager.HasUser(product!, dbUser).Result)
        //     {
        //         _logger.LogWarning("{User} tried to access unauthorized product", dbUser);
        //         return View("Login", new LoginViewModel {product = product, message = "invalid credentials"});
        //     }
        //
        //
        //     var principal = await _signInManager.CreateUserPrincipalAsync(dbUser);
        //
        //     return SignIn(new ClaimsPrincipal(principal), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        // }
        //
        [Authorize]
        [HttpPost("windows-authorize")]
        [HttpGet("windows-authorize")]
        public async Task<IActionResult> WindowsAuth()
        {
            _logger.LogInformation("windows auth handler");
            var request = RequireOpenIddictRequest();
            _logger.LogInformation("request is {Request}", request.State);
        
            var (product, productError) = await ValidateProduct(request.RedirectUri, request.ClientId);
            if (productError is not null || product is null)
            {
                _logger.LogError("{Error} - {Product}",productError,product);
                return Unauthorized(productError);
            }
        
            // Redirect url is valid -> other errors are returned in redirect
        
            var identityName = User?.Identity?.Name;
            if (identityName is null)
            {
                // This Redirect and Unauthorized Combination is needed to allow the windows auth process.
                // Only when the windows auth process fails then the http refresh redirects to the form login.
                var queryString = Request.HasFormContentType
                    ? QueryString.Create(Request.Form.ToList())
                    : Request.QueryString;
        
                return new ContentResult
                {
                    StatusCode = (int) HttpStatusCode.Unauthorized,
                    ContentType = MediaTypeNames.Text.Html,
                    Content = $"<meta http-equiv=\"refresh\" content=\"1;url=form-authorize{queryString}\">",
                };
            }
        
            // oauth parameters are all valid -> try to log in 
            // check if user with given WindowsIdentity exists
            var dbUser = await _userManager.LoadByWindowsIdentity(identityName);
            if (dbUser is null)
            {
                _logger.LogWarning("{Name} tried to log in but is not in registered", identityName);
                return Redirect("form-authorize" + Request.QueryString);
            }
        
            // check if user is allowed to use product and generate challenge
        
            if (!_productManager.HasUser(product, dbUser).Result)
            {
                _logger.LogWarning("{User} tried to access unauthorized product", dbUser);
                return Redirect("form-authorize" + Request.QueryString);
            }
        
            var principal = await _signInManager.CreateUserPrincipalAsync(dbUser);
            return SignIn(new ClaimsPrincipal(principal), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }
        
        
        private async Task<(Product? product, string? error)> ValidateProduct(string? redirectUri, string? clientId)
        {
            // check if product with given id exists
            if (clientId is null) return (null, "invalid client_id");
            var product = await _applicationManager.FindByClientIdAsync(clientId);
            if (product is null) return (null, "invalid client_id");
        
            // check if redirect uri is valid
        
            if (redirectUri is null || !await _applicationManager.ValidateRedirectUriAsync(product, redirectUri))
            {
                return (product as Product, "invalid redirect_uri");
            }
        
            return (product as Product, null);
        }


        /*
         
         
                private async Task<RedirectResult> RedirectToCode(AuthorizationRequest req, User dbUser, Product product)
        {
            var pkceChallenge = await _challengeManager.Create(req.code_challenge!, dbUser, product);
            // redirect to redirect uri with code and optional state as parameter
            string redirectUrl = req.redirect_uri!.AppendArguments(
                new("code", pkceChallenge.Code),
                new("state", req.state)
            );
            return Redirect(redirectUrl);
        }
         
            private async Task<ActionResult?> ValidateRequest(AuthorizationRequest request)
        {
            if (request.response_type != "code")
                return OAuthError.InvalidRequest("invalid response_type", request);

            if (request.code_challenge_method != "S256")
                return OAuthError.InvalidRequest("unsupported code_challenge_method", request);

            if (request.scope is null || !request.scope.Split(" ").Contains("openid"))
                return OAuthError.InvalidScope("openid scope is required by spec", request);

            if (request.code_challenge?.Length is null or < 43 or > 128)
                return OAuthError.InvalidRequest("invalid code_challenge length", request);

            if (await _challengeManager.Exists(request.code_challenge))
                return OAuthError.InvalidRequest("duplicate code_challenge", request);

            return null;
        }
         
         [HttpPost("token")]
        [EnableCors("any")]
        public async Task<ActionResult<TokenResponse>> Token([FromForm] TokenRequest request) =>
            request.grant_type switch
            {
                "refresh_token" => await Refresh(request),
                "authorization_code" => await AuthorizationCodeExchange(request),
                _ => OAuthError.UnsupportedGrantType()
            };

        private async Task<ActionResult<TokenResponse>> Refresh(TokenRequest request)
        {
            if (request.refresh_token is null)
                return OAuthError.InvalidRequest("refresh_token is required");

            var refreshToken = await _tokenManager.FindAndRemoveRefreshToken(request.refresh_token);
            if (refreshToken is null)
                return OAuthError.InvalidGrant("refresh_token invalid");

            if (!await _productManager.HasUser(refreshToken.Product, refreshToken.User))
                return OAuthError.InvalidGrant("can't access product anymore");

            return Ok(await _tokenManager.GenerateTokenResponse(refreshToken.User, refreshToken.Product));
        }

        private async Task<ActionResult<TokenResponse>> AuthorizationCodeExchange(TokenRequest request)
        {
            if (request.code_verifier is null)
                return OAuthError.InvalidGrant();

            using SHA256 sha256 = SHA256.Create();
            var hashed = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.code_verifier));
            var challenge = Base64UrlEncoder.Encode(hashed);

            var pkceChallenge = await _challengeManager.Load(challenge);
            if (pkceChallenge is null)
                return OAuthError.InvalidRequest();

            if (pkceChallenge.Expiration < DateTime.UtcNow)
                return OAuthError.InvalidGrant("challenge expired");

            if (pkceChallenge.Code != request.code)
                return OAuthError.InvalidGrant("invalid code");

            if (pkceChallenge.Product.Id != request.client_id)
                return OAuthError.InvalidGrant("invalid client_id");

            // challenge completed successfully -> delete one time challenge and return access/refresh tokens
            await _challengeManager.Remove(pkceChallenge);

            return await _tokenManager.GenerateTokenResponse(pkceChallenge.User, pkceChallenge.Product);
        }*/

        private OpenIddictRequest RequireOpenIddictRequest()
        {
            return HttpContext.GetOpenIddictServerRequest() ??
                   throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");
        }
    }
}