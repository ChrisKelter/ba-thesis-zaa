using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Auth.Manager
{
    /// <summary>
    /// Contains methods to perform authentication.  
    /// </summary>
    public class AuthManager
    {
        private readonly ILogger<AuthManager> _logger;
        private readonly ProductManager _productManager;
        private readonly UserManager _userManager;
        private readonly SignInManager<User> _signInManager;

        /// <summary>Constructor</summary>
        public AuthManager(ILogger<AuthManager> logger, ProductManager productManager, UserManager userManager,
            SignInManager<User> signInManager)
        {
            _logger = logger;
            _productManager = productManager;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        /// <summary>
        /// Checks the authentication request and continues the flow if valid. 
        /// </summary>
        /// <param name="request">The OpenIddictRequest with the necessary parameters</param>
        /// <param name="authenticate">A function to perform the actual authentication, that returns the User and/or an ILoginResult to indicate an error</param>
        /// <returns>An ILoginResult with the outcome</returns>
        private async Task<ILoginResult> GenericLogin(OpenIddictRequest request,
            Func<Product, Task<(User?, ILoginResult?)>> authenticate)
        {
            var (product, productError) = await ValidateProduct(request.RedirectUri, request.ClientId);
            if (productError is not null || product?.ClientId is null)
            {
                _logger.LogWarning("{User} tried login with clientId {ClientId}: {ProductError}", request.Username,
                    request.ClientId, productError);
                return new ProductError(product, productError);
            }

            var (user, authError) = await authenticate(product);
            if (authError is not null || user is null)
            {
                _logger.LogWarning("{User} tried login to product {Product}: {AuthError}",
                    user?.ToString() ?? request.Username, product, authError);
                return authError!;
            }

            if (!await _productManager.HasUser(product, user))
            {
                _logger.LogWarning("{User} tried login to product {Product}: User is not assigned to product", user,
                    product);
                return new UnauthorizedError(user, product);
            }

            _logger.LogInformation("{User} successfully logged in", user);
            var principal = await CreatePrincipal(user, request.GetScopes(), product.ClientId);
            return new Success(principal);
        }

        /// <summary>
        /// Performs the Windows Authentication by calling <see cref="GenericLogin"/> and checking if the principal is registered.
        /// </summary>
        /// <param name="request">The OpenIddictRequest with the necessary parameters</param>
        /// <param name="principal">The current principal that should have an windows identity</param>
        /// <returns>An ILoginResult with the outcome</returns>
        public async Task<ILoginResult> WindowsLogin(OpenIddictRequest request, ClaimsPrincipal? principal) =>
            await GenericLogin(request, async (_) =>
            {
                var identityName = principal?.Identity?.Name;
                if (identityName is null)
                {
                    return (null, new MissingIdentity());
                }

                var user = await _userManager.LoadByWindowsIdentity(identityName);
                if (user is null)
                {
                    return (null, new AuthenticationError($"{identityName} is not registered"));
                }

                return (user, null);
            });

        /// <summary>
        /// Performs the form authentication by calling <see cref="GenericLogin">GenericLogin</see> and checking if provided username and password match an registered user.
        /// </summary>
        /// <param name="request">The OpenIddictRequest with the necessary parameters, including username and password</param>
        /// <returns>An ILoginResult with the outcome</returns>
        public async Task<ILoginResult> FormLogin(OpenIddictRequest request) =>
            await GenericLogin(request, async (product) =>
            {
                if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    return (null, new AuthenticationError("user and password required", product));
                }

                // oauth parameters are all valid -> try to log in 
                // check if user exists and password matches
                var user = await _userManager.Load(request.Username);
                if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
                {
                    return (null, new AuthenticationError("invalid credentials", product));
                }

                return (user, null);
            });

        /// <summary>
        /// Creates an ClaimsPrincipal with from given user, scope and clientId.
        /// Sets claims for the AccessToken and the IdentityToken
        /// </summary>
        /// <param name="user">The user from which the claims information is retrieved.</param>
        /// <param name="scopes">Indicate what information will end up in the ClaimsPrincipal.</param>
        /// <param name="clientId">will be used for the azp claim.</param>
        /// <returns>The ClaimsPrincipal with the set claims.</returns>
        /// <exception cref="Exception">If the given user is not suitable</exception>
        private async Task<ClaimsPrincipal> CreatePrincipal(User user, IEnumerable<string> scopes, string clientId)
        {
            user = await _userManager.LoadUserWithProducts(user.Id) ??
                   throw new Exception("Invalid user");

            ClaimsPrincipal principal = await _signInManager.CreateUserPrincipalAsync(user);
            ClaimsIdentity identity = principal.Identity as ClaimsIdentity ??
                                      throw new Exception("could not initialize identity");

            principal.SetScopes(scopes.Where(s => !s.Equals(CustomScopes.WindowsAuth)));

            principal.SetClaim(Claims.Subject, user.Id);

            foreach (var (type, value) in IdentityClaims(principal.GetScopes(), user))
            {
                identity.AddClaim(type, value, Destinations.IdentityToken);
            }

            identity.AddClaim(Claims.AuthorizedParty, clientId, Destinations.AccessToken);

            IEnumerable<string> audiences = user.Products.Select(p => p.ClientId).Where(id => id is not null)!;
            foreach (string aud in audiences)
            {
                identity.AddClaim(Claims.Audience, aud, Destinations.AccessToken);
            }

            return new ClaimsPrincipal(principal);
        }

        /// <summary>
        /// Creates the identity claims for specified scopes for a given user
        /// </summary>
        /// <param name="scopes">scopes to choose which claims should be returned</param>
        /// <param name="user">the user whose data will be used to provide the scope values</param>
        /// <returns>Dictionary with claim type to claim value</returns>
        public static Dictionary<string, string> IdentityClaims(ImmutableArray<string> scopes, User user)
        {
            var claims = new Dictionary<string, string>();
            claims.Add(Claims.Subject, user.Id);

            if (scopes.Contains(Scopes.Profile))
            {
                claims.Add(Claims.GivenName, user.FirstName);
                claims.Add(Claims.FamilyName, user.LastName);
                claims.Add(Claims.Nickname, user.UserName);
                if (user.Birthday is not null)
                    claims.Add(Claims.Birthdate, user.Birthday);
            }

            if (scopes.Contains(Scopes.Email))
            {
                claims.Add(Claims.Email, user.Email);
                claims.Add(Claims.EmailVerified, user.EmailConfirmed.ToString());
            }

            return claims;
        }

        /// <summary>
        /// Validates whether a product can be used for authentication with a redirectUri
        /// </summary>
        /// <param name="redirectUri">A redirect uri that should be registered with the product</param>
        /// <param name="clientId">The clientId of the product to validate</param>
        /// <returns>The validated Product and/or an error message</returns>
        private async Task<(Product? product, string? error)> ValidateProduct(string? redirectUri, string? clientId)
        {
            // check if product with given id exists
            if (string.IsNullOrWhiteSpace(clientId)) return (null, "invalid client_id");
            var product = await _productManager.FindByClientIdAsync(clientId);
            if (product is null) return (null, "invalid client_id");


            if (!await _productManager.HasConsentTypeAsync(product, ConsentTypes.Implicit))
            {
                return (product, "The specified client application is not correctly configured.");
            }

            // check if redirect uri is valid
            if (redirectUri is null || !await _productManager.ValidateRedirectUriAsync(product, redirectUri))
            {
                return (product, "invalid redirect_uri");
            }

            return (product, null);
        }
    }

    /// <summary>
    /// A possible result of a login request
    /// </summary>
    public interface ILoginResult { }

    /// <summary>
    /// Indicates that the requested Product is unsuitable for login
    /// </summary>
    /// <param name="Product">The unsuitable product if available</param>
    /// <param name="Message">A message describing why the product is unsuitable</param>
    public record ProductError (Product? Product, string? Message) : ILoginResult;

    /// <summary>
    /// Indicates that the authentication of a user for a product failed
    /// </summary>
    /// <param name="Message">The reason why authentication failed</param>
    /// <param name="Product">The product for which the the authentication was attempted</param>
    public record AuthenticationError (string? Message, Product? Product = null) : ILoginResult;

    /// <summary>
    /// Indicates that there is no current identity that can be used for windows authentication 
    /// </summary>
    public record MissingIdentity : ILoginResult;

    /// <summary>
    /// Indicates that a User is not authorized to use a product
    /// </summary>
    /// <param name="User">The unauthorized user</param>
    /// <param name="Product">The product the user is not authorized to use</param>
    public record UnauthorizedError (User User, Product Product) : ILoginResult;

    /// <summary>
    /// Indicates that the login was successful
    /// </summary>
    /// <param name="Principal">The principal with set claims for identity and access tokens</param>
    public record Success(ClaimsPrincipal Principal) : ILoginResult;
}