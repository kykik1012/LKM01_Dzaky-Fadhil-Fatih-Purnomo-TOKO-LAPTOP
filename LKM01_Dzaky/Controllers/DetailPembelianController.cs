using LKM01_Dzaky.Contexts;
using LKM01_Dzaky.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LKM01_Dzaky.Controllers
{
    [ApiController]
    [Route("api/detail")]
    [Authorize]
    public class DetailPembelianController :ControllerBase
    {
        private string _constr;
        private DetailPembelianContext _context;
        private PembelianContext _pembelianContext;
        private ProductContext _produkContext;

        public DetailPembelianController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("WebApiDatabase");
            _context = new DetailPembelianContext(_constr);
            _pembelianContext = new PembelianContext(_constr);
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

        // GET /api/detail/read/{idPembelian}
        [HttpGet("read/{idPembelian}")]
        [Authorize(Roles = "admin,user")]
        public ActionResult<IEnumerable<DetailPembelians>> GetByPembelian(int idPembelian)
        {
            var data = _context.ListDetail(idPembelian);
            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return StatusCode(500, new { message = _context.__ErrorMsg });

            return Ok(data);
        }

        [HttpPost("create")]
        [Authorize(Roles = "user")]
        public IActionResult Create([FromBody] DetailPembelians item)
        {
            // Cek pembelian ada dan milik user ini
            var pembelian = _pembelianContext.GetPembelianById(item.id_pembelian);
            if (pembelian == null)
                return NotFound(new { message = $"Pembelian ID {item.id_pembelian} tidak ditemukan" });

            if (pembelian.id_user != GetUserId())
                return StatusCode(403, new { message = "Anda tidak memiliki akses ke pembelian ini" });

            if (pembelian.status != "pending")
                return BadRequest(new { message = "Hanya pembelian berstatus 'pending' yang bisa ditambah item" });

            // Cek produk dan stok
            var produk = _produkContext.GetProdukById(item.id_produk);
            if (produk == null)
                return NotFound(new { message = $"Produk ID {item.id_produk} tidak ditemukan" });

            if (produk.stok < item.kuantitas)
                return BadRequest(new { message = $"Stok {produk.nama_produk} tidak mencukupi. Stok tersedia: {produk.stok}" });

            // Hitung subtotal dan tambahkan detail
            decimal subtotal = produk.harga * item.kuantitas;

            _context.AddDetail(new DetailPembelians
            {
                id_pembelian = item.id_pembelian,
                id_produk = item.id_produk,
                kuantitas = item.kuantitas,
                harga_satuan = produk.harga,
                subtotal = subtotal
            });

            if (!string.IsNullOrEmpty(_context.__ErrorMsg))
                return BadRequest(new { message = _context.__ErrorMsg });

            // Update total harga di tabel pembelian
            decimal totalBaru = pembelian.total_harga + subtotal;
            _pembelianContext.UpdateTotalHarga(item.id_pembelian, totalBaru);

            return Ok(new
            {
                message = "Item berhasil ditambahkan",
                id_pembelian = item.id_pembelian,
                nama_produk = produk.nama_produk,
                kuantitas = item.kuantitas,
                subtotal = subtotal,
                total_harga = totalBaru
            });
        }
    }
}
