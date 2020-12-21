using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Product = AuthenticationService.Controllers.DTO.Product;

namespace AuthenticationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly ILogger<UserController> _logger;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<User> _userManager;

        public ProductController(ILogger<UserController> logger, IProductRepository productRepository,
            UserManager<User> userManager)
        {
            _logger = logger;
            _productRepository = productRepository;
            _userManager = userManager;
        }

        [HttpGet("{id}")]
        [Authorize(Roles = UserRole.Admin)]
        public ActionResult<Product> Get(string id)
        {
            var loaded = _productRepository.Load(id);
            return loaded == null ? NotFound() : new Product(loaded);
        }

        [HttpGet]
        [Authorize(Roles = UserRole.Admin)]
        public ActionResult<List<Product>> Get() => _productRepository.All().Select(p => new Product(p)).ToList();

        [HttpPost]
        [Authorize(Roles = UserRole.Admin)]
        public ActionResult<Product> Post([FromBody] Product request)
        {
            var product = new AuthenticationService.Data.Model.Product()
            {
                Name = request.Name,
                RedirectUris = request.RedirectUris,
            };
            _logger.LogDebug("saving {Product}", product);
            var saved = _productRepository.Save(product);
            return new Product(saved);
        }

        [HttpPost("addUser")]
        [Authorize(Roles = UserRole.Admin)]
        public async Task<ActionResult<Product>> AddUser(string productId, string userId)
        {
            var product = _productRepository.Load(productId);
            if (product == null) return NotFound($"product {productId}");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound($"User {userId}");
            
            product.Users.Add(user);
            var saved = _productRepository.Save(product);
            return new Product(saved);
        }
    }
}