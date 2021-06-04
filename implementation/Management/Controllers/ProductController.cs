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
    /// <summary>
    /// The <c>ProductController</c> class.
    /// Handles the REST API requests of the product. 
    /// </summary>
    /// <remarks>All Methods are running asynchronous.</remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly ProductManager _productManager;
        private readonly UserManager _userManager;

        /// <inheritdoc />
        public ProductController(ILogger<UserController> logger, ProductManager productManager,
            UserManager userManager)
        {
            _logger = logger;
            _productManager = productManager;
            _userManager = userManager;
        }

        /// <summary>
        /// Loads the product identified by the <paramref name="id"/>
        /// </summary>
        /// <param name="id">The id of the requested product</param>
        /// <returns>The requested product</returns>
        /// <response code="200">The requested Product will be returned.</response>
        /// <response code="404">No product with the given <paramref name="id"/> found</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> Get(string id)
        {
            var product = await _productManager.Load(id);
            return product is not null ? new ProductDTO(product) : NotFound();
        }

        /// <summary>
        /// Loads all products
        /// </summary>
        /// <returns>List of all products</returns>
        /// <response code="200">List of all products will be returned.</response>
        [HttpGet]
        public async Task<List<ProductDTO>> Get() => (await _productManager.All()).Select(p => new ProductDTO(p)).ToList();
        
        /// <summary>
        /// Loads a set of products in pagination manner in respect to <paramref name="pagingRequest"/>
        /// </summary>
        /// <param name="pagingRequest">Defines sort direction, sort attribute, number of elements and page number</param>
        /// <returns>List of users and the number of all available users in the respect of the filter</returns>
        /// <response code="200">List of products and the number of all available products in the respect of the filter will be returned.</response>
        [HttpGet("paged")]
        public async Task<ActionResult<PagingResponseDTO<ProductDTO>>> Get([FromQuery] PagingRequestDTO pagingRequest)
        {
            var paged = await _productManager.LoadPaged(pagingRequest);
            return new PagingResponseDTO<ProductDTO>
            {
                Count = String.IsNullOrEmpty(pagingRequest.Filter)
                    ? await _productManager.Count()
                    : await _productManager.Count(pagingRequest.Filter),
                Elements = paged.Select(p => new ProductDTO(p)).ToList()
            };
        }
        
        /// <summary>
        /// Loads all users that have the product assigned which is identified by the <paramref name="id"/>
        /// </summary>
        /// <param name="id">Id of the product</param>
        /// <returns>List of users</returns>
        /// <response code="200">List of users that have the product identified by the <paramref name="id"/> assigned will be returned.</response>
        /// <response code="404">No product with the requested <paramref name="id"/> found</response>
        [HttpGet("users/{id}")]
        public async Task<ActionResult<List<UserDTO>>> GetUsersByProductId(string id)
        {
            var loaded = await _productManager.Load(id);
            if (loaded is null) return NotFound();

            return loaded.Users.Select(u => new UserDTO(u)).ToList();
        }

        
        /// <summary>
        /// Created a new product. The ClientId of the product will be generated automatically.
        /// </summary>
        /// <param name="request">The new product to create</param>
        /// <returns>The new created product</returns>
        /// <response code="200">The product has successfully created and will be returned.</response>
        /// <response code="400">The <paramref name="request"/> does not contain a name of the product or it is not possible to load current authenticated user who performs action</response>
        /// <response code="500">Failed to create new product</response>
        [HttpPost]
        public async Task<ActionResult<ProductDTO>> Post([FromBody] ProductDTO request)
        {
            if (request.Name.Replace(" ", "").Length == 0)
            {
                return BadRequest("New Product should have a name");
            }  
            
            if (request.RedirectUris.Any(uri => string.IsNullOrEmpty(uri) || uri.Contains("http://")))
            {
                return BadRequest("Invalid Redirect Uri");
            }
            
            var currentUser = await _userManager.LoadCurrentUser(User);
            if (currentUser is null) return BadRequest(new IdentityError{Code = "Current User", Description = "Unable to load current user"});
            
            var product = new Product
            {
                DisplayName = request.Name,
                RedirectUriStrings  = request.RedirectUris,
                UpdateObjectUser = currentUser,
                CreateObjectUser = currentUser,
                ClientId = Guid.NewGuid().ToString()
            };
            _logger.LogDebug($"Created new product {product}");

            var saved = await _productManager.Save(product);
            if (saved is null) return StatusCode(500);
           return new ProductDTO(saved);
        }
        
        /// <summary>
        /// Updates a product.
        /// </summary>
        /// <param name="id">Id of the product to update.</param>
        /// <param name="request">The product to update</param>
        /// <returns></returns>
        /// <response code="200">The product has successfully updated and the updated product will be returned.</response>
        /// <response code="404">No product with the <paramref name="id"/> found.</response>
        /// <response code="400">Unable to load current authenticated user who performs action</response>
        /// <response code="500">Failed to create new user</response>
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDTO>> Put(string id, [FromBody] ProductDTO request)
        {
            var dbProduct = await _productManager.Load(id); 
            if (dbProduct is null) return NotFound($"Product {id}");

            var currentUser = await _userManager.LoadCurrentUser(User);
            if (currentUser is null) return BadRequest(new IdentityError{Code = "Current User", Description = "Unable to load current user"});
            
            if (request.RedirectUris.Any(uri => string.IsNullOrEmpty(uri) || uri.Contains("http://")))
            {
                return BadRequest("Invalid Redirect Uri");
            }

            dbProduct.DisplayName = request.Name;
            dbProduct.RedirectUriStrings = request.RedirectUris;
            dbProduct.UpdateObjectUser = currentUser;

            var saved = await _productManager.Save(dbProduct);
            if (saved is null) return StatusCode(500);
            
            return new ProductDTO(saved);
        }
        
        /// <summary>
        /// Removes all users that have been assigned to the product identified <paramref name="id"/> and assigned the
        /// users identified by <paramref name="userIds"/> to the product identified by <paramref name="id"/>.
        /// </summary>
        /// <param name="id">Id the product that will be assigned to the users</param>
        /// <param name="userIds">Ids of the users</param>
        /// <returns>The updated product.</returns>
        /// <response code="200">The users have successfully assigned and the updated product will returned.</response>
        /// <response code="404">Product with <paramref name="id"/> not found.</response>
        /// <response code="400">Unable to load current authenticated user who performs action</response>
        /// <response code="500">Failed to create new user</response>
        [HttpPut("users/{id}")]
        public async Task<ActionResult<ProductDTO>> AssignUsers(string id, [FromBody] List<string> userIds)
        {
            var dbProduct = await _productManager.Load(id);
            if (dbProduct is null) return NotFound();
            
            var currentUser = await _userManager.LoadCurrentUser(User);
            if (currentUser is null) return BadRequest(new IdentityError{Code = "Current User", Description = "Unable to load current user"});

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
                        dbUser.UpdateObjectDateTime = DateTime.Now;
                        dbUser.UpdateObjectUser = currentUser;
                        users.Add(dbUser);
                    }
                }

                dbProduct.Users = users;
                dbProduct.UpdateObjectUser = currentUser;
            }

            var savedProduct =  await _productManager.Save(dbProduct);
            if (savedProduct is null) return StatusCode(500);

            return new ProductDTO(savedProduct);
        }
        
        /// <summary>
        /// Deletes the product identified by <paramref name="id"/>
        /// </summary>
        /// <param name="id">Id of the product to remove</param>
        /// <response code="200">Product successfully removed.</response>
        /// <response code="404">Product with <paramref name="id"/> not found</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var product = await _productManager.Load(id);
            if (product is null)
            {
                _logger.LogWarning("Tried to delete non existing product {Id}",id);
                return NotFound();
            }


            await _productManager.Remove(product);
            _logger.LogInformation($"deleted product {product}");
            return Ok();
        }
    }
}