using authentication_service.Data.Model;
using authentication_service.Data.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace authentication_service.Controllers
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
        public IEnumerable<User> Get()
        {
            return _userService.All();
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public User Get(int id)
        {
            return _userService.Load(id);
        }

        // POST api/<UserController>
        [HttpPost]
        public User Post([FromBody] User createUser)
        {
            if (createUser != null && _userService.Validate(createUser))
            {
                var user = new User()
                {
                    FirstName = createUser.FirstName,
                    LastName = createUser.LastName
                };
                return _userService.Save(user);
            }

            return null;
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public User Put(int id, [FromBody] User updateUser)
        {
            User user = _userService.Load(id);
            if(user != null && updateUser != null && _userService.Validate(updateUser))
            {
                user.FirstName = updateUser.FirstName;
                user.LastName = updateUser.LastName;
                return _userService.Save(user);
            }

            return null;
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            User user = _userService.Load(id);
            _userService.Remove(user);
        }
    }
}
