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
    public class ApplicationErrorLogDAL
    {
        public static void SaveApplicationErrorLog(ApplicationErrorLogBAL ErrorDetails)
        {
            try
            {
                //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
                using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
                {
                    sqlConn.Open();
                    //using (MySqlCommand cmdExecute = new MySqlCommand())
                    using (SqlCommand cmdExecute = new SqlCommand())
                    {
                        cmdExecute.CommandText = "spSaveApplicationErrorLog";
                        cmdExecute.CommandType = CommandType.StoredProcedure;
                        cmdExecute.CommandTimeout = 0;
                        cmdExecute.Connection = sqlConn;

                        cmdExecute.Parameters.AddWithValue("@I_UserID", ErrorDetails.UserID);
                        cmdExecute.Parameters.AddWithValue("@I_ExceptionType", ErrorDetails.ExceptionType);
                        cmdExecute.Parameters.AddWithValue("@I_InnerException", ErrorDetails.InnerException);
                        cmdExecute.Parameters.AddWithValue("@I_PageName", ErrorDetails.PageName);
                        cmdExecute.Parameters.AddWithValue("@I_StackTrace", ErrorDetails.StackTrace);
                        cmdExecute.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
