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
    public class ProductController : Controller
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
        public async Task<List<Product>> Get() => await _productManager.All();

        [HttpGet("paged")]
        public async Task<ActionResult<List<Product>>> Get([FromQuery] PagingDTO paging) =>
            await _productManager.LoadPaged(paging);

        [HttpGet("count")]
        public async Task<ActionResult<int>> Count([FromQuery] string? filter)
        {
            if (filter is null)
            {
                return await _productManager.Count();
            }

            return await _productManager.Count(filter);
        }

        [HttpPost]
        public async Task<ActionResult<ProductDTO>> Post([FromBody] ProductDTO request)
        {
            if (request.Name.Replace(" ", "").Length == 0)
            {
                return BadRequest("New Product should have a name");
            }

            var currentUser = await _userManager.LoadCurrent();
            
            var product = new Product
            {
                Name = request.Name,
                RedirectUris = request.RedirectUris.Select(u => new Uri(u)).ToList(),
                UpdateObjectUser = currentUser,
                CreateObjectUser = currentUser,
                ClientID = Util.RandomString(20)
            };
            _logger.LogDebug("saved {Product}", product);
           return new ProductDTO(await _productManager.Save(product));
        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDTO>> Put(string id, [FromBody] ProductDTO request)
        {
            var dbProduct = await _productManager.Load(id); 
            if (dbProduct is null) return NotFound($"Product {id}");

            var currentUser = await _userManager.LoadCurrent();
            
            dbProduct.Name = request.Name;
            dbProduct.RedirectUris = request.RedirectUris.Select(u => new Uri(u)).ToList();
            dbProduct.UpdateObjectUser = currentUser;
            dbProduct.UpdateObjectDateTime = DateTime.Now;
            return new ProductDTO(await _productManager.Save(dbProduct));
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