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

// disable warning for parameters that are  
#pragma warning disable 1572

namespace Auth.Controllers
{
    /// <summary>
    /// Implementation for the OpenID connect Autthorization Enpoint. 
    /// <a href="https://openid.net/specs/openid-connect-core-1_0.html#AuthorizationEndpoint">OpenID Connect Authorization Endpoint Specification</a> 
    /// </summary>
    [ApiController]
    [Route("~/connect/")]
    [AllowAnonymous]
    [DisableCors]
    public class AuthController : Controller
    {
        private readonly AuthManager _authManager;
        private readonly ProductManager _productManager;

        /// <inheritdoc />
        public AuthController(AuthManager authManager, ProductManager productManager)
        {
            _authManager = authManager;
            _productManager = productManager;
        }

        /// <summary>
        /// The initial endpoint to send the OpenID Connect Authentication Request to.
        /// Redirects to form- or windows-authorize depending on the existence of the scope.
        /// <a href="https://openid.net/specs/openid-connect-core-1_0.html#AuthRequest">OpenID Connect Authentication Request Specification</a>
        /// </summary>
        /// <param name="scope">Required and must contain 'openid'.<br/>
        /// The scope 'windows_auth' indicates that Windows Authentication will be tried.<br/>
        /// The scope 'offline' indicates that a refresh token will be provided.<br/>
        /// The scope 'email' indicates that the users email address will be present in the identity token.<br/>
        /// The scope 'profile' indicates that the identity token will be filled with user information</param>
        /// <param name="response_type">Must be 'code'</param>
        /// <param name="client_id">The ClientId of thg Product where the authentication request was made</param>
        /// <param name="redirect_uri">A URI that is configured with the according Product. The client will be redirected to this URI after successful authentication</param>
        /// <param name="code_challenge_method">Must be 'S256'</param>
        /// <param name="code_challenge">Must be calculated from the 'code_verifier', a random value that is kept secret by the client.<code>BASE64URL-ENCODE(SHA256(ASCII(code_verifier))) = code_challenge</code></param>
        /// <param name="state">A random value that gets returned after authentication to to mitigate CSRF attacks</param>
        /// <param name="nonce">A random value that gets embedded inside the id token to mitigate replay attacks</param>
        
        /// <responce code="302">Redirect to the specific authorization endpoint 'form-authorize' or 'windows-authorize'</responce>
        /// <remarks>Parameters describe Post or Get Parameters</remarks>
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
        
        /// <summary>
        /// Returns the login form (Login.cshtml) with the according Product information.
        /// The Client Gets redirected to here from <see cref="Authorize"/>
        /// </summary>
        /// <response code="200">A View of the login form with the OpenID Connect Authentication Request Parameters</response>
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

        /// <summary>
        /// Tries to Authenticate the user from the submitted login form (Login.cshtml) 
        /// </summary>
        /// <response code="302">A redirect to either the specified 'redirect_uri' when the Authentication is successful or the form again with an error message if the Authentication is not successful.</response>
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

        /// <summary>
        /// Tries to log in with the supplied windows credentials 
        /// </summary>
        /// <response code="302">A redirect to either the specified 'redirect_uri' when the Authentication is successful or the form login the windows authentication is not successful.</response>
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

        /// <summary>
        /// Extracts and returns the query string from either form or query
        /// </summary>
        private QueryString GetQueryString() => Request.HasFormContentType
            ? QueryString.Create(Request.Form.ToList())
            : Request.QueryString;

        /// <summary>
        /// Extracts and returns the OpenIddictServerRequest
        /// </summary>
        /// <exception cref="ArgumentException">If the current request does not resemble an OpenIddictRequest</exception>
        private OpenIddictRequest RequireOpenIddictRequest() =>
            HttpContext.GetOpenIddictServerRequest() ??
            throw new ArgumentException("The OpenID Connect request cannot be retrieved.");
    }
}