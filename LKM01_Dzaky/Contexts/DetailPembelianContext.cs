using LKM01_Dzaky.Helpers;
using LKM01_Dzaky.Models;
using Npgsql;

namespace LKM01_Dzaky.Contexts
{
    public class DetailPembelianContext
    {
        private string _constr;
        public string __ErrorMsg;

        public DetailPembelianContext(string constr)
        {
            _constr = constr;
        }

        public List<DetailPembelians> ListDetail(int idPembelian)
        {
            List<DetailPembelians> list = new List<DetailPembelians>();
            string query = @"SELECT d.id_detail, d.id_pembelian, d.id_produk, p.nama_produk, 
                                    d.kuantitas, d.harga_satuan, d.subtotal 
                             FROM detail_pembelian d 
                             JOIN produk p ON d.id_produk = p.id_produk 
                             WHERE d.id_pembelian = @id_pembelian"
            ;

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id_pembelian", idPembelian);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new DetailPembelians
                    {
                        id_detail = reader.GetInt32(0),
                        id_pembelian = reader.GetInt32(1),
                        id_produk = reader.GetInt32(2),
                        nama_produk = reader.GetString(3),
                        kuantitas = reader.GetInt32(4),
                        harga_satuan = reader.GetDecimal(5),
                        subtotal = reader.GetDecimal(6)
                    });
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return list;
        }

        public void AddDetail(DetailPembelians detail)
        {
            string query = @"INSERT INTO detail_pembelian (id_pembelian, id_produk, kuantitas, harga_satuan, subtotal, created_at, updated_at) 
                             VALUES (@id_pembelian, @id_produk, @kuantitas, @harga_satuan, @subtotal, NOW(), NOW())"
            ;

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id_pembelian", detail.id_pembelian);
                cmd.Parameters.AddWithValue("@id_produk", detail.id_produk);
                cmd.Parameters.AddWithValue("@kuantitas", detail.kuantitas);
                cmd.Parameters.AddWithValue("@harga_satuan", detail.harga_satuan);
                cmd.Parameters.AddWithValue("@subtotal", detail.subtotal);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void DeleteDetailByPembelian(int idPembelian)
        {
            string query = "DELETE FROM detail_pembelian WHERE id_pembelian = @id_pembelian";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id_pembelian", idPembelian);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }
    }
}
