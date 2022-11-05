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
    public class UserMasterDAL
    {
        #region User Master

        public static string ValidateUser(string UserName, string Password, string PraantCode)
        {
            string Msg = "";
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "spValidateUser";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_UserName", UserName);
                cmd.Parameters.AddWithValue("@I_Password", Password);
                cmd.Parameters.AddWithValue("@I_PraantCode", PraantCode);

                using (IDataReader idr = cmd.ExecuteReader())
                {
                    if (idr.Read())
                    {
                        Msg = idr["MSG"].ToString();
                    }
                }
                //try
                //{
                //    cmd.ExecuteReader();
                //}
                //catch (Exception ex)
                //{
                //    //if (((MySql.Data.MySqlClient.MySqlException)ex).Number == 1644)
                //    if (((System.Data.SqlClient.SqlException)ex).Number == 1644)
                //        Msg = ex.Message;
                //}
            }
            return Msg;
        }

        public static void ChangePassword(int UserID, string Password, int? PraantID)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "spChangePassword";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_UserID", UserID);
                cmd.Parameters.AddWithValue("@I_Password", Password);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                cmd.ExecuteNonQuery();
            }
        }

        public static int SaveUser(UserMasterBAL user, int createdUserID, int? PraantID)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "spSaveUser";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_UserID", user.UserID);
                cmd.Parameters.AddWithValue("@I_UserName", user.UserName);
                cmd.Parameters.AddWithValue("@I_Name", user.Name);
                cmd.Parameters.AddWithValue("@I_IsLocked", user.IsLocked);
                cmd.Parameters.AddWithValue("@I_IsActive", user.IsActive);
                cmd.Parameters.AddWithValue("@I_CreatedUserID", createdUserID);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);
                cmd.Parameters.AddWithValue("@I_NewUserID", 0).Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                return Convert.ToInt32(cmd.Parameters["@I_NewUserID"].Value);
            }
        }

        public static DataTable GetUsers(int PraantID, int? userID, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetUsers";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return dt;
        }

        public static DataTable GetUsersForGrid(int PraantID, int? userID, int? managerID, bool? isLocked = null, bool? isActive = null, int? pageNo = 1, int? pageSize = 10)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetUsersForGrid";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_ManagerID", managerID);
                cmd.Parameters.AddWithValue("@I_IsLocked", isLocked);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PageNo", pageNo);
                cmd.Parameters.AddWithValue("@I_PageSize", pageSize);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return dt;
        }

        public static DataTable GetAutocompleteUsers(int PraantID, string prefixText, int count, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetAutocompleteUsers";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@I_PrefixText", prefixText);
                cmd.Parameters.AddWithValue("@I_Count", count);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return dt;
        }

        public static bool CheckUsername(int PraantID, string username)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spCheckUsername";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_Username", username);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                using (IDataReader rdr = cmd.ExecuteReader())
                {
                    return rdr.Read();
                }
            }
        }

        public static void ResetPassword(int PraantID, int userID, int resetByUserID)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand("spResetPassword", con)
                SqlCommand cmd = new SqlCommand("spResetPassword", con)
                {
                    CommandType = CommandType.StoredProcedure,
                    Parameters =
                    {
                        //new MySqlParameter("@I_UserID", userID),
                        //new MySqlParameter("@I_ResetByUserID", resetByUserID),
                        //new MySqlParameter("@I_PraantID", PraantID)
                        new SqlParameter("@I_UserID", userID),
                        new SqlParameter("@I_ResetByUserID", resetByUserID),
                        new SqlParameter("@I_PraantID", PraantID)
                    }
                };
                cmd.ExecuteNonQuery();
            }
        }

        public static void UnlockUser(int PraantID, int userID, int unlockedByUserID)
        {
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand("spUnlockUser", con)
                SqlCommand cmd = new SqlCommand("spUnlockUser", con)
                {
                    CommandTimeout = 0,
                    CommandType = CommandType.StoredProcedure,
                    Parameters =
                    {
                        //new MySqlParameter("@I_UserID", userID),
                        //new MySqlParameter("@I_UnlockedByUserID", unlockedByUserID),
                        //new MySqlParameter("@I_PraantID", PraantID)
                        new SqlParameter("@I_UserID", userID),
                        new SqlParameter("@I_UnlockedByUserID", unlockedByUserID),
                        new SqlParameter("@I_PraantID", PraantID)
                    }
                };
                cmd.ExecuteNonQuery();
            }
        }

        #endregion

        #region User Manager

        public static DataTable PopulateManagers(int PraantID, bool? isActive = null)
        {
            DataTable dt = new DataTable();

            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spPopulateManagers";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return dt;
        }

        public static DataTable GetUserManager(int? userManagerID = null, int? PraantID = null, int? userID = null, int? managerID = null, DateTime? fromDate = null, DateTime? toDate = null, bool? isActive = null)
        {
            DataTable dt = new DataTable();
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetUserManager";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@I_UserManagerID", userManagerID);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_ManagerID", managerID);
                cmd.Parameters.AddWithValue("@I_FromDate", fromDate);
                cmd.Parameters.AddWithValue("@I_ToDate", toDate);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static void SaveUserManager(DataTable dt, int userID, int? PraantID = null)
        {
            //MySqlTransaction transaction;
            SqlTransaction transaction;
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                transaction = sqlConn.BeginTransaction();
                try
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        //MySqlCommand cmdExecute = new MySqlCommand();
                        SqlCommand cmdExecute = new SqlCommand();

                        cmdExecute.CommandText = "spSaveUserManager";
                        cmdExecute.CommandType = CommandType.StoredProcedure;
                        cmdExecute.CommandTimeout = 0;
                        cmdExecute.Connection = sqlConn;
                        cmdExecute.Transaction = transaction;

                        cmdExecute.Parameters.AddWithValue("@I_UserManagerID", dr["UserManagerID"].ToString());
                        cmdExecute.Parameters.AddWithValue("@I_CurUserID", dr["UserID"].ToString());
                        cmdExecute.Parameters.AddWithValue("@I_ManagerID", dr["ManagerID"].ToString());
                        cmdExecute.Parameters.AddWithValue("@I_FromDate", Convert.ToDateTime(dr["FromDate"]).ToString("yyyy/MM/dd"));
                        cmdExecute.Parameters.AddWithValue("@I_ToDate", Convert.ToDateTime(dr["ToDate"]).ToString("yyyy/MM/dd"));
                        cmdExecute.Parameters.AddWithValue("@I_Comment", dr["Comment"].ToString());
                        cmdExecute.Parameters.AddWithValue("@I_IsActive", dr["IsActive"].Equals(true) ? 1 : 0);
                        cmdExecute.Parameters.AddWithValue("@I_UserID", userID);
                        cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);


                        cmdExecute.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    sqlConn.Close();
                    sqlConn.Dispose();
                    throw;
                }
            }
        }


        #endregion

        #region User Department

        public static DataTable GetUserDepartment(int? userDepartmentID = null, int? userID = null, int? departmentID = null, DateTime? fromDate = null, DateTime? toDate = null, bool? isActive = null)
        {
            DataTable dt = new DataTable();
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetUserDepartment";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@UserDepartmentID", userDepartmentID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@DepartmentID", departmentID);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cmd.Parameters.AddWithValue("@IsActive", isActive);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static void SaveUserDepartment(DataTable dt, int userID)
        {
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "dbo.spSaveUserDepartment";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@dt", dt);

                cmdExecute.Parameters.AddWithValue("@UserID", userID);

                cmdExecute.ExecuteNonQuery();
            }
        }

        #endregion

        #region User Branch

        public static DataTable GetUserBranch(int? userBranchID = null, int? userID = null, int? branchID = null, DateTime? fromDate = null, DateTime? toDate = null, bool? isActive = null)
        {
            DataTable dt = new DataTable();
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.spGetUserBranch";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@UserBranchID", userBranchID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@BranchID", branchID);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cmd.Parameters.AddWithValue("@IsActive", isActive);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static void SaveUserBranch(DataTable dt, int userID)
        {
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "dbo.spSaveUserBranch";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@dt", dt);

                cmdExecute.Parameters.AddWithValue("@UserID", userID);

                cmdExecute.ExecuteNonQuery();
            }
        }

        #endregion

        #region User Role

        public static DataTable GetUserRole(int PraantID, int? userRoleID = null, int? userID = null, int? roleID = null, bool? isActive = null)
        {
            DataTable dt = new DataTable();
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetUserRole";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@I_UserRoleID", userRoleID);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_RoleID", roleID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static void SaveUserRole(DataTable dt, int userID, int? PraantID = null)
        {
            //MySqlTransaction transaction;
            SqlTransaction transaction;
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                transaction = sqlConn.BeginTransaction();
                try
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        //MySqlCommand cmdExecute = new MySqlCommand();
                        SqlCommand cmdExecute = new SqlCommand();

                        cmdExecute.CommandText = "spSaveUserRole";
                        cmdExecute.CommandType = CommandType.StoredProcedure;
                        cmdExecute.CommandTimeout = 0;
                        cmdExecute.Connection = sqlConn;

                        cmdExecute.Parameters.AddWithValue("@I_UserRoleID", dr["UserRoleID"].ToString());
                        cmdExecute.Parameters.AddWithValue("@I_CurUserId", dr["UserID"].ToString());
                        cmdExecute.Parameters.AddWithValue("@I_RoleID", dr["RoleID"].ToString());
                        cmdExecute.Parameters.AddWithValue("@I_IsActive", dr["IsActive"].Equals(true) ? 1 : 0);

                        cmdExecute.Parameters.AddWithValue("@I_UserID", userID);
                        cmdExecute.Parameters.AddWithValue("@I_PraantID", PraantID);

                        cmdExecute.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    sqlConn.Close();
                    sqlConn.Dispose();
                    throw;
                }
            }
        }

        #endregion

        #region User Page

        public static DataTable GetUserPage(int PraantID, int? userPageID = null, int? userID = null, int? moduleID = null, int? pageID = null, bool? isActive = null)
        {
            DataTable dt = new DataTable();
            //using (MySqlConnection con = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                //MySqlCommand cmd = new MySqlCommand();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetUserPage";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;


                cmd.Parameters.AddWithValue("@I_UserPageID", userPageID);
                cmd.Parameters.AddWithValue("@I_UserID", userID);
                cmd.Parameters.AddWithValue("@I_ModuleID", moduleID);
                cmd.Parameters.AddWithValue("@I_PageID", pageID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                //MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            return dt;
        }

        public static void SaveUserPage(DataTable dt, int userID,int PraantID)
        {
            //using (MySqlConnection sqlConn = new MySqlConnection(Common.ConnectionString))
            using (SqlConnection sqlConn = new SqlConnection(Common.ConnectionString))
            {
                sqlConn.Open();
                //MySqlCommand cmdExecute = new MySqlCommand();
                SqlCommand cmdExecute = new SqlCommand();

                cmdExecute.CommandText = "spSaveUserPage";
                cmdExecute.CommandType = CommandType.StoredProcedure;
                cmdExecute.CommandTimeout = 0;
                cmdExecute.Connection = sqlConn;

                cmdExecute.Parameters.AddWithValue("@dt", dt);

                cmdExecute.Parameters.AddWithValue("@UserID", userID);
                cmdExecute.Parameters.AddWithValue("@PraantID", PraantID);

                cmdExecute.ExecuteNonQuery();
            }
        }

        #endregion
    }
}