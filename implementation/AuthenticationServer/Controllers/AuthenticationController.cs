using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.IISIntegration;

namespace AuthenticationService.Controllers
{
    [ApiController]
    [Route("/api/[controller]/[action]")]
    public class AuthenticationController : Controller
    {
        [HttpGet]
        [Authorize]
        public ActionResult Authorized() => Ok("you are authorized");

        [HttpGet]
        [Authorize(Roles = UserRole.Admin)]
        public ActionResult Admin() => Ok("you are admin");

        [HttpGet]
        public ActionResult Info() => Ok(new Dictionary<string, object?>
            {
                {"isAuthenticated", User.Identity?.IsAuthenticated},
                {"name", User.Identity?.Name},
                {"claims", User.Claims.Select(claim => new KeyValuePair<string,string>(claim.Type, claim.Value)).ToList()},
                {"authenticationType", User.Identity?.AuthenticationType},
            }
        );
    }
}