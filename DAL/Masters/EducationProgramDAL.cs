using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Masters
{
    public class EducationProgramDAL
    {
        public static DataTable GetProgramMaster(int? PraantID = null, int? UniversityID = null, int? ProgramID = null, string ProgramName = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "spGetEducationPrograms";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;

                cmd.Parameters.AddWithValue("@iPraantID", PraantID);
                cmd.Parameters.AddWithValue("@iUniversityID", UniversityID);
                cmd.Parameters.AddWithValue("@iProgramID", ProgramID);
                cmd.Parameters.AddWithValue("@iProgramName", ProgramName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
    }
}
