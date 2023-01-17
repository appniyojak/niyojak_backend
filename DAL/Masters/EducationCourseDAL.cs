using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Masters
{
    public class EducationCourseDAL
    {
        public static DataTable GetCourseMaster(int? PraantID = null, int? UniversityID = null, int? CourseID = null, string CourseName=null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Common.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "spGetEducationCourses";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("@iPraantID", PraantID);
                cmd.Parameters.AddWithValue("@iUniversityID", UniversityID);
                cmd.Parameters.AddWithValue("@iCourseID", CourseID);
                cmd.Parameters.AddWithValue("@iCourseName", CourseName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
    }
}
