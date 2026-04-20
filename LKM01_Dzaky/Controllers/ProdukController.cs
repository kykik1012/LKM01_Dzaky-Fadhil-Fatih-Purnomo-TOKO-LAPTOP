using LKM01_Dzaky.Contexts;
using LKM01_Dzaky.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LKM01_Dzaky.Controllers
{
    [ApiController]
    [Route("api/produk")]
    [Authorize]
    public class ProdukController : ControllerBase
    {
        private string _constr;
        private ProductContext _context;

        public ProdukController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("WebApiDatabase");
            _context = new ProductContext(_constr);
        }

        // GET /api/produk/read
        [HttpGet("read")]
        [Authorize(Roles = "admin,user")]
        public ActionResult<IEnumerable<Products>> GetAll()
        {
            var data = _context.ListProduk();
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return StatusCode(500, new { message = _context.__ErrorMsg });

            return Ok(data);
        }

        // GET /api/produk/read/{id}
        [HttpGet("read/{id}")]
        [Authorize(Roles = "admin,user")]
        public ActionResult<Products> GetById(int id)
        {
            var data = _context.GetProdukById(id);
            if (data == null)
                return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan" });

            return Ok(data);
        }

        // POST /api/produk/create  (Admin only)
        [HttpPost("create")]
        [Authorize(Roles = "admin")]
        public IActionResult Create([FromBody] Products produk)
        {
            _context.AddProduk(produk);
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            return Ok(new { message = "Produk berhasil ditambahkan" });
        }

        // PUT /api/produk/update/{id}  (Admin only)
        [HttpPut("update/{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Update(int id, [FromBody] Products produk)
        {
            var existing = _context.GetProdukById(id);
            if (existing == null)
                return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan" });

            _context.UpdateProduk(id, produk);
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            return Ok(new { message = "Produk berhasil diupdate" });
        }

        // DELETE /api/produk/delete/{id}  (Admin only)
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var existing = _context.GetProdukById(id);
            if (existing == null)
                return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan" });

            _context.DeleteProduk(id);
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            return Ok(new { message = "Produk berhasil dihapus" });
        }
    }
}
