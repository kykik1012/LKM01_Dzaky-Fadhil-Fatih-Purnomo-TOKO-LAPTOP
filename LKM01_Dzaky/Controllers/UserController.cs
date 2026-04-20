using LKM01_Dzaky.Contexts;
using LKM01_Dzaky.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LKM01_Dzaky.Controllers
{
    [ApiController]
    [Route("api/user")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private string _constr;
        private UserContext _context;

        public UserController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("WebApiDatabase");
            _context = new UserContext(_constr);
        }

        // GET /api/user  (Admin only)
        [HttpGet("read")]
        [Authorize(Roles = "admin")]
        public ActionResult<IEnumerable<Users>> GetAll()
        {
            var data = _context.ListUser();
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return StatusCode(500, new { message = _context.__ErrorMsg });

            return Ok(data);
        }

        // GET /api/user/read/{id}
        [HttpGet("read/{id}")]
        [Authorize(Roles = "admin,user")]
        public ActionResult<Users> GetById(int id)
        {
            var data = _context.GetUserById(id);
            if (data == null)
                return NotFound(new { message = $"User dengan ID {id} tidak ditemukan" });

            return Ok(data);
        }

        // PUT /api/user/update/{id}  (Admin only)
        [HttpPut("update/{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Update(int id, [FromBody] Users user)
        {
            var existing = _context.GetUserById(id);
            if (existing == null)
                return NotFound(new { message = $"User dengan ID {id} tidak ditemukan" });

            _context.UpdateUser(id, user.no_telpon);
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            return Ok(new { message = "Data user berhasil diupdate" });
        }

        // DELETE /api/user/delete/{id}  (Admin only, soft delete)
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var existing = _context.GetUserById(id);
            if (existing == null)
                return NotFound(new { message = $"User dengan ID {id} tidak ditemukan" });

            _context.DeleteUser(id);
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            return Ok(new { message = "Data user berhasil dihapus" });
        }
    }
}
