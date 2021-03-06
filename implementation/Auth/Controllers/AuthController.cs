using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Security.Claims;
using System.Threading.Tasks;
using Auth.ViewModel;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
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
    [DisableCors]
    public class AuthController : Controller
    {
        private readonly UserManager _userManager;
        private readonly ProductManager _productManager;

        private readonly SignInManager<User> _signInManager;


        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager userManager,
            ProductManager productManager,
            SignInManager<User> signInManager,
            ILogger<AuthController> logger
        )
        {
            _userManager = userManager;
            _productManager = productManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [HttpGet("hello")]
        public string Hello()
        {
            _logger.LogInformation("{Time}", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
            return "hello world " + DateTime.UtcNow;
        }

        [HttpGet("authorize")]
        public RedirectResult Authorize()
        {
            var request = RequireOpenIddictRequest();

            var queryString = Request.HasFormContentType
                ? QueryString.Create(Request.Form.ToList())
                : Request.QueryString;
            return request.HasScope("windows-auth")
                ? Redirect("windows-authorize" + queryString)
                : Redirect("form-authorize" + queryString);
        }

        //
        //
        [HttpGet("form-authorize")]
        public async Task<IActionResult> LoginGet()
        {
            var request = RequireOpenIddictRequest();

            var product = request.ClientId is not null
                ? await _productManager.FindByClientIdAsync(request.ClientId)
                : null;

            var message = product is null ? "invalid client_id!" : null;
            return View("Login", new LoginViewModel(request, product, message));
        }

        [HttpPost("form-authorize")]
        public async Task<IActionResult> Login()
        {
            var request = RequireOpenIddictRequest();

            var (product, productError) = await ValidateProduct(request.RedirectUri, request.ClientId);
            if (productError is not null || product is null)
                return View("Login", new LoginViewModel(request, product, productError));

            if (!await _productManager.HasConsentTypeAsync(product, OpenIddictConstants.ConsentTypes.Implicit))
            {
                return Forbid(
                    authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    properties: new AuthenticationProperties(new Dictionary<string, string?>
                    {
                        [OpenIddictServerAspNetCoreConstants.Properties.Error] = OpenIddictConstants.Errors.ServerError,
                        [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                            "The specified client application is not correctly configured."
                    }));
            }

            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return View("Login", new LoginViewModel(request, product, "user and password required"));
            }

            // oauth parameters are all valid -> try to log in 
            //check if user exists and password matches
            var dbUser = await _userManager.Load(request.Username);
            if (dbUser is null || !await _userManager.CheckPasswordAsync(dbUser, request.Password))
            {
                _logger.LogWarning("{User} tried to log in with invalid credentials", request.Username);
                return View("Login", new LoginViewModel(request, product, "invalid credentials"));
            }

            // check if user is allowed to use product and generate challenge
            if (!await _userManager.HasProduct(dbUser, product))
            {
                _logger.LogWarning("{User} tried to access unauthorized product", dbUser);
                return View("Login", new LoginViewModel(request, product, "invalid credentials"));
            }

            return await CreatePrincipalAndSignIn(dbUser, product, request.GetScopes());
        }

        //
        [Authorize]
        [HttpPost("windows-authorize")]
        [HttpGet("windows-authorize")]
        public async Task<IActionResult> WindowsAuth()
        {
            var request = RequireOpenIddictRequest();

            var (product, productError) = await ValidateProduct(request.RedirectUri, request.ClientId);
            if (productError is not null || product is null)
            {
                _logger.LogError("{Error} - {Product}", productError, product);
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

            return await CreatePrincipalAndSignIn(dbUser, product, request.GetScopes());
        }

        private async Task<IActionResult> CreatePrincipalAndSignIn(User dbUser, Product product, IEnumerable<string> scopes)
        {
            ClaimsPrincipal principal = await _signInManager.CreateUserPrincipalAsync(dbUser);
            
            principal.SetScopes(scopes.Where(s=>!s.Equals("windows-auth")));
            
            principal.SetClaim(OpenIddictConstants.Claims.Subject, dbUser.Id);
            
            principal.SetClaim(OpenIddictConstants.Claims.AuthorizedParty, product.ClientId);
            dbUser = (await _userManager.LoadUserWithProducts(dbUser.Id))!;
            IEnumerable<string> audiences = dbUser.Products.Select(p => p.ClientId).Where(id => id != null)!;
            principal.SetAudiences(audiences);
            
            foreach (var claim in principal.Claims.Where(c => c.Type is OpenIddictConstants.Claims.Audience or OpenIddictConstants.Claims.AuthorizedParty))
            {
                claim.GetDestinations();
                claim.SetDestinations(OpenIddictConstants.Destinations.AccessToken);
                claim.GetDestinations();
            }

            var claimsPrincipal = new ClaimsPrincipal(principal);
            
            return SignIn(claimsPrincipal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }


        private async Task<(Product? product, string? error)> ValidateProduct(string? redirectUri, string? clientId)
        {
            // check if product with given id exists
            if (string.IsNullOrWhiteSpace(clientId)) return (null, "invalid client_id");
            var product = await _productManager.FindByClientIdAsync(clientId);
            if (product is null) return (null, "invalid client_id");

            // check if redirect uri is valid

            if (redirectUri is null || !await _productManager.ValidateRedirectUriAsync(product, redirectUri))
            {
                return (product, "invalid redirect_uri");
            }

            return (product, null);
        }

        private OpenIddictRequest RequireOpenIddictRequest()
        {
            return HttpContext.GetOpenIddictServerRequest() ??
                   throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");
        }
    }
}