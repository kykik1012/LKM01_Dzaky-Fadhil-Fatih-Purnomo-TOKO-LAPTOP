using LKM01_Dzaky.Helpers;
using LKM01_Dzaky.Models;
using Npgsql;

namespace LKM01_Dzaky.Contexts
{
    public class AdminContext
    {
        private string _constr;
        public string __ErrorMsg;

        public AdminContext(string constr)
        {
            _constr = constr;
        }

        // login admin
        public Admins Authenticate(string username, string password)
        {
            Admins admin = null;
            string query = "SELECT id_admin, username FROM admins WHERE username = @username AND password = @password";

            SqlDbHelper db = new SqlDbHelper(_constr);
            try
            {
                NpgsqlCommand cmd = db.getNpgsqlCommand(query);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    admin = new Admins
                    {
                        id_admin = reader.GetInt32(0),
                        username = reader.GetString(1)
                    };
                }
                cmd.Dispose();
                db.closeConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
            return admin;
        }

    }
}
