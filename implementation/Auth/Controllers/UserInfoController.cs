using System.Collections.Immutable;
using System.Linq;
using System.Security;
using System.Security.Claims;
using System.Threading.Tasks;
using Auth.Manager;
using Management;
using Management.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using OpenIddict.Server.AspNetCore;

namespace Auth.Controllers
{
    [ApiController]
    public class UserInfoController : Controller
    {
        private readonly UserManager<User> _userManager;
        private AuthManager _authManager;

        public UserInfoController(UserManager<User> userManager, AuthManager authManager,
            SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _authManager = authManager;
        }

        [Authorize(AuthenticationSchemes = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)]
        [HttpGet("~/connect/userinfo")]
        [HttpPost("~/connect/userinfo")]
        public async Task<IActionResult> Userinfo()
        {
            var id = User.UserId()
                     ?? throw new SecurityException("not authenticated");

            var user = await _userManager.FindByIdAsync(id)
                       ?? throw new SecurityException("no longer enabled");

            var claimsIdentity = User.Identity as ClaimsIdentity
                                 ?? throw new SecurityException("invalid user identity");

            var scopes = claimsIdentity.Claims
                .Where(claim => claim.Type.Equals("oi_scp"))
                .Select(claim => claim.Value)
                .ToImmutableArray();

            var identityClaims = _authManager.IdentityClaims(scopes, user);

            var claimsJson = new JObject();
            foreach (var (key, value) in identityClaims)
            {
                claimsJson.Add(key, value);
            }
            return Ok(claimsJson.ToString());
        }
    }
}