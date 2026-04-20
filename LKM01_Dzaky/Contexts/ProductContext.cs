using LKM01_Dzaky.Helpers;
using LKM01_Dzaky.Models;
using Npgsql;

namespace LKM01_Dzaky.Contexts
{
    public class ProductContext
    {
        private string _constr;
        public string __ErrorMsg;

        public ProductContext(string constr)
        {
            _constr = constr;
        }

        public List<Products> ListProduk()
        {
            List<Products> list = new List<Products>();
            string query = "SELECT id_produk, nama_produk, harga, stok FROM produk WHERE deleted_at IS NULL";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Products
                    {
                        id_produk = reader.GetInt32(0),
                        nama_produk = reader.GetString(1),
                        harga = reader.GetDecimal(2),
                        stok = reader.GetInt32(3)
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

        public Products GetProdukById(int id)
        {
            Products produk = null;
            string query = "SELECT id_produk, nama_produk, harga, stok FROM produk WHERE id_produk = @id AND deleted_at IS NULL";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id", id);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    produk = new Products
                    {
                        id_produk = reader.GetInt32(0),
                        nama_produk = reader.GetString(1),
                        harga = reader.GetDecimal(2),
                        stok = reader.GetInt32(3)
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return produk;
        }

        public void AddProduk(Products produk)
        {
            string query = @"INSERT INTO produk (nama_produk, harga, stok, created_at, updated_at) 
                             VALUES (@nama_produk, @harga, @stok, NOW(), NOW())"
            ;

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@nama_produk", produk.nama_produk);
                cmd.Parameters.AddWithValue("@harga", produk.harga);
                cmd.Parameters.AddWithValue("@stok", produk.stok);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void UpdateProduk(int id, Products produk)
        {
            string query = @"UPDATE produk 
                             SET nama_produk = @nama_produk, harga = @harga, stok = @stok, updated_at = NOW() 
                             WHERE id_produk = @id"
            ;

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@nama_produk", produk.nama_produk);
                cmd.Parameters.AddWithValue("@harga", produk.harga);
                cmd.Parameters.AddWithValue("@stok", produk.stok);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void DeleteProduk(int id)
        {
            string query = "UPDATE produk SET deleted_at = NOW(), updated_at = NOW() WHERE id_produk = @id";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id", id);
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
