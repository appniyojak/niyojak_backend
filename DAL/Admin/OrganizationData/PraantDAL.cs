//using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PraantDAL
    {
        public static DataTable GetPraantDetails(int PraantID, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetPraantDetails";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return dt;
        }

        public static void UpdatePraantDetails(int? PraantID,int? UniquePasswordCount,int? PasswordExpiryDayCount,string Culture)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "spUpdatePraantDetails";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);
                cmd.Parameters.AddWithValue("@I_UniquePasswordCount", UniquePasswordCount);
                cmd.Parameters.AddWithValue("@I_PasswordExpiryDayCount", PasswordExpiryDayCount);
                cmd.Parameters.AddWithValue("@I_Culture", Culture);

                cmd.ExecuteNonQuery();

            }
        }
    }
}
