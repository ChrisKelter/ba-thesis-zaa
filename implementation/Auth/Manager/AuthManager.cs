using System;
using System.Collections.Generic;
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
    public class AuthManager
    {
        private readonly ILogger<AuthManager> _logger;
        private readonly ProductManager _productManager;
        private readonly UserManager _userManager;
        private readonly SignInManager<User> _signInManager;

        public AuthManager(ILogger<AuthManager> logger, ProductManager productManager, UserManager userManager,
            SignInManager<User> signInManager)
        {
            _logger = logger;
            _productManager = productManager;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        
        private async Task<ILoginResult> GenericLogin(OpenIddictRequest request,
            Func<Product, Task<(User?, ILoginResult?)>> authenticate)
        {
            var (product, productError) = await ValidateProduct(request.RedirectUri, request.ClientId);
            if (productError is not null || product?.ClientId is null)
            {
                _logger.LogWarning("{User} tried login with clientId {ClientId}: {ProductError}",request.Username, request.ClientId, productError);
                return new ProductError(product, productError);
            }

            var (user, authError) = await authenticate(product);
            if (authError is not null || user is null)
            {
                _logger.LogWarning("{User} tried login to product {Product}: {AuthError}",user?.ToString()??request.Username, product, authError);
                return authError!;
            }

            if (!_productManager.HasUser(product, user).Result)
            {
                _logger.LogWarning("{User} tried login to product {Product}: User is not assigned to product",user, product);
                return new UnauthorizedError(user, product);
            }
            
            _logger.LogInformation("{User} successfully logged in", user);
            return await CreatePrincipal(user, request.GetScopes(), product.ClientId);
        }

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

        public async Task<ILoginResult> FormLogin(OpenIddictRequest request) =>
            await GenericLogin(request, async (product) =>
            {
                if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    return (null, new AuthenticationError("user and password required", product));
                    // View("Login", new LoginViewModel(request, product, "user and password required"));
                }

                // oauth parameters are all valid -> try to log in 
                //check if user exists and password matches
                var user = await _userManager.Load(request.Username);
                if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
                {
                    return (null, new AuthenticationError("invalid credentials", product));
                    // _logger.LogWarning("{User} tried to log in with invalid credentials", request.Username);
                    // return View("Login", new LoginViewModel(request, product, "invalid credentials"));
                }

                return (user, null);
                // check if user is allowed to use product and generate challenge
            });

        private async Task<ILoginResult> CreatePrincipal(User user, IEnumerable<string> scopes, string clientId)
        {
            user = await _userManager.LoadUserWithProducts(user.Id) ??
                   throw new Exception("Invalid user");

            ClaimsPrincipal principal = await _signInManager.CreateUserPrincipalAsync(user);
            ClaimsIdentity identity = principal.Identity as ClaimsIdentity ??
                                      throw new Exception("could not initialize identity");
            
            principal.SetScopes(scopes.Where(s => !s.Equals(CustomScopes.WindowsAuth)));

            principal.SetClaim(Claims.Subject, user.Id);

            if (principal.HasScope(Scopes.Profile))
            {
                identity.AddClaim(Claims.GivenName, user.FirstName, Destinations.IdentityToken);
                identity.AddClaim(Claims.FamilyName, user.LastName, Destinations.IdentityToken);
                identity.AddClaim(Claims.Nickname, user.UserName, Destinations.IdentityToken);
                if (user.Birthday is not null)
                    identity.AddClaim(Claims.Birthdate, user.Birthday, Destinations.IdentityToken);
                // identity.AddClaim(Claims.Picture, dbUser.Picture, Destinations.IdentityToken); TODO? add profile picture to user
            }

            if (principal.HasScope(Scopes.Email))
            {
                identity.AddClaim(Claims.Email, user.Email, Destinations.IdentityToken);
                identity.AddClaim(Claims.EmailVerified, user.EmailConfirmed.ToString(), Destinations.IdentityToken);
            }

            identity.AddClaim(Claims.AuthorizedParty, clientId, Destinations.AccessToken);
            var azp = new Claim(Claims.AuthorizedParty, clientId);
            azp.SetDestinations(Destinations.AccessToken);

            // principal.SetClaim(azp);

            IEnumerable<string> audiences = user.Products.Select(p => p.ClientId).Where(id => id is not null)!;
            principal.SetAudiences(audiences);


            // foreach (var claim in principal.Claims.Where(c => c.Type is OpenIddictConstants.Claims.Audience or OpenIddictConstants.Claims.AuthorizedParty))
            // {
            //     claim.GetDestinations();
            //     claim.SetDestinations(OpenIddictConstants.Destinations.AccessToken);
            //     claim.GetDestinations();
            // }

            var claimsPrincipal = new ClaimsPrincipal(principal);

            return new Success(claimsPrincipal);
            // return SignIn(claimsPrincipal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }


        private async Task<(Product? product, string? error)> ValidateProduct(string? redirectUri, string? clientId)
        {
            // check if product with given id exists
            if (string.IsNullOrWhiteSpace(clientId)) return (null, "invalid client_id");
            var product = await _productManager.FindByClientIdAsync(clientId);
            if (product is null) return (null, "invalid client_id");


            if (!await _productManager.HasConsentTypeAsync(product, ConsentTypes.Implicit))
            {
                return (product, "The specified client application is not correctly configured.");
                // Forbid(
                //     authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                //     properties: new AuthenticationProperties(new Dictionary<string, string?>
                //     {
                //         [OpenIddictServerAspNetCoreConstants.Properties.Error] = OpenIddictConstants.Errors.ServerError,
                //         [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                //             "The specified client application is not correctly configured."
                //     }));
            }

            // check if redirect uri is valid

            if (redirectUri is null || !await _productManager.ValidateRedirectUriAsync(product, redirectUri))
            {
                return (product, "invalid redirect_uri");
            }

            return (product, null);
        }
    }
    public interface ILoginResult {}

    public record ProductError (Product? Product, string? Message) : ILoginResult;

    public record AuthenticationError (string? Message, Product? Product = null) : ILoginResult;

    public record MissingIdentity : ILoginResult;

    public record UnauthorizedError (User User, Product Product) : ILoginResult;

    public record Success(ClaimsPrincipal Principal) : ILoginResult;

}