using LKM01_Dzaky.Contexts;
using LKM01_Dzaky.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LKM01_Dzaky.Controllers
{
    [ApiController]
    [Route("api/pembelian")]
    [Authorize]
    public class PembelianController : ControllerBase
    {
        private string _constr;
        private PembelianContext _context;
        private DetailPembelianContext _detailContext;
        private ProductContext _produkContext;

        public PembelianController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("WebApiDatabase");
            _context = new PembelianContext(_constr);
            _detailContext = new DetailPembelianContext(_constr);
            _produkContext = new ProductContext(_constr);
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("id")?.Value ?? "0");
        }

        private string GetRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "user";
        }

        // GET /api/pembelian/read
        [HttpGet("read")]
        [Authorize(Roles = "admin,user")]
        public ActionResult<IEnumerable<Pembelians>> GetAll()
        {
            List<Pembelians> data;

            if (GetRole() == "admin")
                data = _context.ListPembelian();
            else
                data = _context.ListPembelian(GetUserId());

            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return StatusCode(500, new { message = _context.__ErrorMsg });

            return Ok(data);
        }

        // GET /api/pembelian/read/{id}
        [HttpGet("read/{id}")]
        [Authorize(Roles = "admin,user")]
        public IActionResult GetById(int id)
        {
            var data = _context.GetPembelianById(id);
            if (data == null)
                return NotFound(new { message = $"Pembelian dengan ID {id} tidak ditemukan" });

            // User hanya boleh lihat miliknya
            if (GetRole() == "user" && data.id_user != GetUserId())
                return StatusCode(403, new { message = "Anda tidak memiliki akses ke pembelian ini" });

            var detail = _detailContext.ListDetail(id);
            return Ok(new { pembelian = data, detail = detail });
        }

        [HttpPost("create")]
        [Authorize(Roles = "user")]
        public IActionResult Create()
        {
            int idPembelian = _context.AddPembelian(GetUserId());
            if (idPembelian == 0)
                return StatusCode(500, new { message = "Gagal membuat pembelian" });

            return Ok(new { message = "Pembelian berhasil dibuat", id_pembelian = idPembelian });
        }

        // PUT /api/pembelian/status/{id}  (Admin only)
        [HttpPut("status/{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult UpdateStatus(int id, [FromBody] Pembelians req)
        {
            var existing = _context.GetPembelianById(id);
            if (existing == null)
                return NotFound(new { message = $"Pembelian dengan ID {id} tidak ditemukan" });

            _context.UpdateStatus(id, req.status);
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            return Ok(new { message = $"Status pembelian diubah menjadi '{req.status}'" });
        }

        // DELETE /api/pembelian/delete/{id}  (Admin only)
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var existing = _context.GetPembelianById(id);
            if (existing == null)
                return NotFound(new { message = $"Pembelian dengan ID {id} tidak ditemukan" });

            _detailContext.DeleteDetailByPembelian(id);
            _context.DeletePembelian(id);

            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            return Ok(new { message = "Pembelian berhasil dihapus" });
        }
    } 
}
