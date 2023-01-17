using BAL;
using DAL;
using DAL.Masters;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class SwayamsevakOccupation : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            try
            {
                if (!IsPostBack)
                {
                    PopulateCategory();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Swayamsevak");
        }

        private void ResetForm()
        {
            divSchoolName.Style.Add("display", "none");
            divJrCollegeName.Style.Add("display", "none");
            ddlUniversity.Items.Clear();
            ddlSrCollege.Items.Clear();
            ddlStandard.Items.Clear();
            ddlStream.Items.Clear();
            ddlCourse.Items.Clear();
            divCourseName.Style.Add("display", "none");
            divExpCompYear.Style.Add("display", "none");
            divGovtDept.Style.Add("display", "none");
            divOrgName.Style.Add("display", "none");
            divIndVert.Style.Add("display", "none");
            divDesignation.Style.Add("display", "none");
            divOffLoc.Style.Add("display", "none");
            divWeeklyOff.Style.Add("display", "none");
            divShiftDuty.Style.Add("display", "none");
            divRetired.Style.Add("display", "none");
            divEducation.Style.Add("display", "none");
        }

        private void PopulateCategory()
        {
            ddlCategory.Items.Clear();
            ddlCategory.AppendDataBoundItems = true;
            List<StaticMasterBAL> lstItems = CacheMaster.GetStatics("OccupationCategory");

            if (lstItems.Count > 0)
            {
                ddlCategory.Items.Add(new ListItem("Select", "0"));
                ddlCategory.DataSource = lstItems;
                ddlCategory.DataTextField = "CodeForDisplay";
                ddlCategory.DataValueField = "StaticID";
                ddlCategory.DataBind();
            }
        }

        private void PopulateStandard(string StandardType)
        {
            ddlStandard.Items.Clear();
            ddlStandard.AppendDataBoundItems = true;
            List<StaticMasterBAL> lstItems = CacheMaster.GetStatics(StandardType);

            if (lstItems.Count > 0)
            {
                ddlStandard.Items.Add(new ListItem("Select", "0"));
                ddlStandard.DataSource = lstItems;
                ddlStandard.DataTextField = "CodeForDisplay";
                ddlStandard.DataValueField = "StaticID";
                ddlStandard.DataBind();
            }
        }

        private void PopulateStream(string StreamType)
        {
            ddlStream.Items.Clear();
            ddlStream.AppendDataBoundItems = true;
            List<StaticMasterBAL> lstItems = CacheMaster.GetStatics(StreamType);

            if (lstItems.Count > 0)
            {
                ddlStream.Items.Add(new ListItem("Select", "0"));
                ddlStream.DataSource = lstItems;
                ddlStream.DataTextField = "CodeForDisplay";
                ddlStream.DataValueField = "StaticID";
                ddlStream.DataBind();
            }
        }

        private void PopulateUniversity(int isForDistanceLearning)
        {
            ddlUniversity.Items.Clear();
            ddlUniversity.AppendDataBoundItems = true;
            DataTable dt = EducationUniversityDAL.GetUniversityMaster(UserDetails.PraantID, IsForDistanceLearning: isForDistanceLearning);

            if (dt.Rows.Count > 0)
            {
                ddlUniversity.Items.Add(new ListItem("Select", "0"));
                ddlUniversity.DataSource = dt;
                ddlUniversity.DataTextField = "UniversityName";
                ddlUniversity.DataValueField = "EducationUniversityID";
                ddlUniversity.DataBind();
            }
        }

        private void PopulateCollege(int UniversityID)
        {
            ddlSrCollege.Items.Clear();
            ddlSrCollege.AppendDataBoundItems = true;
            DataTable dt = EducationInstitutionDAL.GetInstitutionMaster(UserDetails.PraantID, UniversityID: UniversityID);

            if (dt.Rows.Count > 0)
            {
                ddlSrCollege.Items.Add(new ListItem("Select", "0"));
                ddlSrCollege.DataSource = dt;
                ddlSrCollege.DataTextField = "InstitutionName";
                ddlSrCollege.DataValueField = "EducationInstitutionID";
                ddlSrCollege.DataBind();
            }
        }

        private void PopulateStream(int UniversityID)
        {
            ddlStream.Items.Clear();
            ddlStream.AppendDataBoundItems = true;
            DataTable dt = EducationProgramDAL.GetProgramMaster(PraantID: UserDetails.PraantID, UniversityID: UniversityID);

            if (dt.Rows.Count > 0)
            {
                ddlStream.Items.Add(new ListItem("Select", "0"));
                ddlStream.DataSource = dt;
                ddlStream.DataTextField = "ProgramName";
                ddlStream.DataValueField = "EducationProgramID";
                ddlStream.DataBind();
            }
        }

        private void PopulateCourse(int UniversityID)
        {
            ddlCourse.Items.Clear();
            ddlCourse.AppendDataBoundItems = true;
            DataTable dt = EducationCourseDAL.GetCourseMaster(PraantID: UserDetails.PraantID, UniversityID: UniversityID);

            if (dt.Rows.Count > 0)
            {
                ddlCourse.Items.Add(new ListItem("Select", "0"));
                ddlCourse.DataSource = dt;
                ddlCourse.DataTextField = "CourseName";
                ddlCourse.DataValueField = "EducationCourseID";
                ddlCourse.DataBind();
            }
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int CategoryID = Convert.ToInt32(ddlCategory.SelectedValue);

            ResetForm();

            if (CategoryID == 19)
            {
                divSchoolName.Style.Add("display", "block");

                PopulateStandard("SchoolStandard");
            }
            else if (CategoryID == 20)
            {
                divJrCollegeName.Style.Add("display", "block");

                PopulateStandard("JrCollegeStandard");

                PopulateStream("JrCollegeProgram");
            }
            else if (CategoryID == 21)
            {
                PopulateUniversity(0);

                PopulateStandard("SrCollegeStandard");

                divExpCompYear.Style.Add("display", "block");
            }
            else if (CategoryID == 22)
            {
                PopulateUniversity(1);

                divCourseName.Style.Add("display", "block");

                divExpCompYear.Style.Add("display", "block");
            }
            else if (CategoryID == 24)
            {
                divGovtDept.Style.Add("display", "block");
                divDesignation.Style.Add("display", "block");
                divOffLoc.Style.Add("display", "block");
                divWeeklyOff.Style.Add("display", "block");
                divShiftDuty.Style.Add("display", "block");
                divEducation.Style.Add("display", "block");
            }
            else if (CategoryID == 25 || CategoryID == 26)
            {
                divOrgName.Style.Add("display", "block");
                divIndVert.Style.Add("display", "block");
                divDesignation.Style.Add("display", "block");
                divOffLoc.Style.Add("display", "block");
                divWeeklyOff.Style.Add("display", "block");
                divShiftDuty.Style.Add("display", "block");
                divEducation.Style.Add("display", "block");
            }
            else if (CategoryID == 27)
            {
                divRetired.Style.Add("display", "block");
                divEducation.Style.Add("display", "block");
            }
        }

        protected void ddlUniversity_SelectedIndexChanged(object sender, EventArgs e)
        {
            int UniversityID = Convert.ToInt32(ddlUniversity.SelectedValue);

            int CategoryID = Convert.ToInt32(ddlCategory.SelectedValue);

            if (CategoryID == 21)
            {
                PopulateCollege(UniversityID);

                PopulateStream(UniversityID);

                PopulateCourse(UniversityID);
            }
        }

    }
}