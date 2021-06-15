using System.Threading.Tasks;
using Auth.Manager;
using Management;
using Management.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace Auth.Controllers
{
    /// <summary>
    /// Implements the Userinfo endpoint
    /// <a href="https://openid.net/specs/openid-connect-core-1_0.html#UserInfo">OpenID Connect UserInfo Spec</a>
    /// </summary>
    [ApiController]
    public class UserInfoController : Controller
    {
        private readonly UserManager<User> _userManager;

        /// <inheritdoc />
        public UserInfoController(UserManager<User> userManager) => _userManager = userManager;

        /// <summary>
        /// Returns the identity claims for a user
        /// The access token must be in authorisation header as bearer
        /// </summary>
        /// <returns>json object with claim type to claim value</returns>
        [Authorize(AuthenticationSchemes = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)]
        [HttpGet("~/connect/userinfo")]
        [HttpPost("~/connect/userinfo")]
        public async Task<IActionResult> UserInfo()
        {
            var id = User.UserId();
            if (id is null) return Unauthorized("user_id not available");

            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return Unauthorized("no longer an active user");

            var scopes = User.GetScopes();
            var identityClaims = AuthManager.IdentityClaims(scopes, user);
            return Ok(identityClaims);
        }
    }
}