namespace LKM01_Dzaky.Models
{
    public class DetailPembelians
    {
        public int id_detail { get; set; }
        public int id_pembelian { get; set; }
        public int id_produk { get; set; }
        public string nama_produk { get; set; }
        public int kuantitas { get; set; }
        public decimal harga_satuan { get; set; }
        public decimal subtotal { get; set; }
    }
}
