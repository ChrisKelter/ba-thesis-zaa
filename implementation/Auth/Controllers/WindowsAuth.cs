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

namespace Auth.Controllers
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
        
        
    }
}