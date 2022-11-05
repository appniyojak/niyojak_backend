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
    public class GSTStateCodeDAL
    {
        public static DataTable GetStates()
        {
            DataTable dtGSTStateCodes = new DataTable();

            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "SELECT StateID, Code, StateName, CONCAT(Code,' - ',StateName) AS StateNameCode FROM StateMaster WHERE IsActive=1 ORDER BY StateName";
                cmdExecute.CommandType = CommandType.Text;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                //MySqlDataAdapter da = new MySqlDataAdapter(cmdExecute);
                SqlDataAdapter da = new SqlDataAdapter(cmdExecute);
                da.Fill(dtGSTStateCodes);

                return dtGSTStateCodes;
            }
        }
    }
}
