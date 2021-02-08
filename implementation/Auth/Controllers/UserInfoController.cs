using System.Threading.Tasks;
using Auth.DTO;
using Management.Data.Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Controllers
{
    [ApiController]
    [Route("userinfo")]
    public class UserInfoController : ControllerBase
    {
        private readonly UserManager _userManager;

        public UserInfoController(UserManager userManager)
        {
            _userManager = userManager;
        }
        
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<UserInfoResponse?>> Get()
        {
            var currentUser = (await _userManager.LoadCurrent())!;
            return new UserInfoResponse(currentUser);
        }

        [HttpPost]
        public async Task<ActionResult<UserInfoResponse>> Post()
        {
            return new BadRequestResult();
        }
    }
}