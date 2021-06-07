using System;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Threading.Tasks;
using Auth.Manager;
using Auth.ViewModel;
using Management.Data.Manager;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace Auth.Controllers
{
    [ApiController]
    [Route("~/connect/")]
    [AllowAnonymous]
    [DisableCors]
    public class AuthController : Controller
    {
        private readonly AuthManager _authManager;
        private readonly ProductManager _productManager;

        public AuthController(AuthManager authManager, ProductManager productManager)
        {
            _authManager = authManager;
            _productManager = productManager;
        }

        /**
         * Redirects to form- or windows-authorize
         * depending on the existence of the CustomScopes.WindowsAuth scope 
         */
        [HttpGet("authorize")]
        [HttpPost("authorize")]
        public RedirectResult Authorize()
        {
            var request = RequireOpenIddictRequest();

            var queryString = GetQueryString();

            return request.HasScope(CustomScopes.WindowsAuth)
                ? Redirect("windows-authorize" + queryString)
                : Redirect("form-authorize" + queryString);
        }

        /**
         * Returns the login form with the according Product information
         */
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

        /**
         * Tries to log in with supplied username and password from form
         */
        [HttpPost("form-authorize")]
        public async Task<IActionResult> Login()
        {
            var request = RequireOpenIddictRequest();
            var result = await _authManager.FormLogin(request);
            return result switch
            {
                AuthenticationError authError => View("Login",
                    new LoginViewModel(request, authError.Product, authError.Message)),

                ProductError productError => View("Login",
                    new LoginViewModel(request, productError.Product, productError.Message)),

                UnauthorizedError unauthorizedError => View("Login",
                    new LoginViewModel(request, unauthorizedError.Product, "not authorized for product")),

                Success success => SignIn(success.Principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme),

                _ => throw new ArgumentOutOfRangeException(nameof(result))
            };
        }

        /**
         * Tries to log in with the supplied windows credentials
         */
        [Authorize]
        [HttpPost("windows-authorize")]
        [HttpGet("windows-authorize")]
        public async Task<IActionResult> WindowsAuth()
        {
            var request = RequireOpenIddictRequest();
            var result = await _authManager.WindowsLogin(request, User);

            return result switch
            {
                ProductError productError => Forbid(productError.Message),

                // This Redirect and Unauthorized Combination is needed to allow the windows auth process.
                // Only when the windows auth process fails then the http refresh redirects to the form login.
                MissingIdentity => new ContentResult
                {
                    StatusCode = (int) HttpStatusCode.Unauthorized,
                    ContentType = MediaTypeNames.Text.Html,
                    Content = $"<meta http-equiv=\"refresh\" content=\"1;url=form-authorize{GetQueryString()}\">",
                },

                AuthenticationError => Redirect("form-authorize" + GetQueryString()),
                UnauthorizedError => Redirect("form-authorize" + GetQueryString()),

                Success success => SignIn(success.Principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme),

                _ => throw new ArgumentOutOfRangeException(nameof(result))
            };
        }

        /**
         * Extracts the query string from either form or query
         */
        private QueryString GetQueryString() => Request.HasFormContentType
            ? QueryString.Create(Request.Form.ToList())
            : Request.QueryString;

        /**
         * Extracts the OpenIddictServerRequest
         * throws ArgumentException if request is invalid
         */
        private OpenIddictRequest RequireOpenIddictRequest() =>
            HttpContext.GetOpenIddictServerRequest() ??
            throw new ArgumentException("The OpenID Connect request cannot be retrieved.");
    }
}