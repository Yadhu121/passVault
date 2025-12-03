using System.Data;
using System.Data.SqlClient;

namespace bitwardenCore.Models
{
    public class mainModel
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-B435JNF\SQLEXPRESS;database=bitClone;integrated security=true");

        public int userInsert(string Email,string passwordHash)
        {
            SqlCommand cmd = new SqlCommand("userProcedure",con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@email", Email);
            cmd.Parameters.AddWithValue("@Password", passwordHash);

            con.Open();
            int Status = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();

            return Status;
        }

        public int userLogin(string Email,string passwordHash)
        {
            SqlCommand cmd = new SqlCommand("userlogin", con);
            cmd.CommandType=CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@passwordHash", passwordHash);

            con.Open();
            int Status = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();

            return Status;
        }

        public List<homeclass> homeContent(int userId)
        {
            List<homeclass> list = new List<homeclass>();

            SqlCommand cmd = new SqlCommand("getHomeContent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@userID", userId);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new homeclass
                {
                    passId = Convert.ToInt32(reader["passId"]),
                    siteName = reader["siteName"].ToString(),
                    Username = reader["Username"].ToString(),
                    pass = reader["pass"].ToString()
                });
            }
            con.Close();
            return list;
        }

        public int home(int userID, string site, string userName, string pass)
        {
            SqlCommand cmd = new SqlCommand("homecontentPro", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@userID", userID);
            cmd.Parameters.AddWithValue("@siteName", site);
            cmd.Parameters.AddWithValue("@Username", userName);
            cmd.Parameters.AddWithValue("@pass", pass);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return 1;
        }
    }
}
