using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Masters
{
    public class EducationInstitutionDAL
    {
        public static DataTable GetInstitutionMaster(int? PraantID = null, int? UniversityID = null, int? InstitutionID = null, string InstitutionName = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetEducationInstitutions";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@iPraantID", PraantID);
                cmd.Parameters.AddWithValue("@iUniversityID", UniversityID);
                cmd.Parameters.AddWithValue("@iInstitutionID", InstitutionID);
                cmd.Parameters.AddWithValue("@iInstitutionName", InstitutionName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

            }

            return dt;
        }
    }
}
