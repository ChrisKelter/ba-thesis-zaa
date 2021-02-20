using System.Collections.Generic;
using System.Linq;
using Management.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Management.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AuthInfoController : Controller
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
                {"authenticationType", User.Identity?.AuthenticationType},
                {"claims", User.Claims.Select(claim => new KeyValuePair<string,string>(claim.Type, claim.Value)).ToList()},
            }
        );
    }
}