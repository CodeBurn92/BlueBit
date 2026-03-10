using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BlueBit.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BlueBit.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        public readonly IConfiguration Configuration_;
        public LoginController(IConfiguration Configuration)
        {
            Configuration_ = Configuration;
        }
        [AllowAnonymous]
        [HttpPost("LoginPanel")]
        public async Task<IActionResult> LoginPanel(LoginModel Login)
        {
            if (Login.UserName == "Admin" && Login.Password == "Admin")
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name,Login.UserName),
                    new Claim(ClaimTypes.Role,"Admin")
                };
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration_["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                    issuer: Configuration_["Jwt:Issuer"],
                    audience: Configuration_["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds
                    );
                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token)
                });
            }
            return Unauthorized();  
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetEmpData")]
        public async Task<IActionResult> GetEmployeeDetails()
        {
            return Ok(new
            {
                data = true,
            });
        }

        [HttpGet("GetEmpData1")]
        public async Task<IActionResult> GetEmployeeDetail()
        {
            throw new Exception("0");
        }
    }
}
