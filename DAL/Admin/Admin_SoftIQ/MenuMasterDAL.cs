using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BAL;
using System.Data;
using System.Data.SqlClient;
//using MySql.Data.MySqlClient;

namespace DAL
{
    public class MenuMasterDAL
    {
        public static List<MenuMasterBAL> PopulateMenusByUser(Int32 UserID,int? PraantID)
        {
            List<MenuMasterBAL> menuList = new List<MenuMasterBAL>();

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spPopulateMenusByUser";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@I_UserID", UserID);
                cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);


                using (IDataReader drReader = cmdExecute.ExecuteReader())
                {
                    while (drReader.Read())
                    {
                        MenuMasterBAL menuItem = new MenuMasterBAL();

                        menuItem.MenuID = Convert.ToInt32(drReader["MenuID"].ToString());
                        menuItem.ParentMenuID = drReader["ParentMenuID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMenuID"]);
                        menuItem.DisplayOrder = Convert.ToInt32(drReader["DisplayOrder"].ToString());
                        menuItem.MenuName = drReader["MenuName"].ToString();
                        menuItem.PageID = drReader["PageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PageID"]);
                        menuItem.PageName = drReader["PageName"].ToString();
                        menuItem.PageURL = drReader["PageURL"].ToString();
                        menuItem.RouteURL = drReader["RouteURL"].ToString();
                        menuItem.SiteMapPath = drReader["SiteMapPath"].ToString();

                        menuList.Add(menuItem);
                    }
                }
                return menuList;
            }
        }
        public static void updateBookmarked(MenuMasterBAL data, int userID)
        {
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spUpdateBookmarked";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                
                cmdExecute.Parameters.AddWithValue("@I_PageID", data.PageID);
                cmdExecute.Parameters.AddWithValue("@I_IsBookmarked", data.IsBookmarked);
                cmdExecute.Parameters.AddWithValue("@I_UserID", userID);
                cmdExecute.ExecuteNonQuery();
            }
        }
        public static DataTable getBookmarkedPages(int userID, int? PraantID, bool? isActive = null)
        {
            DataTable dt = new DataTable();
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spPopulateMenusByUser";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                
                cmdExecute.Parameters.AddWithValue("@I_UserID", userID);
                cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmdExecute);
                SqlDataAdapter sda = new SqlDataAdapter(cmdExecute);
                sda.Fill(dt);
            }

            return dt;
        }
    }
}
