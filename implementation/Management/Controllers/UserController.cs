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
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager _userManager;
        private readonly ProductManager _productManager;
        private readonly ILogger<UserController> _logger;

        public UserController(UserManager userManager, ProductManager productManager, ILogger<UserController> logger)
        {
            _userManager = userManager;
            _productManager = productManager;
            _logger = logger;
        }

        // GET: api/<UserController>
        [HttpGet]
        public async Task<List<UserDTO>> Get()
        {
            return (await _userManager.All()).Select(u => new UserDTO(u)).ToList();
        }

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
        
        [HttpGet("current")]
        public async Task<ActionResult<UserDTO>> GetCurrent()
        {
            var currentUser = await _userManager.LoadCurrentUser(User);
            if (currentUser is null) return NotFound();
            return new UserDTO(currentUser);
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> Get(string id)
        {
            var loaded = await _userManager.LoadById(id);
            return loaded is null ? NotFound() : new UserDTO(loaded);
        }

        [HttpGet("products/{id}")]
        public async Task<ActionResult<List<ProductDTO>>> GetProductsByUserId(string id)
        {
            var loaded = await _userManager.LoadById(id);
            return loaded is null ? 
                NotFound() : 
                (await _userManager.Products(loaded)).Select(p => new ProductDTO(p)).ToList();
        }

        // POST api/<UserController>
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
            if (createdUser is null)
            {
                return BadRequest(new IdentityError
                {
                    Code = "SaveError",
                    Description = $"Failed to save user with username {request.Username} into database"
                });
            }

            return Ok(UserDTO.Create(createdUser));
        }
        
        // PUT api/<UserController>/5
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
                return BadRequest(new IdentityError
                {
                    Code = "SaveError",
                    Description = $"Failed to update user with id {id}"
                });
            }

            return Ok(new UserDTO(result));
        }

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

            dbUser.Products = products;
            dbUser.UpdateObjectUser = currentUser;
            var savedUser =  await _userManager.Save(dbUser);
            if (savedUser is null)
            {
                return BadRequest(new IdentityError
                {
                    Code = "SaveError",
                    Description = $"Failed to update assigned products to user with id {id}"
                });
            }

            return new UserDTO(savedUser);
        }

        // DELETE api/<UserController>/5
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