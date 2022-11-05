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
    public class LevelMasterDAL
    {
        public static DataTable GetGeoLevelsForAutoComplete(string SearchText = null, int? count = 50, bool? isActive = null, int? PraantID = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetGeoLevelsForAutoComplete";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_SearchText", SearchText);
                cmd.Parameters.AddWithValue("@I_Count", count);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static DataTable GetGeoLevelsForGrid(int? LevelID = null, string LevelName = null, bool? isActive = null, Int32? pageNo = 1, Int32? pageSize = 20, int? PraantID = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetGeoLevelsForGrid";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_LevelID", LevelID);
                cmd.Parameters.AddWithValue("@I_LevelName", LevelName);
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

        public static DataTable GetGeoLevelDetails(int PraantID, int? LevelID = null,string type=null, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetGeoLevelDetails";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_LevelID", LevelID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_Type", type);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static int SaveGeoLevel(LevelMasterBAL level, int? userID = 1, int? PraantID = null)
        {
            int NewLevelID = 0;
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spSaveGeoLevel";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_LevelID", level.LevelID);
                cmd.Parameters.AddWithValue("@I_LevelName", level.LevelName);
                cmd.Parameters.AddWithValue("@I_Hierarchy", level.Hierarchy);
                cmd.Parameters.AddWithValue("@I_IsActive", level.IsActive == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);
                cmd.Parameters.AddWithValue("@I_NewLevelID", 0);
                cmd.Parameters["@I_NewLevelID"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                NewLevelID = Convert.ToInt32(cmd.Parameters["@I_NewLevelID"].Value.ToString());
            }
            return NewLevelID;
        }
        public static void DeactivateGeoLevels(int LevelID, int? userID = 1, int? PraantID = null)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spDeactivateGeoLevels";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_LevelID", LevelID);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
