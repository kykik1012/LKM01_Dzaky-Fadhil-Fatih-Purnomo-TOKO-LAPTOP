namespace LKM01_Dzaky.Models
{
    public class Pembelians
    {
        public int id_pembelian { get; set; }
        public int id_user { get; set; }
        public string username { get; set; }
        public decimal total_harga { get; set; }
        public string status { get; set; }
    }
}
