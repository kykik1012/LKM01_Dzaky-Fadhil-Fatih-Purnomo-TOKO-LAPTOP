using LKM01_Dzaky.Contexts;
using LKM01_Dzaky.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LKM01_Dzaky.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        
        private string _constr;
        private IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
            _constr = configuration.GetConnectionString("WebApiDatabase");
        }

        // POST /api/auth/register
        [AllowAnonymous]
        [HttpPost("register")]
        public IActionResult Register([FromBody] Users user)
        {
            try
            {
                UserContext context = new UserContext(_constr);

                // Simpan hasil kembalian (ID baru) ke dalam variabel
                int newUserId = context.AddUser(user);

                if (!string.IsNullOrEmpty(context.__ErrorMsg))
                    return BadRequest(new { message = "Gagal register", error = context.__ErrorMsg });

                // Tambahkan id_user ke dalam response Ok
                return Ok(new
                {
                    message = "Registrasi berhasil",
                    id_user = newUserId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Terjadi kesalahan", error = ex.Message });
            }
        }

        // POST /api/auth/login
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            try
            {
                UserContext context = new UserContext(_constr);
                Users user = context.Authenticate(loginDto.username, loginDto.password);

                if (user != null)
                {
                    var token = GenerateJwtToken(user.id_user, user.username, "user");
                    return Ok(new { status = 200, message = "Login berhasil", token = token });
                }

                return Unauthorized(new { message = "Username atau password salah" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Gagal melakukan login", error = ex.Message });
            }
        }

        // POST /api/auth/admin/login
        [AllowAnonymous]
        [HttpPost("admin/login")]
        public IActionResult AdminLogin([FromBody] LoginDto loginDto)
        {
            try
            {
                AdminContext context = new AdminContext(_constr);
                Admins admin = context.Authenticate(loginDto.username, loginDto.password);

                if (admin != null)
                {
                    var token = GenerateJwtToken(admin.id_admin, admin.username, "admin");
                    return Ok(new { status = 200, message = "Login admin berhasil", token = token });
                }

                return Unauthorized(new { message = "Username atau password salah" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Gagal melakukan login", error = ex.Message });
            }
        }

        private string GenerateJwtToken(int id, string username, string role)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim("id",                        id.ToString()),
                new Claim(ClaimTypes.Role,             role)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
