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
    public class RolesDAL
    {
        public static DataTable GetRole(int? roleID,int? PraantID, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spGetRole";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;
                
                cmdExecute.Parameters.AddWithValue("@I_RoleID", roleID);
                cmdExecute.Parameters.AddWithValue("@I_IsActive", isActive);
                cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmdExecute);
                SqlDataAdapter sda = new SqlDataAdapter(cmdExecute);
                sda.Fill(dt);
            }
            return dt;
        }

        public static DataTable GetRolePage(int? roleID, int? PraantID, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spGetRolePage";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@I_RoleID", roleID);
                cmdExecute.Parameters.AddWithValue("@I_IsActive", isActive);
                cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmdExecute);
                SqlDataAdapter sda = new SqlDataAdapter(cmdExecute);
                sda.Fill(dt);
            }
            return dt;
        }

        public static void SaveRole(int? PraantID, RolesBAL role,  int userID)
        {
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spSaveRole";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@I_RoleID", role.RoleID);                   
                cmdExecute.Parameters.AddWithValue("@I_RoleName", role.RoleName);
                cmdExecute.Parameters.AddWithValue("@I_Description", role.Description);
                cmdExecute.Parameters.AddWithValue("@I_IsActive", role.IsActive);
                cmdExecute.Parameters.AddWithValue("@I_RolePageIDs", role.RolePageIDs);
                cmdExecute.Parameters.AddWithValue("@I_PageIDs", role.PageIDs);
                
                cmdExecute.Parameters.AddWithValue("@I_UserID", userID);
                cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);

                cmdExecute.ExecuteNonQuery();
            }
        }

        public static string GetEmailAddressesOfUsersByRole(int? roleID = null, string roleName = null)
        {
            string EmailAddresses = "";

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "dbo.spGetEmailAddressesOfUsersByRole";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;
                
                cmdExecute.Parameters.AddWithValue("@RoleID", roleID);
                cmdExecute.Parameters.AddWithValue("@RoleName", roleName);

                EmailAddresses = cmdExecute.ExecuteScalar().ToString();
            }
            return EmailAddresses;
        }
    }
}
