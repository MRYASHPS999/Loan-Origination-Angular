using Masters.Application.Interface;
using Masters.Domain.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Masters.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {

        private readonly IJwtAuthService loginService;

        public LoginController(IJwtAuthService loginService)
        {
            this.loginService = loginService;
            //this.mapper = mapper;
        }


        //[HttpPost]
        //[Route("Login")]
        //public IActionResult UserLogin([FromBody] LoginDTO loginDto)
        //{
        //    var result = loginService.AuthenticateUser(loginDto);

        //    if (result == null)
        //        return Unauthorized(new { message = "Invalid username/email or password" });

        //    // Only include necessary fields
        //    var resultdata = new LoginAuthDTO
        //    {
        //        //UserId = result.UserId,
        //        Username = result.Username,
        //        //Email = result.Email,
        //        Token = result.Token
        //    };

        //    return Ok(new
        //    {
        //        message = "Login successful",
        //        result = resultdata
        //    });
        //}


        [HttpPost]
        [Route("Login")]
        public IActionResult UserLogin([FromBody] LoginDTO loginDto)
        {
            var result = loginService.AuthenticateUser(loginDto);

            if (result == null)
                return Unauthorized(new { message = "Invalid username/email or password" });

            return Ok(new
            {
                message = "Login successful",
                token = result.Token,
                username = result.Username,
                //role = result.Role,  
                userId = result.UserId
            });
        }



    }
}
