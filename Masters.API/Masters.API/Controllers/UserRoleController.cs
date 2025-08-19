using Masters.Application.Interface;
using Masters.Domain.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Masters.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {

        private readonly IUserRoleService service;

        public UserRoleController(IUserRoleService service)
        {
            this.service = service;
            //this.mapper = mapper;
        }

        [HttpPost("AddUserRole")]
        public IActionResult AddUserRole(UserRolesDTO user)
        {
            service.AddUserRole(user);
            return Ok(new { message = "User Role added successfully" });
        }


        [HttpGet("GetUserRole/{id}")]
        public IActionResult GetUser(int id)
        {
            var user = service.GetUserRoleById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("UpdateUserRole/{id}")]
        public IActionResult UpdateUser(int id, UserRolesDTO user)
        {
            service.UpdateUserRole(id, user);
            return Ok(new { message = "User Role updated successfully" });
        }

        [HttpDelete("DelUserRole/{id}")]
        public IActionResult DeleteUser(int id)
        {
            service.DeleteUserRole(id);
            return Ok(new { message = "User Role deleted successfully" });
        }

        [HttpGet("FetchUserRoles")]
        public IActionResult FetchUsers()
        {
            var users = service.GetAllUserRoles();
            return Ok(users);
        }

    }
}
