using System;
using System.Threading.Tasks;
using AuthenticationService.Data.Manager;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.Extensions.Logging;

namespace WindowsAuth.Controllers
{
    [ApiController]
    public class WindowsAuth : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<WindowsAuth> _logger;
        private readonly ITokenManager _tokenManager;

        public WindowsAuth(UserManager<User> userManager, IProductRepository productRepository, ILogger<WindowsAuth> logger, ITokenManager tokenManager)
        {
            _userManager = userManager;
            _productRepository = productRepository;
            _logger = logger;
            _tokenManager = tokenManager;
        }
        
        [HttpGet("info")]
        [HttpPost("info")]
        [Authorize]
        public IActionResult Information()
        {
            if (HttpContext == null) return Ok($"no httpcontext");
            if (HttpContext.User.Identity == null) return Ok($"no identity");
            return Ok(HttpContext.User.Identity.Name ?? "no name");
        }
        

        [HttpPost("windowsAuth")]
        [Authorize]
        public async Task<IActionResult> CreateTokenForWindowsIdentity([FromQuery] string client_id)
        {
            var username = User?.Identity?.Name;
            if (username == null) return Unauthorized("username null");

            var split = username.Split('\\');
            var domain = split[0];
            var name = split[1];
            
            // TODO? assert domain is correct / store user with domain?

            _logger.LogInformation($"User from domain {domain} with name {name} authenticated with windows auth");
            
            var user = await _userManager.FindByNameAsync(name);
            if (user == null) return Unauthorized("user not registered");
            
            // check if product with given id exists
            var product = _productRepository.Load(client_id);
            if (product == null)
                return Unauthorized("invalid client_id");
            
            if (!_productRepository.HasUser(product, user))
            {
                _logger.LogWarning($"{user} tried to access unauthorized product");
                return Unauthorized("invalid product");
            }

            return Ok(await _tokenManager.GenerateTokenResponse(user, product));
        }
    }
}