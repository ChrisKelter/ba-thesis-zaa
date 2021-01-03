using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthenticationService.Controllers.DTO;
using AuthenticationService.Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using User = AuthenticationService.Controllers.DTO.User;

namespace AuthenticationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = UserRole.Admin)]
    public class UserController : ControllerBase
    {
        private readonly UserManager<Data.Model.User> _userManager;
        private readonly RoleManager<UserRole> _roleManager;
        private readonly ILogger<UserController> _logger;

        public UserController(UserManager<Data.Model.User> userManager,
            RoleManager<UserRole> roleManager, ILogger<UserController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        // GET: api/<UserController>
        [HttpGet]
        public async Task<List<User>> Get()
        {
            return (await _userManager.Users.ToListAsync()).Select(async u =>
                    new User(u, await _userManager.GetRolesAsync(u)))
                .Select(t => t.Result)
                .ToList();
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(string id)
        {
            var loaded = await _userManager.FindByIdAsync(id);
            return loaded is null ? NotFound() : new User(loaded, await _userManager.GetRolesAsync(loaded));
        }

        // POST api/<UserController>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] UserEditRequest request)
        {
            var existing = await _userManager.FindByNameAsync(request.UserName);
            if (existing is not null)
            {
                _logger.LogInformation($"tried to register existing user {request.UserName}");
                return BadRequest(new IdentityError {Code = "UserExists", Description = "user already exists"});
            }

            var createUser = new Data.Model.User
            {
                UserName = request.UserName,
                Email = request.Email
            };

            var result = await (request.Password is null
                ? _userManager.CreateAsync(createUser)
                : _userManager.CreateAsync(createUser, request.Password));

            if (!result.Succeeded)
            {
                _logger.LogWarning($"user creation failed {string.Join(',', result.Errors.Select(e => e.Code))}");
                return BadRequest(result.Errors);
            }

            foreach (var roleName in request.Roles)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                    await _roleManager.CreateAsync(new UserRole {Name = roleName});

                var userRole = await _roleManager.FindByNameAsync(roleName);

                if (userRole is not null)
                {
                    await _userManager.AddToRoleAsync(createUser, userRole.Name);
                }
                else
                    _logger.LogWarning($"could not add role {roleName} to user {request.UserName}");
            }

            var created = await _userManager.FindByNameAsync(createUser.UserName);
            _logger.LogInformation($"successfully created user {created}");
            return Ok(created);
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> Put(string id, [FromBody] UserEditRequest request)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();


            user.UserName = request.UserName;
            user.Email = request.Email;
            user.UpdateDate = DateTime.Now;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _logger.LogWarning($"could not update user {user}: {result.Errors}");
                return Problem();
            }

            _logger.LogInformation($"updated user {user}");
            return Ok();
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
            {
                _logger.LogWarning($"Tried to delete non existing user {id}");
                return NotFound();
            }


            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                _logger.LogWarning($"could not delete user {user}: {result.Errors}");
                return Problem();
            }

            _logger.LogInformation($"deleted user {user}");
            return Ok();
        }
    }
}