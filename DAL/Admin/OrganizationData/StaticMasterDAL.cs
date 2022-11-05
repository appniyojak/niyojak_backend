using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
//using MySql.Data.MySqlClient;
using BAL;

namespace DAL
{
    public class StaticMasterDAL
    {
        public static List<StaticMasterBAL> GetStatics(int PraantID, Int32? staticID, string entityType, string code, Boolean? IsActive = null)
        {
            List<StaticMasterBAL> staticList = new List<StaticMasterBAL>();

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spGetStatics";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@I_StaticID", staticID);
                cmdExecute.Parameters.AddWithValue("@I_EntityType", entityType);
                cmdExecute.Parameters.AddWithValue("@I_Code", code);
                cmdExecute.Parameters.AddWithValue("@I_IsActive", IsActive);
                cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);

                using (IDataReader drReader = cmdExecute.ExecuteReader())
                {
                    while (drReader.Read())
                    {
                        StaticMasterBAL staticItem = new StaticMasterBAL();

                        staticItem.StaticID = Convert.ToInt32(drReader["StaticID"].ToString());
                        staticItem.EntityType = drReader["EntityType"].ToString();
                        staticItem.Code = drReader["Code"].ToString();
                        staticItem.CodeForDisplay = drReader["CodeForDisplay"].ToString();
                        staticItem.DisplaySequence = drReader["DisplaySequence"] == DBNull.Value ? null : (int?)Convert.ToInt32(drReader["DisplaySequence"].ToString());
                        staticItem.IsActive = Convert.ToBoolean(drReader["IsActive"]);

                        staticList.Add(staticItem);
                    }
                }
                return staticList;
            }
        }
        public static DataTable GetStaticsDT(Int32? staticID, string entityType, string code, Boolean? IsActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "dbo.spGetStatics";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                
                cmdExecute.Parameters.AddWithValue("@StaticID", staticID);
                cmdExecute.Parameters.AddWithValue("@EntityType", entityType);
                cmdExecute.Parameters.AddWithValue("@Code", code);
                cmdExecute.Parameters.AddWithValue("@IsActive", IsActive);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmdExecute);
                SqlDataAdapter sda = new SqlDataAdapter(cmdExecute);
                sda.Fill(dt);
            }
            return dt;
        }
        public static DataTable getEntityType()
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "SELECT DISTINCT EntityType FROM StaticMaster WHERE IsEditable=1";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }
        public static void saveStaticMaster(DataTable dtStaticMaster,Int32 UserID)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.spSaveStaticMaster";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@dtStaticMaster", dtStaticMaster);
                cmd.Parameters.AddWithValue("@UserID", UserID);
                

                cmd.ExecuteNonQuery();
            }
        }
    }
}
