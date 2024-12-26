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
    public class GeoUnitDAL
    {
        public static DataTable GetGeoUnitMasterForGrid(int? UserID=null, int? GeoUnitID = null, string GeoUnitName = null, int? LevelID = null, 
            int? ParentBhaagID = null, int? ParentNagarID = null, int? ParentShaharID = null,int? ParentMandalID = null, 
            int? ParentGraamID = null, int? ParentVastiID = null, bool? isActive = null, Int32? pageNo = 1, 
            Int32? pageSize = 20, int? PraantID = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetGeoUnitMasterForGrid";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;
                
                cmd.Parameters.AddWithValue("@I_AppUserID", UserID);
                cmd.Parameters.AddWithValue("@I_GeoUnitID", GeoUnitID);
                cmd.Parameters.AddWithValue("@I_GeoUnitName", GeoUnitName);
                cmd.Parameters.AddWithValue("@I_LevelID", LevelID);
                cmd.Parameters.AddWithValue("@I_ParentBhaagID", ParentBhaagID);
                cmd.Parameters.AddWithValue("@I_ParentNagarID", ParentNagarID);
                cmd.Parameters.AddWithValue("@I_ParentShaharID", ParentShaharID);
                cmd.Parameters.AddWithValue("@I_ParentMandalID", ParentMandalID);
                cmd.Parameters.AddWithValue("@I_ParentGraamID", ParentGraamID);
                cmd.Parameters.AddWithValue("@I_ParentVastiID", ParentVastiID);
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

        public static DataTable GetGeoUnitMasterDetails(int? GeoUnitID = null, string GeoUnitName = null, int? LevelID = null, int? ParentBhaagID = null, 
            int? ParentNagarID = null, int? ParentShaharID = null, int? ParentMandalID = null, int? ParentGraamID = null, int? ParentVastiID = null,
            string LevelName = null, bool? isActive = null, int? PraantID = null, int? ParentMahaanagarID = null, int? ParentVibhaagID = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetGeoUnitMasterDetails";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_GeoUnitID", GeoUnitID);
                cmd.Parameters.AddWithValue("@I_GeoUnitName", GeoUnitName);
                cmd.Parameters.AddWithValue("@I_LevelID", LevelID);
                cmd.Parameters.AddWithValue("@I_LevelName", LevelName);
                cmd.Parameters.AddWithValue("@I_ParentBhaagID", ParentBhaagID);
                cmd.Parameters.AddWithValue("@I_ParentNagarID", ParentNagarID);
                cmd.Parameters.AddWithValue("@I_ParentShaharID", ParentShaharID);
                cmd.Parameters.AddWithValue("@I_ParentMandalID", ParentMandalID);
                cmd.Parameters.AddWithValue("@I_ParentGraamID", ParentGraamID);
                cmd.Parameters.AddWithValue("@I_ParentVastiID", ParentVastiID);
                cmd.Parameters.AddWithValue("@I_ParentVibhaagID", ParentVibhaagID);
                cmd.Parameters.AddWithValue("@I_ParentMahaanagarID", ParentMahaanagarID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static int SaveGeoUnitMaster(GeoUnitBAL geoUnit, int? userID = 1, int? PraantID = null)
        {
            int NewGeoUnitID = 0;
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spSaveGeoUnitMaster";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_GeoUnitID", geoUnit.GeoUnitID);
                cmd.Parameters.AddWithValue("@I_GeoUnitName", geoUnit.GeoUnitName);
                cmd.Parameters.AddWithValue("@I_LevelID", geoUnit.LevelID);
                cmd.Parameters.AddWithValue("@I_DisplaySequence", geoUnit.DisplaySequence);
                cmd.Parameters.AddWithValue("@I_ParentBhaagID", geoUnit.ParentBhaagID);
                cmd.Parameters.AddWithValue("@I_ParentNagarID", geoUnit.ParentNagarID);
                cmd.Parameters.AddWithValue("@I_ParentShaharID", geoUnit.ParentShaharID);
                cmd.Parameters.AddWithValue("@I_ParentMandalID", geoUnit.ParentMandalID);
                cmd.Parameters.AddWithValue("@I_ParentGraamID", geoUnit.ParentGraamID);
                cmd.Parameters.AddWithValue("@I_ParentVastiID", geoUnit.ParentVastiID);
                cmd.Parameters.AddWithValue("@I_HasGraaminKshetra", geoUnit.HasGraaminKshetra == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_IsActive", geoUnit.IsActive == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);
                cmd.Parameters.AddWithValue("@I_NewGeoUnitID", 0);
                cmd.Parameters["@I_NewGeoUnitID"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                NewGeoUnitID = Convert.ToInt32(cmd.Parameters["@I_NewGeoUnitID"].Value.ToString());
            }
            return NewGeoUnitID;
        }
        public static void DeactivateGeoUnitMaster(int GeoUnitID, int? userID = 1, int? PraantID = null)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spDeactivateGeoUnitMaster";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_GeoUnitID", GeoUnitID);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
