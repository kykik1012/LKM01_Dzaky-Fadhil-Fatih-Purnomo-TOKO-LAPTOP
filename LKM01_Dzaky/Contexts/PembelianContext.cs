using LKM01_Dzaky.Helpers;
using LKM01_Dzaky.Models;
using Npgsql;

namespace LKM01_Dzaky.Contexts
{
    public class PembelianContext
    {
        private string _constr;
        public string __ErrorMsg;

        public PembelianContext(string constr)
        {
            _constr = constr;
        }

        public List<Pembelians> ListPembelian(int? idUser = null)
        {
            List<Pembelians> list = new List<Pembelians>();
            string query = @"SELECT p.id_pembelian, p.id_user, u.username, p.total_harga, p.status 
                             FROM pembelian p 
                             JOIN users u ON p.id_user = u.id_user";

            if (idUser.HasValue)
                query += " WHERE p.id_user = @id_user";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                if (idUser.HasValue)
                    cmd.Parameters.AddWithValue("@id_user", idUser.Value);

                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Pembelians
                    {
                        id_pembelian = reader.GetInt32(0),
                        id_user = reader.GetInt32(1),
                        username = reader.GetString(2),
                        total_harga = reader.GetDecimal(3),
                        status = reader.GetString(4)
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

        public Pembelians GetPembelianById(int id)
        {
            Pembelians pembelian = null;
            string query = @"SELECT p.id_pembelian, p.id_user, u.username, p.total_harga, p.status 
                             FROM pembelian p 
                             JOIN users u ON p.id_user = u.id_user 
                             WHERE p.id_pembelian = @id"
            ;

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id", id);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    pembelian = new Pembelians
                    {
                        id_pembelian = reader.GetInt32(0),
                        id_user = reader.GetInt32(1),
                        username = reader.GetString(2),
                        total_harga = reader.GetDecimal(3),
                        status = reader.GetString(4)
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return pembelian;
        }

        public int AddPembelian(int idUser)
        {
            int newId = 0;
            string query = @"INSERT INTO pembelian (id_user, total_harga, status, created_at, updated_at) 
                             VALUES (@id_user, 0, 'pending', NOW(), NOW()) RETURNING id_pembelian"
            ;

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id_user", idUser);
                newId = (int)cmd.ExecuteScalar();
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return newId;
        }

        public void UpdateTotalHarga(int idPembelian, decimal total)
        {
            string query = "UPDATE pembelian SET total_harga = @total, updated_at = NOW() WHERE id_pembelian = @id";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@total", total);
                cmd.Parameters.AddWithValue("@id", idPembelian);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void UpdateStatus(int id, string status)
        {
            string query = "UPDATE pembelian SET status = @status, updated_at = NOW() WHERE id_pembelian = @id";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@status", status);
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

        public void DeletePembelian(int id)
        {
            string query = "DELETE FROM pembelian WHERE id_pembelian = @id";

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
