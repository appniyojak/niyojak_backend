using BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SwayamsevakDAL
    {
        public static DataTable GetSwayamsevaksListForGrid(string SwayamsevakName = null, int? ParentBhaagID = null, int? ParentNagarID = null, int? ParentMandalID = null, int? ParentGraamID = null, int? ParentVastiID = null, bool? isActive = null, Int32? pageNo = 1,
            Int32? pageSize = 20, int? PraantID = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetSwayamsevaksListForGrid";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@I_SwayamsevakName", SwayamsevakName);
                cmd.Parameters.AddWithValue("@I_ParentBhaagID", ParentBhaagID);
                cmd.Parameters.AddWithValue("@I_ParentNagarID", ParentNagarID);
                cmd.Parameters.AddWithValue("@I_ParentMandalID", ParentMandalID);
                cmd.Parameters.AddWithValue("@I_ParentGraamID", ParentGraamID);
                cmd.Parameters.AddWithValue("@I_ParentVastiID", ParentVastiID);
                cmd.Parameters.AddWithValue("@I_IsActive", isActive == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@I_PageNo", pageNo);
                cmd.Parameters.AddWithValue("@I_PageSize", pageSize);
                cmd.Parameters.AddWithValue("@I_PraantID", PraantID);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return dt;
        }

        public static int SaveSwayamsevakBasicInfo(SwayamsevakBAL swayamsevak, int? UserID = null)
        {
            int NewSwayamsevakID = 0;

            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spSaveSwayamsevakBasicInfo";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevak.SwayamsevakID);
                cmd.Parameters.AddWithValue("@iPraantID", swayamsevak.PraantID);
                cmd.Parameters.AddWithValue("@iFullName", swayamsevak.Fullname);
                cmd.Parameters.AddWithValue("@iMobileNumber", swayamsevak.MobileNumber);
                cmd.Parameters.AddWithValue("@iEmail", swayamsevak.EmailID);
                cmd.Parameters.AddWithValue("@iLinkedGeoUnitID", swayamsevak.LinkedGeoUnitID);
                if (swayamsevak.LinkedShaakhaaID != 0)
                {
                    cmd.Parameters.AddWithValue("@iLinkedShaakhaaID", swayamsevak.LinkedShaakhaaID);
                }
                cmd.Parameters.AddWithValue("@iCanUseApp", swayamsevak.CanUseApp == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@iModifiedBy", UserID);
                cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();

                NewSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());

                if (NewSwayamsevakID != -12)
                {
                    SaveSwayamsevakDaayitva(swayamsevak, con, UserID);
                }

                con.Close();
            }

            return NewSwayamsevakID;
        }

        public static void SaveSwayamsevakDaayitva(SwayamsevakBAL swayamsevak, SqlConnection con, int? UserID = null)
        {
            foreach (SwayamsevakDaayitva daayitva in swayamsevak.lstSwayamsevakDaayitva)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spSaveSwayamsevakDaayitva";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevak.SwayamsevakID);
                cmd.Parameters.AddWithValue("@iDaayitvaForID", daayitva.DaayitvaForID);
                if (daayitva.LevelID != 0)
                {
                    cmd.Parameters.AddWithValue("@iLevelID", daayitva.LevelID);
                }
                if (daayitva.DaayitvaGeoUnitID != 0)
                {
                    cmd.Parameters.AddWithValue("@iDaayitvaGeoUnitID", daayitva.DaayitvaGeoUnitID);
                }
                if (daayitva.DaayitvaID != 0)
                {
                    cmd.Parameters.AddWithValue("@iDaayitvaID", daayitva.DaayitvaID);
                }
                cmd.Parameters.AddWithValue("@iStartYear", daayitva.StartYear);
                if (daayitva.EndYear != 0)
                {
                    cmd.Parameters.AddWithValue("@iEndYear", daayitva.EndYear);
                }
                if (daayitva.GatividhiID != 0)
                {
                    cmd.Parameters.AddWithValue("@iGatividhiID", daayitva.GatividhiID);
                }
                if (daayitva.AayaamID != 0)
                {
                    cmd.Parameters.AddWithValue("@iAayaamID", daayitva.AayaamID);
                }
                if (daayitva.SanghaPreritSansthaaID != 0)
                {
                    cmd.Parameters.AddWithValue("@iSanghaPreritSansthaaID", daayitva.SanghaPreritSansthaaID);
                }
                cmd.Parameters.AddWithValue("@iSocialOrganizationName", daayitva.SocialOrganizationName);
                cmd.Parameters.AddWithValue("@iOtherDesignation", daayitva.OtherDesignation);
                cmd.Parameters.AddWithValue("@iOtherRemark", daayitva.OtherRemark);
                cmd.Parameters.AddWithValue("@iIsCurrent", daayitva.IsCurrent == true ? 1 : 0);
                cmd.Parameters.AddWithValue("@iAreaOfOperationIDs", daayitva.AreaOfOperationIDs);
                if (daayitva.MainAreaOfOperationID != 0)
                {
                    cmd.Parameters.AddWithValue("@iMainAreaOfOperationID", daayitva.MainAreaOfOperationID);
                }
                cmd.Parameters.AddWithValue("@iModifiedBy", UserID);
                cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();

            }
        }

        public static DataTable GetSwayamsevakDetails(int SwayamsevakID,int UserID) {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetSwayamsevakDetailsForPortal";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@iUserID", UserID);
                cmd.Parameters.AddWithValue("@iSwayamsevakID", SwayamsevakID);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return dt;
        }
    }
}
