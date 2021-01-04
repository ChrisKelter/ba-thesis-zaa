using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthenticationService.Data.Manager;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = UserRole.Admin)]
    public class ProductController : Controller
    {
        private readonly ILogger<UserController> _logger;
        private readonly IProductManager _productManager;
        private readonly UserManager<User> _userManager;

        public ProductController(ILogger<UserController> logger, IProductManager productManager,
            UserManager<User> userManager)
        {
            _logger = logger;
            _productManager = productManager;
            _userManager = userManager;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(string id)
        {
            try
            {
                return await _productManager.Load(id);
            }

            catch (Exception ex)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<List<Product>> Get() => await _productManager.All();

        [HttpPost]
        public async Task<ActionResult<Product>> Post([FromBody] Product request)
        {
            var product = new AuthenticationService.Data.Model.Product()
            {
                Name = request.Name,
                RedirectUris = request.RedirectUris,
            };
            _logger.LogDebug("saving {Product}", product);
           return await _productManager.Save(product);
        }

        [HttpPost("addUser")]
        public async Task<ActionResult<Product>> AddUser(string productId, string userId)
        {
            try
            {
                var product = await _productManager.Load(productId);
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return NotFound($"User {userId}");
                }
                
                product.Users.Add(user);
                return await _productManager.Save(product);
            }
            catch (Exception e)
            {
                return NotFound($"product {productId}");
            }
        }
    }
}