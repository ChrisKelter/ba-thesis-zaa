using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AuthenticationService.Controllers.DTO;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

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
                {"claims", User.Claims.ToDictionary(c => c.Type, c => c.Value)},
                {"authenticationType", User.Identity?.AuthenticationType},
            }
        );
    }
}