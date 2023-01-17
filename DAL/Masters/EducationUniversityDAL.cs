using BAL.Masters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Masters
{
    public class EducationUniversityDAL
    {
        public static DataTable GetUniversityMaster(int? PraantID=null, int? UniversityID = null, string UniversityName = null, int? IsForDistanceLearning = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetEducationUniversities";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@iPraantID", PraantID);
                cmd.Parameters.AddWithValue("@iUniversityID", UniversityID);
                cmd.Parameters.AddWithValue("@iUniversityName", UniversityName);
                cmd.Parameters.AddWithValue("@iIsForDistanceLearning", IsForDistanceLearning);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
    }
}
