using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using Auth.DTO;
using Management.Data.Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Identity;

namespace Auth.Controllers
{
    [ApiController]
    [Route("auth")]
    [Authorize]
    public class UserInfoController
    {
        private readonly UserManager _userManager;

        public UserInfoController(UserManager userManager)
        {
            _userManager = userManager;
        }
        
        [HttpGet]
        public async Task<ActionResult<UserInfoResponse>> Get()
        {
            var currentUser = await _userManager.GetUserAsync(ClaimsPrincipal.Current);
            return new UserInfoResponse(currentUser);
        }
    }
}