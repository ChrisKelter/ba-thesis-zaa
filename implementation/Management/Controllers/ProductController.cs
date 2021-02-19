using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Management.Controllers.DTO;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = UserRole.Admin)]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IProductManager _productManager;
        private readonly UserManager _userManager;

        public ProductController(ILogger<UserController> logger, IProductManager productManager,
            UserManager userManager)
        {
            _logger = logger;
            _productManager = productManager;
            _userManager = userManager;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(string id)
        {
            var product = await _productManager.Load(id);
            return product is not null ? product : NotFound();
        }

        [HttpGet]
        public async Task<List<ProductDTO>> Get() => (await _productManager.All()).Select(p => new ProductDTO(p)).ToList();

        [HttpGet("paged")]
        public async Task<ActionResult<PagingResponseDTO<ProductDTO>>> Get([FromQuery] PagingRequestDTO pagingRequest)
        {
            return new PagingResponseDTO<ProductDTO>()
            {
                count = String.IsNullOrEmpty(pagingRequest.Filter)
                    ? await _productManager.Count()
                    : await _productManager.Count(pagingRequest.Filter),
                elements = (await _productManager.LoadPaged(pagingRequest)).Select(p => new ProductDTO(p)).ToList()
            };
        }
        
        [HttpGet("users/{id}")]
        public async Task<ActionResult<List<UserDTO>>> GetUsersByProductId(string id)
        {
            var loaded = await _productManager.Load(id);
            if (loaded is null) return NotFound();

            return loaded.Users.Select(u => new UserDTO(u)).ToList();
        }


        [HttpPost]
        public async Task<ActionResult<ProductDTO>> Post([FromBody] ProductDTO request)
        {
            if (request.Name.Replace(" ", "").Length == 0)
            {
                return BadRequest("New Product should have a name");
            }
            
            var username = User.Identity?.Name;
            if (username is null) return BadRequest();
            var currentUser = await _userManager.Load(username);
            
            var product = new Product
            {
                Name = request.Name,
                RedirectUris = request.RedirectUris.Select(u => new Uri(u)).ToList(),
                UpdateObjectUser = currentUser,
                CreateObjectUser = currentUser,
                ClientID = Util.RandomString(20)
            };
            _logger.LogDebug("saved {Product}", product);

            var saved = await _productManager.Save(product);
            if (saved is null) return BadRequest();
           return new ProductDTO(saved);
        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDTO>> Put(string id, [FromBody] ProductDTO request)
        {
            var dbProduct = await _productManager.Load(id); 
            if (dbProduct is null) return NotFound($"Product {id}");

            var username = User.Identity?.Name;
            if (username is null) return BadRequest();
            var currentUser = await _userManager.Load(username);

            dbProduct.Name = request.Name;
            dbProduct.RedirectUris = request.RedirectUris.Select(u => new Uri(u)).ToList();
            dbProduct.UpdateObjectUser = currentUser;
            dbProduct.UpdateObjectDateTime = DateTime.Now;

            var saved = await _productManager.Save(dbProduct);
            if (saved is null) return BadRequest();
            
            return new ProductDTO(saved);
        }
        
        [HttpPut("users/{id}")]
        public async Task<ActionResult<ProductDTO>> AssignUsers(string id, [FromBody] List<string> userIds)
        {
            var dbProduct = await _productManager.Load(id);
            if (dbProduct is null) return NotFound();

            if (userIds.Count == 0)
            {
                dbProduct.Users.Clear();
            }

            else
            {
                HashSet<User> users = new();
                foreach (var userId in userIds)
                {
                    var dbUser = await _userManager.LoadById(userId);
                    if (dbUser is not null)
                    {
                        users.Add(dbUser);
                    }
                }

                dbProduct.Users = users;
            }

            var savedProduct =  await _productManager.Save(dbProduct);
            if (savedProduct is null)
            {
                return BadRequest(new IdentityError
                {
                    Code = "SaveError",
                    Description = $"Failed to update assigned products to user with id {id}"
                });
            }

            return new ProductDTO(savedProduct);
        }
        
        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var product = await _productManager.Load(id);
            if (product is null)
            {
                _logger.LogWarning($"Tried to delete non existing product {id}");
                return NotFound();
            }


            await _productManager.Remove(product);
            _logger.LogInformation($"deleted product {product}");
            return Ok();
        }
    }
}