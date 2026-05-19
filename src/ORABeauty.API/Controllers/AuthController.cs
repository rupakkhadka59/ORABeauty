using Microsoft.AspNetCore.Mvc;
using ORABeauty.Core.DTOs.Auth;
using ORABeauty.Core.Interfaces;
using ORABeauty.Core.Entities;
using Microsoft.AspNetCore.Identity.Data;

namespace ORABeauty.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController: ControllerBase
    {
        private readonly IAuthService _auth;
         
        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var user = new User
            {
                FirstName= dto.FirstName,
                LastName= dto.LastName,
                Email= dto.Email,
                PasswordHash = dto.Password
            };
            var token = _auth.Register(user, dto.Password);

            return Ok(new AuthResponseDto
            {
                Token = token
            });
        }
        [HttpPost("login")]
        public IActionResult Login (LoginDto dto)
        {
            var token = _auth.Login(dto.Email, dto.Password);

            return Ok(new AuthResponseDto
            {
                Token = token
            });
        }
    }
    
           
        
    
}
