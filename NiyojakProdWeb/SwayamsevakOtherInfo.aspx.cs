using DAL;
using BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Resources;

namespace NiyojakProdWeb
{
    public partial class SwayamsevakOtherInfo : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            try
            {
                if (!IsPostBack)
                {
                    formTitle.InnerText = LanguageResource.EditOtherInfo;
                    ResetEditForm();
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

        private void PopulateBloodGroup()
        {
            ddlBloodGrp.Items.Clear();
            ddlBloodGrp.AppendDataBoundItems = true;
            List<StaticMasterBAL> lstItems = CacheMaster.GetStatics("BloodGroup");

            if (lstItems.Count > 0)
            {
                ddlBloodGrp.Items.Add(new ListItem("Select", "0"));
                ddlBloodGrp.DataSource = lstItems;
                ddlBloodGrp.DataTextField = "CodeForDisplay";
                ddlBloodGrp.DataValueField = "StaticID";
                ddlBloodGrp.DataBind();
            }
        }

        private void PopulateMotherTongue()
        {
            ddlMotherTng.Items.Clear();
            ddlMotherTng.AppendDataBoundItems = true;
            List<StaticMasterBAL> lstItems = CacheMaster.GetStatics("MotherTongue");

            if (lstItems.Count > 0)
            {
                ddlMotherTng.Items.Add(new ListItem("Select", "0"));
                ddlMotherTng.DataSource = lstItems;
                ddlMotherTng.DataTextField = "CodeForDisplay";
                ddlMotherTng.DataValueField = "StaticID";
                ddlMotherTng.DataBind();
            }
        }
        private void PopulateShaakhaaExp()
        {
            ddlShakhaExp.Items.Clear();
            ddlShakhaExp.AppendDataBoundItems = true;
            List<StaticMasterBAL> lstItems = CacheMaster.GetStatics("ShaakhaaExperienceYear");

            if (lstItems.Count > 0)
            {
                ddlShakhaExp.Items.Add(new ListItem("Select", "0"));
                ddlShakhaExp.DataSource = lstItems;
                ddlShakhaExp.DataTextField = "CodeForDisplay";
                ddlShakhaExp.DataValueField = "StaticID";
                ddlShakhaExp.DataBind();
            }
        }

        private void PopulateAreasOfInterest()
        {
            chkLstAreaofInt.Items.Clear();

            List<StaticMasterBAL> lst = CacheMaster.GetStatics("AreaOfInterest");

            foreach (StaticMasterBAL obj in lst)
            {
                ListItem li = new ListItem();
                li.Text = obj.CodeForDisplay;
                li.Value = obj.StaticID.ToString();
                li.Enabled = true;
                chkLstAreaofInt.Items.Add(li);
            }
        }

        private void PopulateAreasOfExpertise()
        {
            chkLstAreaofExp.Items.Clear();

            List<StaticMasterBAL> lst = CacheMaster.GetStatics("AreaOfExpertise");

            foreach (StaticMasterBAL obj in lst)
            {
                ListItem li = new ListItem();
                li.Text = obj.CodeForDisplay;
                li.Value = obj.StaticID.ToString();
                li.Enabled = true;
                chkLstAreaofExp.Items.Add(li);
            }
        }

        private void PopulateAddrDistrict(int ParentStateID, DropDownList ddl, bool withinPraant)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            DataTable dtItems = GSTStateCodeDAL.GetDistrict((int)UserDetails.PraantID, UserDetails.UserID, ParentStateID);

            if (dtItems.Rows.Count > 0)
            {
                ddl.Items.Add(new ListItem("Select", "0"));
                if (withinPraant)
                {
                    DataRow[] drItems = dtItems.Select("IsInPraant=1");
                    ddl.DataSource = drItems.CopyToDataTable();
                }
                else
                {
                    ddl.DataSource = dtItems;
                }
                ddl.DataTextField = "DistrictName";
                ddl.DataValueField = "DistrictID";
                ddl.DataBind();
            }
        }

        private void PopulateAddrState()
        {
            ddlPermState.Items.Clear();
            ddlPermState.AppendDataBoundItems = true;
            DataTable dtItems = GSTStateCodeDAL.GetStates();

            if (dtItems.Rows.Count > 0)
            {
                ddlPermState.Items.Add(new ListItem("Select", "0"));
                ddlPermState.DataSource = dtItems;
                ddlPermState.DataTextField = "StateName";
                ddlPermState.DataValueField = "StateID";
                ddlPermState.DataBind();
            }
        }

        protected void ddlCurrState_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentStateID = Convert.ToInt32(ddlCurrState.SelectedValue);
            PopulateAddrDistrict(ParentStateID, ddlCurrDist, true);
        }

        protected void ddlPermState_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentStateID = Convert.ToInt32(ddlPermState.SelectedValue);
            PopulateAddrDistrict(ParentStateID, ddlPermDist, false);
        }

        private void ResetEditForm()
        {
            PopulateAddrState();

            PopulateBloodGroup();
            PopulateMotherTongue();
            PopulateShaakhaaExp();
            PopulateAreasOfInterest();
            PopulateAreasOfExpertise();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}