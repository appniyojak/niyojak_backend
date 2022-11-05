using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
//using MySql.Data.MySqlClient;

namespace DAL
{
    public class PageMasterDAL
    {
        public static DataTable GetPage(int? pageID = null, string pageName = null, string routeURL = null, string pageURL = null, bool? isActive = true)
        {
            DataTable dt = new DataTable();
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetPage";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_PageID", pageID);
                cmd.Parameters.AddWithValue("@I_PageName", pageName);
                cmd.Parameters.AddWithValue("@I_RouteURL", routeURL);
                cmd.Parameters.AddWithValue("@I_PageURL", pageURL);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);

                //MySqlCommand cmd = new MySqlCommand("spGetPage", con)
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }
    }
}
