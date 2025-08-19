using Masters.Application.Interface;
using Masters.Domain.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Masters.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {

        private readonly IRoleService Service;
        //private readonly IMapper mapper;
        public RoleController(IRoleService Service)
        {
            this.Service = Service;
            //this.mapper = mapper;4
        }

        [HttpPost("AddRole")]
        public IActionResult AddRole(RolesDTO roles)
        {
            Service.AddRole(roles);
            return Ok(new { message = "Role added successfully" });
        }

        [HttpGet("GetRole/{id}")]
        public IActionResult GetRole(int id)
        {
            var role = Service.GetRoleById(id);
            if (role == null)
            {
                return NotFound();
            }


            return Ok(role);
        }

        [HttpPut("UpdateRole/{id}")]
        public IActionResult UpdateRole(int id, RolesDTO role)
        {
            if (id != role.RoleId)
            {
                return BadRequest("Role ID mismatch");
            }

            Service.UpdateRole(id, role);
            return Ok(new { message = "Role Updated successfully" });
        }

        [HttpDelete("DeleteRole/{id}")]
        public IActionResult DeleteRole(int id)
        {
            Service.DeleteRole(id);
            return Ok(new { message = "Role deleted successfully" });
        }

        [HttpGet("GetAllRoles")]
        public IActionResult GetAllRoles()
        {
            var roles = Service.GetAllRole();
            return Ok(roles);
        }

    }
}
