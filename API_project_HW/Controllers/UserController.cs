using entitiy;
using Microsoft.AspNetCore.Mvc;
using service;
using System.IO;
using System.Text.Json;
using Zxcvbn;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_project_HW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IUserService userService;

        //The assignment asks to use AutoMapper for the mapping between entities and DTOs: receive IMapper in the constructor and call it here
        public UserController(IUserService userService)
        {
            this.userService = userService;
        }

        // GET: api/<UsersController>
        [HttpGet]
        public string Get()
        {
            return  "ef";
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            User user = userService.GetUserById(id);
            if (user == null) return NoContent();
            return Ok(user);
        }

        // POST api/<UsersController>
        [HttpPost]
        //The assignment asks controller actions to use DTOs (for example UserDto), not the entity User
        public IActionResult Post([FromBody] User user)
        {
            User added = userService.AddUser(user);
            if (added == null) return Ok("couldnt be added");
            return Ok(added);
        }

        // POST api/<UsersController>
        [HttpPost ("passwordCheck")]
        public IActionResult Post([FromBody] string password)
        {
            return Ok(userService.CheckPasswordStrength(password));
        }

        [HttpPost ("Login")]
        //The assignment asks controller actions to use DTOs (for example LoginUserDto), not the entity LoginUser
        public IActionResult Post([FromBody] LoginUser loginUser)
        {
            User user = userService.Login(loginUser);
            if(user== null) return NoContent();
            return Ok(user);
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] User userToUpdate)
        {
            bool suc= userService.UserUpdate(id, userToUpdate);
            if (suc) return NoContent();
            return BadRequest();
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
