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
    public class SessionSetUpDAL
    {
        public static SessionSetUpBAL UpdateSessionSetUp(string PraantCode, string UserName)
        {
            SessionSetUpBAL SessionSetUp = new SessionSetUpBAL();

            UserMasterBAL user = new UserMasterBAL();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                DataTable dt = new DataTable();
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "spGetSessionSetup";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_UserName", UserName);
                cmd.Parameters.AddWithValue("@I_PraantCode", PraantCode);
                using (IDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        user.UserID = Convert.ToInt32(dr["UserID"]);
                        user.PraantID = Convert.ToInt32(dr["PraantID"]);
                        
                        user.UserName = dr["UserName"].ToString();
                        user.Name = dr["Name"].ToString();
                        user.FullName = user.Name;
                        user.IsFirstLogin = dr["IsFirstLogin"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(dr["IsFirstLogin"]);
                        user.PasswordExpiryDate = dr["PasswordExpiryDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(dr["PasswordExpiryDate"]);
                        user.PraantCode = dr["PraantCode"].ToString();
                        user.PraantName = dr["PraantName"].ToString();
                        user.LogoFilePath = dr["LogoFilePath"].ToString();
                        user.CopyrightName = dr["CopyrightName"].ToString();
                        user.RoleIDs = dr["RoleIDs"].ToString();
                        user.Roles = dr["Roles"].ToString();
                        user.PraantCulture = dr["Culture"].ToString();
                        user.DaayitvaGeoUnitID = Convert.ToInt32(dr["DaayitvaGeoUnitID"]);
                        user.DaayitvaLevelName = dr["DaayitvaLevelName"].ToString();
                        user.DaayitvaGeoUnitName = dr["DaayitvaGeoUnitName"].ToString();

                    }

                }
            }
            SessionSetUp.UserDetails = user;
            //SessionSetUp.OrganizationInSession = OrganizationInSession;
            return SessionSetUp;
        }
    }
}
