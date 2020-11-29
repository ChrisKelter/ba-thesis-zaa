using System.Collections.Generic;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Service;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/<UserController>
        [HttpGet]
        public ActionResult<IEnumerable<User>> Get()
        {
            return _userService.All();
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            var loaded = _userService.Load(id);
            return loaded == null ? NotFound() : loaded;
        }

        // POST api/<UserController>
        [HttpPost]
        public ActionResult<User> Post([FromBody] User createUser)
        {
            if (!_userService.Validate(createUser))
                return BadRequest();

            var user = new User(createUser.FirstName, createUser.LastName);
            
            return _userService.Save(user);
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public ActionResult<User> Put(int id, [FromBody] User updateUser)
        {
            if (!_userService.Validate(updateUser)) 
                return BadRequest();

            var user = _userService.Load(id);
            if (user == null) return NotFound();

            user.FirstName = updateUser.FirstName;
            user.LastName = updateUser.LastName;

            return _userService.Save(user);
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = _userService.Load(id);
            if (user == null) 
                return NotFound();
            
            _userService.Remove(user);
            return Ok();
        }
    }
}