using System;
using AuthenticationService.Controllers.DTO;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class AuthenticationController : Controller
    {
        [HttpPost]
        public ActionResult Login([FromBody] LoginRequest request)
        {
            return Ok($"Hello {request.Username} your password is {request.Password}");
        }
    }
}