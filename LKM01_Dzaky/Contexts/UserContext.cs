using LKM01_Dzaky.Helpers;
using LKM01_Dzaky.Models;
using Npgsql;

namespace LKM01_Dzaky.Contexts
{
    public class UserContext
    {
        private string _constr;
        public string __ErrorMsg;

        public UserContext(string constr)
        {
            _constr = constr;
        }

        // Cek login user
        public Users Authenticate(string username, string password)
        {
            Users user = null;
            string query = @"SELECT id_user, username, no_telpon 
                             FROM users 
                             WHERE username = @username AND password = @password 
                             AND deleted_at IS NULL"
            ;

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    user = new Users
                    {
                        id_user = reader.GetInt32(0),
                        username = reader.GetString(1),
                        no_telpon = reader.IsDBNull(2) ? "" : reader.GetString(2)
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return user;
        }

        // Ambil semua user
        public List<Users> ListUser()
        {
            List<Users> list = new List<Users>();
            string query = "SELECT id_user, username, no_telpon FROM users WHERE deleted_at IS NULL";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Users
                    {
                        id_user = reader.GetInt32(0),
                        username = reader.GetString(1),
                        no_telpon = reader.IsDBNull(2) ? "" : reader.GetString(2)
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

        // Ambil user by id
        public Users GetUserById(int id)
        {
            Users user = null;
            string query = "SELECT id_user, username, no_telpon FROM users WHERE id_user = @id AND deleted_at IS NULL";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@id", id);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    user = new Users
                    {
                        id_user = reader.GetInt32(0),
                        username = reader.GetString(1),
                        no_telpon = reader.IsDBNull(2) ? "" : reader.GetString(2)
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return user;
        }

        public int AddUser(Users user)
        {
            string query = @"INSERT INTO users (username, password, no_telpon, created_at, updated_at) 
                     VALUES (@username, @password, @no_telpon, NOW(), NOW())
                     RETURNING id_user";

            int newUserId = 0;
            SqlDbHelper db = new SqlDbHelper(_constr);

            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@username", user.username);
                cmd.Parameters.AddWithValue("@password", user.password);
                cmd.Parameters.AddWithValue("@no_telpon", (object)user.no_telpon ?? DBNull.Value);

                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    newUserId = Convert.ToInt32(result);
                }

                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }

            return newUserId;
        }
        

        // Update user
        public void UpdateUser(int id, string no_telpon)
        {
            string query = "UPDATE users SET no_telpon = @no_telpon, updated_at = NOW() WHERE id_user = @id";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@no_telpon", no_telpon);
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

        // Soft delete user
        public void DeleteUser(int id)
        {
            string query = "UPDATE users SET deleted_at = NOW(), updated_at = NOW() WHERE id_user = @id";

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
