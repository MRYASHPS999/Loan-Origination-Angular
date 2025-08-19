using Masters.Application.Interface;
using Masters.Domain.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Masters.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
            this.userService = userService;
            //this.mapper = mapper;
        }

        [HttpPost("AddUser")]
        public IActionResult AddUser(UsersDTO user)
        {
            userService.AddUser(user);
            return Ok(new { message = "User added successfully" });
        }


        [HttpGet("GetUser/{id}")]
        public IActionResult GetUser(int id)
        {
            var user = userService.GetUserById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("UpdateUser/{id}")]
        public IActionResult UpdateUser(int id, UsersDTO user)
        {
            userService.UpdateUser(id, user);
            return Ok(new { message = "User updated successfully" });
        }

        [HttpDelete("DelUser/{id}")]
        public IActionResult DeleteUser(int id)
        {
            userService.DeleteUser(id);
            return Ok(new { message = "User deleted successfully" });
        }

        [HttpGet("FetchUsers")]
        public IActionResult FetchUsers()
        {
            var users = userService.GetAllUsers();
            return Ok(users);
        }


    }
}
