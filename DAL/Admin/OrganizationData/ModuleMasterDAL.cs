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
    public class ModuleMasterDAL
    {
        public static DataTable PopulateModuleMaster(bool? isActive=null)
        {
            DataTable dtModuleMasters = new DataTable();

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spPopulateModuleMaster";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@I_IsActive", isActive);
                //MySqlDataAdapter da = new MySqlDataAdapter(cmdExecute);
                SqlDataAdapter da = new SqlDataAdapter(cmdExecute);
                da.Fill(dtModuleMasters);

                return dtModuleMasters;
            }
        }
    }
}
