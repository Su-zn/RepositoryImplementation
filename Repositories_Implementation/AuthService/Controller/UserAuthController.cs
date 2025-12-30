using AuthService.Model;
using AuthService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthController : ControllerBase
    {
        private readonly IUserServices _UserServices;
        public UserAuthController(IUserServices services)
        {
            _UserServices = services;

        }

        [HttpGet("Login")]
        public async Task<IActionResult>Login([FromBody]LoginUserDto dto)
        {
            var Result = await _UserServices.LoginUser(dto);
            if (Result is null)
            {
                return Unauthorized(new { message="Invalid email or password"});
            }

            return Ok(Result);
        }

        [HttpPost("Register")]
        public async Task<IActionResult>Register(RegisterUserDto dto)
        {
            var result = await _UserServices.RegisterUser(dto);
            return Ok(result);
        }
    }
}
