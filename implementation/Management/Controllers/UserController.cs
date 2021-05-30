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
    /// The <c>UserController</c> class.
    /// Handles the REST API requests of the user. 
    /// </summary>
    /// <remarks>All Methods are running asynchronous.</remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager _userManager;
        private readonly ProductManager _productManager;
        private readonly ILogger<UserController> _logger;


        /// <inheritdoc />
        public UserController(UserManager userManager, ProductManager productManager, ILogger<UserController> logger)
        {
            _userManager = userManager;
            _productManager = productManager;
            _logger = logger;
        }
        
        /// <summary>
        /// Loads all users
        /// </summary>
        /// <returns>The List of all users</returns>
        /// <response code="200">List of all users will be returned.</response>
        [HttpGet]
        public async Task<List<UserDTO>> Get()
        {
            return (await _userManager.All()).Select(u => new UserDTO(u)).ToList();
        }

        /// <summary>
        /// Loads a set of users in pagination manner in respect to <paramref name="pagingRequest"/>
        /// </summary>
        /// <param name="pagingRequest">Defines sort direction, sort attribute, number of elements and page number.</param>
        /// <returns>List of users and the number of all available users in the respect of the filter.</returns>
        /// <response code="200">Returns a list of users and the number of all available users in the respect of the filter.</response>
        [HttpGet("paged")]
        public async Task<ActionResult<PagingResponseDTO<UserDTO>>> Get([FromQuery] PagingRequestDTO pagingRequest)
        {
            return new PagingResponseDTO<UserDTO>()
            {
                Count = String.IsNullOrEmpty(pagingRequest.Filter)
                    ? await _userManager.Count()
                    : await _userManager.Count(pagingRequest.Filter),
                Elements = (await _userManager.LoadPaged(pagingRequest)).Select(u => new UserDTO(u)).ToList()
            };
        }
      
        /// <summary>
        /// Loads a user identified by its id.
        /// </summary>
        /// <param name="id">Id of user to load.</param>
        /// <returns>The user or NotFound if no user exists by the <paramref name="id"/>.</returns>
        /// <response code="200">The requested user.</response>
        /// <response code="404">No user with <paramref name="id"/> found.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> Get(string id)
        {
            var loaded = await _userManager.LoadById(id);
            return loaded is null ? NotFound() : new UserDTO(loaded);
        }

        /// <summary>
        /// Loads products by the <paramref name="id"/> of a user.
        /// </summary>
        /// <param name="id">Id of the user</param>
        /// <returns>List of products or NotFound if the user no user exists by the <paramref name="id"/></returns>
        /// <response code="200">List of products will be returned.</response>
        /// <response code="404">User with the <paramref name="id"/> not found.</response>
        [HttpGet("products/{id}")]
        public async Task<ActionResult<List<ProductDTO>>> GetProductsByUserId(string id)
        {
            var loaded = await _userManager.LoadById(id);
            return loaded is null ? 
                NotFound() : 
                (await _userManager.Products(loaded)).Select(p => new ProductDTO(p)).ToList();
        }

        /// <summary>
        /// Creates a new user. If the password is set, the new user will be created with that password.
        /// Otherwise the user will be created without a password.
        /// </summary>
        /// <param name="request">The new users</param>
        /// <returns>The new user or BadRequest if the user already exists or the storing of the user fails.</returns>
        /// <response code="200">The new user has successfully be created and will be returned.</response>
        /// <response code="404">A user with the same username already exists.</response>
        /// <response code="400">Unable to load current authenticated user who performs action.</response>
        /// <response code="500">Failed to create new user.</response>
        [HttpPost]
        public async Task<ActionResult<UserDTO>> Post([FromBody] UserDTO request)
        {
            bool existing = await _userManager.Exists(request.Username);
            if (existing)
            {
                return BadRequest(new IdentityError
                    {Code = "UserExists", Description = $"User with username {request.Username} already exits"});
            }

            var currentUser = await _userManager.LoadCurrentUser(User);
            if (currentUser is null) return BadRequest(new IdentityError{Code = "Current User", Description = "Unable to load current user"});
            
            var createUser = new User()
            {
                UserName = request.Username,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                CreateObjectUser = currentUser,
                UpdateObjectUser = currentUser
            };

            User? createdUser = await _userManager.Save(createUser, request.Password);
            if (createdUser is null) return StatusCode(500);

            return Ok(UserDTO.Create(createdUser));
        }
        
        /// <summary>
        /// Updates a user by the <paramref name="id"/>. If the password is set of the <paramref name="request"/> user
        /// the password will be updated.
        /// </summary>
        /// <param name="id">Id of the user to update</param>
        /// <param name="request">The user to update</param>
        /// <returns></returns>
        /// <response code="200">The user has successfully be updated and will be returned.</response>
        /// <response code="404">The user with the <paramref name="id"/> could not be found.</response>
        /// <response code="400">Unable to load current authenticated user who performs action.</response>
        /// <response code="500">Failed to save the user.</response>
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDTO>> Put(string id, [FromBody] UserDTO request)
        {
            var dbUser = await _userManager.LoadById(id);
            if (dbUser is null) return NotFound();
            
            var currentUser = await _userManager.LoadCurrentUser(User);
            if (currentUser is null) return BadRequest(new IdentityError{Code = "Current User", Description = "Unable to load current user"});
            
            bool existing = await _userManager.Exists(request.Username);
            if (existing && request.Username != dbUser.UserName)
            {
                return BadRequest(new IdentityError
                    {Code = "UserExists", Description = $"User with username {request.Username} already exits"});
            }

            dbUser.UserName = request.Username;
            dbUser.Email = request.Email;
            dbUser.FirstName = request.FirstName;
            dbUser.LastName = request.LastName;
            dbUser.UpdateObjectUser = currentUser;

            var result = await _userManager.Save(dbUser, request.Password);
            if (result is null)
            {
                return StatusCode(500);
            }

            return Ok(new UserDTO(result));
        }

        /// <summary>
        /// Removes all previously assigned products of the user identified by <paramref name="id"/> and
        /// assigns the list of products identified by <paramref name="productIds"/> to the user identified by <paramref name="id"/>.
        /// </summary>
        /// <param name="id">Id of the user.</param>
        /// <param name="productIds">List of the ids of the products.</param>
        /// <returns>User with assigned products.</returns>
        /// <response code="200">The products haven been successfully assigned to the user and the updated user will be returned.</response>
        /// <response code="404">The user with the <paramref name="id"/> could not be found.</response>
        /// <response code="400">Unable to load current authenticated user who performs action.</response>
        /// <response code="500">Failed to save the user.</response>
        [HttpPut("products/{id}")]
        public async Task<ActionResult<UserDTO>> AssignProducts(string id, [FromBody] List<string> productIds)
        {
            var dbUser = await _userManager.LoadUserWithProducts(id);
            if (dbUser is null) return NotFound();
            
            var currentUser = await _userManager.LoadCurrentUser(User);
            if (currentUser is null) return BadRequest(new IdentityError{Code = "Current User", Description = "Unable to load current user"});

            if (productIds.Count == 0)
            {
                return UserDTO.Create(await _userManager.RemoveProducts(dbUser));
            }
            
            HashSet<Product> products = new();
            foreach (var productId in productIds)
            {
                var dbProduct = await _productManager.Load(productId);
                if (dbProduct is not null)
                {
                    dbProduct.UpdateObjectUser = currentUser;
                    dbProduct.UpdateObjectDateTime = DateTime.Now;
                    products.Add(dbProduct);
                }
            }

            dbUser.Products = products; // overriding previous set of products
            dbUser.UpdateObjectUser = currentUser;
            var savedUser =  await _userManager.Save(dbUser);
            if (savedUser is null) return StatusCode(500);

            return new UserDTO(savedUser);
        }
        
        /// <summary>
        /// Deletes the user identified by <paramref name="id"/>.
        /// </summary>
        /// <param name="id">Id of the user to remove.</param>
        /// <response code="200">User successfully removed.</response>
        /// <response code="404">User with <paramref name="id"/> not found.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
            {
                _logger.LogWarning($"Failed to delete user with id {id}");
                return NotFound();
            }

            await _userManager.Remove(user);
            return Ok();
        }
    }
}