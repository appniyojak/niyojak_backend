using BAL;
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
    public class DaayitvaMasterDAL
    {
        public static DataTable GetDaayitvaMasterForGrid(int? DaayitvaID = null, int? DaayitvaForID = null, string DaayitvaName = null, bool? isActive = null, Int32? pageNo = 1, Int32? pageSize = 20, int? PraantID = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetDaayitvaMasterForGrid";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_DaayitvaID", DaayitvaID);
                cmd.Parameters.AddWithValue("@I_DaayitvaForID", DaayitvaForID);
                cmd.Parameters.AddWithValue("@I_DaayitvaName", DaayitvaName);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_PageNo", pageNo);
                cmd.Parameters.AddWithValue("@I_PageSize", pageSize);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static DataTable GetDaayitvaMasterDetails(int PraantID, int? DaayitvaID = null, int? DaayitvaForID = null, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetDaayitvaMasterDetails";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_DaayitvaID", DaayitvaID);
                cmd.Parameters.AddWithValue("@I_DaayitvaForID", DaayitvaForID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);


                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static int SaveDaayitvaMaster(DaayitvaMasterBAL daayitva, int? userID = 1, int? PraantID = null)
        {
            int NewDaayitvaID = 0;
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spSaveDaayitvaMaster";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_DaayitvaID", daayitva.DaayitvaID);
                cmd.Parameters.AddWithValue("@I_DaayitvaName", daayitva.DaayitvaName);
                cmd.Parameters.AddWithValue("@I_DaayitvaForID", daayitva.DaayitvaForID);
                cmd.Parameters.AddWithValue("@I_IsPravaasiDaayitva", daayitva.IsPravaasiDaayitva == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_IsActive", daayitva.IsActive == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);
                cmd.Parameters.AddWithValue("@I_NewDaayitvaID", 0);
                cmd.Parameters["@I_NewDaayitvaID"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                NewDaayitvaID = Convert.ToInt32(cmd.Parameters["@I_NewDaayitvaID"].Value.ToString());
            }
            return NewDaayitvaID;
        }
        public static void DeactivateDaayitvaMaster(int DaayitvaID, int? userID = 1, int? PraantID = null)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spDeactivateDaayitvaMaster";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_DaayitvaID", DaayitvaID);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetlistofSwayamsevakfornotification(int? geounitid = null, int? levelid = null, int? daayitvaid = null, int? pageno = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetlistofSwayamsevakfornotification";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@geounitid", geounitid);
                cmd.Parameters.AddWithValue("@levelid", levelid);
                cmd.Parameters.AddWithValue("@daayitvaid", daayitvaid); 
                cmd.Parameters.AddWithValue("@pageno", pageno); 


                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }


        public DataSet sendnotificationtoswayamsewak(string ids,string msg)
        {
            DataSet dt = new DataSet();

            Common cs = new Common();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spsendnotificationtoswayamsewak";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;
                cmd.Parameters.AddWithValue("@iSwayamsevakIDs", ids);
                cmd.Parameters.Add("@msgtext", SqlDbType.NVarChar).Value = msg;
                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            if (dt.Tables.Count > 1)
            {
                cs.getsetnotificationdata(dt.Tables[1]);
            }


            return dt;
        }


    }
}
