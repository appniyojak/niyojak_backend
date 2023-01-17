using DAL;
using BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Routing;

namespace NiyojakProdWeb
{
    public partial class Swayamsevak : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            try
            {
                if (!IsPostBack)
                {
                    PopulateBhaag(ddlBhaag);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                hdnPageNo.Value = "0";
                PopulateGrid();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }
        protected void grdSwayamsevak_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

        }

        protected void grdSwayamsevak_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {

                if (e.CommandName == "EditSwayamsevak")
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    mltView.SetActiveView(vwNewEdit);
                    hdnCurrentSwayamsevakID.Value = grdSwayamsevak.DataKeys[gvr.RowIndex]["SwayamsevakID"].ToString();
                    SetControlsOfForm();
                }

            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #region DropdownFunctions

        private void PopulateBhaag(DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            DataTable dtItems = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Bhaag", isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddl.Items.Add(new ListItem("Select", "0"));
                ddl.DataSource = dtItems;
                ddl.DataTextField = "GeoUnitName";
                ddl.DataValueField = "GeoUnitID";
                ddl.DataBind();
            }
        }

        private void PopulateNagar(int ParentBhaagID, DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            DataTable dtItems = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Nagar", ParentBhaagID: ParentBhaagID, isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddl.Items.Add(new ListItem("Select", "0"));
                ddl.DataSource = dtItems;
                ddl.DataTextField = "GeoUnitName";
                ddl.DataValueField = "GeoUnitID";
                ddl.DataBind();
            }
        }

        private void PopulateVasti(int ParentNagarID, DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            DataTable dtItems = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Vasti", ParentNagarID: ParentNagarID, isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddl.Items.Add(new ListItem("Select", "0"));
                ddl.DataSource = dtItems;
                ddl.DataTextField = "GeoUnitName";
                ddl.DataValueField = "GeoUnitID";
                ddl.DataBind();
            }
        }

        private void PopulateMandal(int ParentNagarID, DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            DataTable dtItems = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Mandal", ParentNagarID: ParentNagarID, isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddl.Items.Add(new ListItem("Select", "0"));
                ddl.DataSource = dtItems;
                ddl.DataTextField = "GeoUnitName";
                ddl.DataValueField = "GeoUnitID";
                ddl.DataBind();
            }
        }

        private void PopulateGraam(int ParentMandalID, DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            DataTable dtItems = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Graam", ParentMandalID: ParentMandalID, isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddl.Items.Add(new ListItem("Select", "0"));
                ddl.DataSource = dtItems;
                ddl.DataTextField = "GeoUnitName";
                ddl.DataValueField = "GeoUnitID";
                ddl.DataBind();
            }
        }

        private void PopulateShaakhaa(DropDownList ddl, int? ParentGraamID = null, int? ParentVastiID = null)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            DataTable dtItems = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Shaakhaa", ParentGraamID: ParentGraamID, ParentVastiID: ParentVastiID, isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddl.Items.Add(new ListItem("Select", "0"));
                ddl.DataSource = dtItems;
                ddl.DataTextField = "GeoUnitName";
                ddl.DataValueField = "GeoUnitID";
                ddl.DataBind();
            }
        }

        private void PopulateDaayitvaFor()
        {
            ddlDaayitvaFor.Items.Clear();
            ddlDaayitvaFor.AppendDataBoundItems = true;
            List<StaticMasterBAL> lstItems = CacheMaster.GetStatics("DaayitvaFor");

            if (lstItems.Count > 0)
            {
                ddlDaayitvaFor.Items.Add(new ListItem("Select", "0"));
                ddlDaayitvaFor.DataSource = lstItems;
                ddlDaayitvaFor.DataTextField = "CodeForDisplay";
                ddlDaayitvaFor.DataValueField = "StaticID";
                ddlDaayitvaFor.DataBind();
            }
        }

        private void PopulateGatividhi()
        {
            ddlGatividhi.Items.Clear();
            ddlGatividhi.AppendDataBoundItems = true;
            List<GatividhiMasterBAL> lstItems = StaticMasterDAL.GetGatividhiMaster(PraantID: UserDetails.PraantID, IsActive: true);

            if (lstItems.Count > 0)
            {
                ddlGatividhi.Items.Add(new ListItem("Select", "0"));
                ddlGatividhi.DataSource = lstItems;
                ddlGatividhi.DataTextField = "GatividhiName";
                ddlGatividhi.DataValueField = "GatividhiID";
                ddlGatividhi.DataBind();
            }
        }

        private void PopulateAayaam()
        {
            ddlAayaam.Items.Clear();
            ddlAayaam.AppendDataBoundItems = true;
            List<AayaamMasterBAL> lstItems = StaticMasterDAL.GetAayaamMaster(PraantID: UserDetails.PraantID, IsActive: true);

            if (lstItems.Count > 0)
            {
                ddlAayaam.Items.Add(new ListItem("Select", "0"));
                ddlAayaam.DataSource = lstItems;
                ddlAayaam.DataTextField = "AayaamName";
                ddlAayaam.DataValueField = "AayaamID";
                ddlAayaam.DataBind();
            }
        }

        private void PopulateGeoLevels()
        {
            ddlDaayitvaLevel.Items.Clear();
            ddlDaayitvaLevel.AppendDataBoundItems = true;
            DataTable dtItems = LevelMasterDAL.GetGeoLevelDetails((Int32)UserDetails.PraantID, type: "GeoUnit", isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddlDaayitvaLevel.Items.Add(new ListItem("Select", "0"));
                ddlDaayitvaLevel.DataSource = dtItems;
                ddlDaayitvaLevel.DataTextField = "LevelName";
                ddlDaayitvaLevel.DataValueField = "LevelID";
                ddlDaayitvaLevel.DataBind();
            }
        }
    
        private void PopulateLevelName(int LevelID, int? ParentBhaagID = null, int? ParentNagarID = null, int? ParentMandalID = null, int? ParentGraamID = null, int? ParentVastiID = null)
        {
            ddlDaayitvaLevelName.Items.Clear();
            ddlDaayitvaLevelName.AppendDataBoundItems = true;
            DataTable dtItems= GeoUnitDAL.GetGeoUnitMasterDetails(LevelID: LevelID, ParentBhaagID: ParentBhaagID, ParentNagarID: ParentNagarID, ParentMandalID: ParentMandalID, ParentGraamID: ParentGraamID, ParentVastiID: ParentVastiID, isActive: true, PraantID: UserDetails.PraantID);

            if (dtItems.Rows.Count > 0)
            {
                ddlDaayitvaLevelName.Items.Add(new ListItem("Select", "0"));
                ddlDaayitvaLevelName.DataSource = dtItems;
                ddlDaayitvaLevelName.DataTextField = "GeoUnitName";
                ddlDaayitvaLevelName.DataValueField = "GeoUnitID";
                ddlDaayitvaLevelName.DataBind();
            }
        }

        private void PopulateDaayitvaName(int DaayitvaForID)
        {
            ddlDaayitvaName.Items.Clear();
            ddlDaayitvaName.AppendDataBoundItems = true;
            DataTable dtItems= DaayitvaMasterDAL.GetDaayitvaMasterDetails((Int32)UserDetails.PraantID, DaayitvaForID: DaayitvaForID, isActive: true);

            if (dtItems.Rows.Count > 0)
            {
                ddlDaayitvaName.Items.Add(new ListItem("Select", "0"));
                ddlDaayitvaName.DataSource = dtItems;
                ddlDaayitvaName.DataTextField = "DaayitvaName";
                ddlDaayitvaName.DataValueField = "DaayitvaID";
                ddlDaayitvaName.DataBind();
            }
        }

        private void PopulateSanghaPreritSansthaa()
        {
            ddlSanghaSanstha.Items.Clear();
            ddlSanghaSanstha.AppendDataBoundItems = true;
            List<SanghaPreritSansthaBAL> lstItems= StaticMasterDAL.GetSanghaPreritSansthaMaster(PraantID: UserDetails.PraantID, IsActive: true);

            if (lstItems.Count > 0)
            {
                ddlSanghaSanstha.Items.Add(new ListItem("Select", "0"));
                ddlSanghaSanstha.DataSource = lstItems;
                ddlSanghaSanstha.DataTextField = "SansthaaName";
                ddlSanghaSanstha.DataValueField = "SanghaPreritSansthaID";
                ddlSanghaSanstha.DataBind();
            }
        }

        private void PopulateAreaOfOperation()
        {
            chklstOrgArea.Items.Clear();

            List<StaticMasterBAL> lst = CacheMaster.GetStatics("SocialOrganizationAreaOfOperation");

            foreach (StaticMasterBAL obj in lst)
            {
                ListItem li = new ListItem();
                li.Text = obj.CodeForDisplay;
                li.Value = obj.StaticID.ToString();
                li.Enabled = true;
                chklstOrgArea.Items.Add(li);
            }
        }

        protected void ddlBhaag_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentBhaagID = Convert.ToInt32(ddlBhaag.SelectedValue);
            PopulateNagar(ParentBhaagID, ddlNagar);

            ddlMandal.Items.Clear();
            ddlGraam.Items.Clear();
            ddlVasti.Items.Clear();
        }

        protected void ddlNagar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentNagarID = Convert.ToInt32(ddlNagar.SelectedValue);
            PopulateMandal(ParentNagarID, ddlMandal);
            PopulateVasti(ParentNagarID, ddlVasti);

            ddlGraam.Items.Clear();
        }

        protected void ddlMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentMandalID = Convert.ToInt32(ddlMandal.SelectedValue);
            PopulateGraam(ParentMandalID, ddlGraam);
        }

        protected void ddlNiwasBhaag_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentBhaagID = Convert.ToInt32(ddlNiwasBhaag.SelectedValue);
            PopulateNagar(ParentBhaagID, ddlNiwasNagar);

            ddlNiwasMandal.Items.Clear();
            ddlNiwasGraam.Items.Clear();
            ddlNiwasVasti.Items.Clear();

            ddlShakhaBhaag.SelectedValue = ParentBhaagID.ToString();
            PopulateNagar(ParentBhaagID, ddlShakhaNagar);

            ddlShakhaMandal.Items.Clear();
            ddlShakhaGraam.Items.Clear();
            ddlShakhaVasti.Items.Clear();
            ddlShakhaName.Items.Clear();
        }

        protected void ddlNiwasNagar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentNagarID = Convert.ToInt32(ddlNiwasNagar.SelectedValue);
            PopulateMandal(ParentNagarID, ddlNiwasMandal);
            PopulateVasti(ParentNagarID, ddlNiwasVasti);

            ddlNiwasGraam.Items.Clear();

            ddlShakhaNagar.SelectedValue = ParentNagarID.ToString();
            PopulateMandal(ParentNagarID, ddlShakhaMandal);
            PopulateVasti(ParentNagarID, ddlShakhaVasti);

            ddlShakhaGraam.Items.Clear();
            ddlShakhaName.Items.Clear();
        }

        protected void ddlNiwasMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentMandalID = Convert.ToInt32(ddlNiwasMandal.SelectedValue);
            PopulateGraam(ParentMandalID, ddlNiwasGraam);

            ddlShakhaMandal.SelectedValue = ParentMandalID.ToString();
            PopulateGraam(ParentMandalID, ddlShakhaGraam);
        }

        protected void ddlNiwasVasti_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentVastiID = Convert.ToInt32(ddlNiwasVasti.SelectedValue);

            ddlShakhaVasti.SelectedValue = ParentVastiID.ToString();
            PopulateShaakhaa(ddlShakhaName, ParentVastiID: ParentVastiID);
        }

        protected void ddlNiwasGraam_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentGraamID = Convert.ToInt32(ddlNiwasGraam.SelectedValue);

            ddlShakhaGraam.SelectedValue = ParentGraamID.ToString();
            PopulateShaakhaa(ddlShakhaName, ParentGraamID: ParentGraamID);
        }

        protected void ddlShakhaBhaag_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentBhaagID = Convert.ToInt32(ddlShakhaBhaag.SelectedValue);
            PopulateNagar(ParentBhaagID, ddlShakhaNagar);

            ddlShakhaMandal.Items.Clear();
            ddlShakhaGraam.Items.Clear();
            ddlShakhaVasti.Items.Clear();
            ddlShakhaName.Items.Clear();
        }

        protected void ddlShakhaNagar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentNagarID = Convert.ToInt32(ddlShakhaNagar.SelectedValue);
            PopulateMandal(ParentNagarID, ddlShakhaMandal);
            PopulateVasti(ParentNagarID, ddlShakhaVasti);

            ddlShakhaGraam.Items.Clear();
            ddlShakhaName.Items.Clear();
        }

        protected void ddlShakhaMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentMandalID = Convert.ToInt32(ddlShakhaMandal.SelectedValue);
            PopulateGraam(ParentMandalID, ddlShakhaGraam);

            ddlShakhaName.Items.Clear();
        }

        protected void ddlShakhaGraam_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentGraamID = Convert.ToInt32(ddlShakhaGraam.SelectedValue);
            PopulateShaakhaa(ddlShakhaName, ParentGraamID: ParentGraamID);
        }

        protected void ddlShakhaVasti_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentVastiID = Convert.ToInt32(ddlShakhaVasti.SelectedValue);
            PopulateShaakhaa(ddlShakhaName, ParentVastiID: ParentVastiID);
        }

        protected void ddlDaayitvaFor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDaayitvaBhaag.Items.Clear();
            ddlDaayitvaNagar.Items.Clear();
            ddlDaayitvaVasti.Items.Clear();
            ddlDaayitvaMandal.Items.Clear();
            ddlDaayitvaGraam.Items.Clear();
            ddlDaayitvaLevelName.Items.Clear();
            ddlGatividhi.Items.Clear();
            ddlAayaam.Items.Clear();

            int DaayitvaForID = Convert.ToInt32(ddlDaayitvaFor.SelectedValue);

            if (DaayitvaForID == 1 || DaayitvaForID == 2 || DaayitvaForID == 3)
            {
                PopulateGeoLevels();
                PopulateDaayitvaName(DaayitvaForID);

                ddlSanghaSanstha.Items.Clear();

                if (DaayitvaForID == 2)
                {
                    PopulateGatividhi();

                    ddlAayaam.Items.Clear();
                }
                else if (DaayitvaForID == 3)
                {
                    PopulateAayaam();

                    ddlGatividhi.Items.Clear();
                }

                divDesignation.Style.Add("display", "none");
                divRemarks.Style.Add("display", "none");
                divOtherSocialOrg.Style.Add("display", "none");
                divOrgArea.Style.Add("display", "none");
            }
            else if (DaayitvaForID == 141)
            {
                PopulateSanghaPreritSansthaa();

                ddlGatividhi.Items.Clear();
                ddlAayaam.Items.Clear();
                ddlDaayitvaLevel.Items.Clear();
                ddlDaayitvaName.Items.Clear();

                divDesignation.Style.Add("display", "block");
                divRemarks.Style.Add("display", "block");
                divOtherSocialOrg.Style.Add("display", "none");
                divOrgArea.Style.Add("display", "none");
            }
            else if (DaayitvaForID == 142)
            {
                PopulateAreaOfOperation();

                ddlGatividhi.Items.Clear();
                ddlAayaam.Items.Clear();
                ddlDaayitvaLevel.Items.Clear();
                ddlDaayitvaName.Items.Clear();
                ddlSanghaSanstha.Items.Clear();

                divDesignation.Style.Add("display", "block");
                divRemarks.Style.Add("display", "block");
                divOtherSocialOrg.Style.Add("display", "block");
                divOrgArea.Style.Add("display", "block");
            }
        }

        protected void ddlDaayitvaLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            int LevelID = Convert.ToInt32(ddlDaayitvaLevel.SelectedValue);

            ddlDaayitvaLevelName.Items.Clear();
            ddlSanghaSanstha.Items.Clear();

            if (LevelID > 6)
            {
                PopulateLevelName(LevelID);
            }
            else
            {
                PopulateBhaag(ddlDaayitvaBhaag);

                ddlDaayitvaNagar.Items.Clear();
                ddlDaayitvaVasti.Items.Clear();
                ddlDaayitvaMandal.Items.Clear();
                ddlDaayitvaGraam.Items.Clear();

            }
        }

        protected void ddlDaayitvaBhaag_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentBhaagID = Convert.ToInt32(ddlDaayitvaBhaag.SelectedValue);
            int LevelID = Convert.ToInt32(ddlDaayitvaLevel.SelectedValue);

            ddlDaayitvaLevelName.Items.Clear();

            if (LevelID == 6)
            {
                PopulateLevelName(LevelID, ParentBhaagID: ParentBhaagID);
            }
            else
            {
                PopulateNagar(ParentBhaagID, ddlDaayitvaNagar);

                ddlDaayitvaMandal.Items.Clear();
                ddlDaayitvaGraam.Items.Clear();
                ddlDaayitvaVasti.Items.Clear();
            }
        }

        protected void ddlDaayitvaNagar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentNagarID = Convert.ToInt32(ddlDaayitvaNagar.SelectedValue);
            int LevelID = Convert.ToInt32(ddlDaayitvaLevel.SelectedValue);

            ddlDaayitvaLevelName.Items.Clear();
            ddlSanghaSanstha.Items.Clear();

            if (LevelID == 4 || LevelID == 2)
            {
                PopulateLevelName(LevelID, ParentNagarID: ParentNagarID);
            }
            else
            {
                PopulateVasti(ParentNagarID, ddlDaayitvaVasti);
                PopulateMandal(ParentNagarID, ddlDaayitvaMandal);

                ddlDaayitvaGraam.Items.Clear();
            }
        }

        protected void ddlDaayitvaMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentMandalID = Convert.ToInt32(ddlDaayitvaMandal.SelectedValue);
            int LevelID = Convert.ToInt32(ddlDaayitvaLevel.SelectedValue);

            if (LevelID == 3)
            {
                PopulateLevelName(LevelID, ParentMandalID: ParentMandalID);
            }
            else
            {
                PopulateGraam(ParentMandalID, ddlDaayitvaGraam);
            }
        }

        protected void ddlDaayitvaGraam_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentGraamID = Convert.ToInt32(ddlDaayitvaGraam.SelectedValue);
            PopulateLevelName(1, ParentGraamID: ParentGraamID);
        }

        protected void ddlDaayitvaVasti_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ParentVastiID = Convert.ToInt32(ddlDaayitvaVasti.SelectedValue);
            PopulateLevelName(1, ParentVastiID: ParentVastiID);
        }

        #endregion

        private void PopulateGrid()
        {
            DataTable dt = SwayamsevakDAL.GetSwayamsevaksListForGrid(
                           SwayamsevakName: txtSearchName.Text.Trim() == "" ? null : txtSearchName.Text.Trim()
                        , ParentBhaagID: ddlBhaag.SelectedValue.Equals("0") || ddlBhaag.SelectedValue == "" ? null : (int?)Convert.ToInt32(ddlBhaag.SelectedValue)
                        , ParentNagarID: ddlNagar.SelectedValue.Equals("0") || ddlNagar.SelectedValue == "" ? null : (int?)Convert.ToInt32(ddlNagar.SelectedValue)
                        , ParentMandalID: ddlMandal.SelectedValue.Equals("0") || ddlMandal.SelectedValue == "" ? null : (int?)Convert.ToInt32(ddlMandal.SelectedValue)
                        , ParentGraamID: ddlGraam.SelectedValue.Equals("0") || ddlGraam.SelectedValue == "" ? null : (int?)Convert.ToInt32(ddlGraam.SelectedValue)
                        , ParentVastiID: ddlVasti.SelectedValue.Equals("0") || ddlVasti.SelectedValue == "" ? null : (int?)Convert.ToInt32(ddlVasti.SelectedValue)
                        , isActive: true, pageNo: Convert.ToInt32(hdnPageNo.Value) + 1, pageSize: grdSwayamsevak.PageSize
                        , PraantID: UserDetails.PraantID);

            if (dt.Rows.Count > 0)
                grdSwayamsevak.VirtualItemCount = Convert.ToInt32(dt.Rows[0]["TotalRows"]);

            grdSwayamsevak.DataSource = dt;
            grdSwayamsevak.DataBind();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                mltView.SetActiveView(vwNewEdit);
                hdnCurrentSwayamsevakID.Value = "0";
                SetControlsOfForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        private void ResetEditForm()
        {
            txtFullName.Text = "";
            txtMobileNo.Text = "";
            txtEmailId.Text = "";

            ddlNiwasBhaag.Items.Clear();
            ddlNiwasNagar.Items.Clear();
            ddlNiwasMandal.Items.Clear();
            ddlNiwasGraam.Items.Clear();
            ddlNiwasVasti.Items.Clear();

            ddlShakhaBhaag.Items.Clear();
            ddlShakhaNagar.Items.Clear();
            ddlShakhaMandal.Items.Clear();
            ddlShakhaGraam.Items.Clear();
            ddlShakhaVasti.Items.Clear();
            ddlShakhaName.Items.Clear();

            chkCanUseApp.Checked = false;

            ddlDaayitvaFor.Items.Clear();
            ddlGatividhi.Items.Clear();
            ddlAayaam.Items.Clear();
            ddlDaayitvaLevel.Items.Clear();
            ddlDaayitvaBhaag.Items.Clear();
            ddlDaayitvaNagar.Items.Clear();
            ddlDaayitvaVasti.Items.Clear();
            ddlDaayitvaMandal.Items.Clear();
            ddlDaayitvaGraam.Items.Clear();
            ddlDaayitvaLevelName.Items.Clear();
            ddlDaayitvaName.Items.Clear();
            ddlSanghaSanstha.Items.Clear();
            txtOtherSocialOrg.Text = "";
            txtDesignation.Text = "";
            txtRemarks.Text = "";
            chklstOrgArea.Items.Clear();
            txtStartYear.Text = "";
            txtEndYear.Text = "";
            chkIsCurrent.Checked = false;

            PopulateBhaag(ddlNiwasBhaag);
            PopulateBhaag(ddlShakhaBhaag);
            PopulateDaayitvaFor();

            divDesignation.Style.Add("display", "none");
            divRemarks.Style.Add("display", "none");
            divOtherSocialOrg.Style.Add("display", "none");
            divOrgArea.Style.Add("display", "none");

        }

        private void SetControlsOfForm()
        {
            ResetEditForm();
            if (hdnCurrentSwayamsevakID.Value == "0")
            {
                formTitle.InnerText = Resources.LanguageResource.AddSwayamsevak;
            }
            else
            {
                formTitle.InnerText = Resources.LanguageResource.EditSwayamsevak;

                int SwayamsevakID = Convert.ToInt32(hdnCurrentSwayamsevakID.Value);

                DataTable dt = SwayamsevakDAL.GetSwayamsevakDetails(SwayamsevakID, (Int32)UserDetails.UserID);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    txtFullName.Text = dr["FullName"].ToString();
                    txtMobileNo.Text = dr["MobileNumber"].ToString();
                    txtEmailId.Text = dr["Email"].ToString();

                    if (dr["LinkedGeoUnitID"] != DBNull.Value && dr["LinkedGeoUnitID"].ToString() != "")
                    {
                        int LinkedGeoUnitID = Convert.ToInt32(dr["LinkedGeoUnitID"].ToString());

                        int LevelID = Convert.ToInt32(dr["GeoUnitLevelID"].ToString());

                        int ParentBhaagID = Convert.ToInt32(dr["GeoUnitBhaagID"].ToString());

                        ddlNiwasBhaag.SelectedValue = ParentBhaagID.ToString();

                        PopulateNagar(ParentBhaagID, ddlNiwasNagar);

                        int ParentNagarID = Convert.ToInt32(dr["GeoUnitNagarID"].ToString());

                        ddlNiwasNagar.SelectedValue = ParentNagarID.ToString();

                        if (LevelID == 2)
                        {
                            PopulateVasti(ParentNagarID, ddlNiwasVasti);

                            ddlNiwasVasti.SelectedValue = LinkedGeoUnitID.ToString();
                        }
                        else if (LevelID == 3)
                        {
                            PopulateMandal(ParentNagarID, ddlNiwasMandal);

                            int ParentMandalID = Convert.ToInt32(dr["GeoUnitMandalID"].ToString());

                            ddlNiwasMandal.SelectedValue = ParentMandalID.ToString();

                            PopulateGraam(ParentMandalID, ddlNiwasGraam);

                            ddlNiwasGraam.SelectedValue = LinkedGeoUnitID.ToString();
                        }
                    }

                    if (dr["LinkedShaakhaaID"] != DBNull.Value && dr["LinkedShaakhaaID"].ToString() != "")
                    {
                        int LinkedShaakhaaID = Convert.ToInt32(dr["LinkedShaakhaaID"].ToString());

                        int ParentBhaagID = Convert.ToInt32(dr["ShaakhaaBhaagID"].ToString());

                        ddlShakhaBhaag.SelectedValue = ParentBhaagID.ToString();

                        PopulateNagar(ParentBhaagID, ddlShakhaNagar);

                        int ParentNagarID = Convert.ToInt32(dr["ShaakhaaNagarID"].ToString());

                        ddlShakhaNagar.SelectedValue = ParentNagarID.ToString();

                        if (dr["ShaakhaaGraamID"] != DBNull.Value)
                        {
                            PopulateMandal(ParentNagarID, ddlShakhaMandal);

                            int ParentMandalID = Convert.ToInt32(dr["ShaakhaaMandalID"].ToString());

                            ddlShakhaMandal.SelectedValue = ParentMandalID.ToString();

                            PopulateGraam(ParentMandalID, ddlShakhaGraam);

                            int ParentGraamID = Convert.ToInt32(dr["ShaakhaaGraamID"].ToString());

                            ddlShakhaGraam.SelectedValue = ParentGraamID.ToString();

                            PopulateShaakhaa(ddlShakhaName, ParentGraamID: ParentGraamID);
                        }

                        if (dr["ShaakhaaVastiID"] != DBNull.Value)
                        {
                            PopulateVasti(ParentNagarID, ddlShakhaVasti);

                            int ParentVastiID = Convert.ToInt32(dr["ShaakhaaVastiID"].ToString());

                            ddlShakhaVasti.SelectedValue = ParentVastiID.ToString();

                            PopulateShaakhaa(ddlShakhaName, ParentVastiID: ParentVastiID);
                        }

                        ddlShakhaName.SelectedValue = LinkedShaakhaaID.ToString();

                    }

                    chkCanUseApp.Checked = Convert.ToBoolean(dr["CanUseApp"].ToString());

                    if (dr["SwayamsevakDaayitvaID"] != DBNull.Value && dr["SwayamsevakDaayitvaID"].ToString() != "")
                    {
                        hdnSwayamsevakDaayitvaID.Value = dr["SwayamsevakDaayitvaID"].ToString();

                        int DaayitvaForID = Convert.ToInt32(dr["DaayitvaForID"].ToString());

                        ddlDaayitvaFor.SelectedValue = DaayitvaForID.ToString();

                        if (dr["GatividhiID"] != DBNull.Value && dr["GatividhiID"].ToString() != "")
                        {
                            PopulateGatividhi();

                            ddlGatividhi.SelectedValue = dr["GatividhiID"].ToString();
                        }

                        if (dr["AayaamID"] != DBNull.Value && dr["AayaamID"].ToString() != "")
                        {
                            PopulateAayaam();

                            ddlAayaam.SelectedValue = dr["AayaamID"].ToString();
                        }

                        int LevelID = Convert.ToInt32(dr["LevelID"].ToString());

                        PopulateGeoLevels();

                        ddlDaayitvaLevel.SelectedValue = LevelID.ToString();

                        PopulateLevelName(LevelID);

                        ddlDaayitvaLevelName.SelectedValue = dr["DaayitvaGeoUnitID"].ToString();

                        int DaayitvaID = Convert.ToInt32(dr["DaayitvaID"].ToString());

                        PopulateDaayitvaName(DaayitvaForID);

                        ddlDaayitvaName.SelectedValue = DaayitvaID.ToString();

                        string ParentBhaagID = dr["DaayitvaBhaagID"].ToString();
                        string ParentNagarID = dr["DaayitvaNagarID"].ToString();
                        string ParentMandalID = dr["DaayitvaMandalID"].ToString();
                        string ParentGraamID = dr["DaayitvaGraamID"].ToString();
                        string ParentVastiID = dr["DaayitvaVastiID"].ToString();

                        if (LevelID < 7) //Nagar
                        {
                            PopulateBhaag(ddlDaayitvaBhaag);

                            ddlDaayitvaBhaag.SelectedValue = ParentBhaagID;
                        }

                        if (LevelID < 6) //Mandal or Vasti
                        {
                            PopulateNagar(Convert.ToInt32(ParentBhaagID), ddlDaayitvaNagar);

                            ddlDaayitvaNagar.SelectedValue = ParentNagarID;
                        }

                        if (LevelID < 4) //Graam
                        {
                            if (ParentMandalID != "")
                            {
                                PopulateMandal(Convert.ToInt32(ParentNagarID), ddlDaayitvaMandal);

                                ddlDaayitvaMandal.SelectedValue = ParentMandalID;
                            }
                        }

                        if (LevelID < 2)
                        {
                            if (ParentVastiID != "")
                            {
                                PopulateVasti(Convert.ToInt32(ParentNagarID), ddlDaayitvaVasti);

                                ddlDaayitvaVasti.SelectedValue = ParentVastiID;
                            }

                            if (ParentGraamID != "")
                            {
                                PopulateGraam(Convert.ToInt32(ParentMandalID), ddlDaayitvaGraam);

                                ddlDaayitvaGraam.SelectedValue = ParentGraamID;
                            }
                        }

                        txtStartYear.Text = dr["StartYear"].ToString();
                        txtEndYear.Text = dr["EndYear"] == DBNull.Value ? "" : dr["EndYear"].ToString();

                        chkIsCurrent.Checked = Convert.ToBoolean(dr["IsCurrent"].ToString());
                    }
                }
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            mltView.SetActiveView(vwSearch);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                int LinkedGeoUnitID = 0;

                if (ddlNiwasGraam.Items.Count > 0)
                {
                    LinkedGeoUnitID = Convert.ToInt32(ddlNiwasGraam.SelectedValue);
                }
                else
                {
                    LinkedGeoUnitID = Convert.ToInt32(ddlNiwasVasti.SelectedValue);
                }

                SwayamsevakBAL swayamsevak = new SwayamsevakBAL();
                swayamsevak.SwayamsevakID = Convert.ToInt32(hdnCurrentSwayamsevakID.Value);
                swayamsevak.Fullname = txtFullName.Text.Trim();
                swayamsevak.MobileNumber = txtMobileNo.Text.Trim();
                swayamsevak.EmailID = txtEmailId.Text.Trim();
                swayamsevak.PraantID = (Int32)UserDetails.PraantID;
                swayamsevak.LinkedGeoUnitID = LinkedGeoUnitID;
                swayamsevak.LinkedShaakhaaID = ddlShakhaName.SelectedValue != null && ddlShakhaName.SelectedValue != "" ? Convert.ToInt32(ddlShakhaName.SelectedValue) : 0;
                swayamsevak.CanUseApp = chkCanUseApp.Checked;

                //if (ddlDaayitvaFor.SelectedValue != null && ddlDaayitvaFor.SelectedValue != "" && ddlDaayitvaFor.SelectedValue != "0")
                //{
                //    swayamsevak.objSwayamsevakDaayitva = new SwayamsevakDaayitva();
                //    swayamsevak.objSwayamsevakDaayitva.DaayitvaForID = Convert.ToInt32(ddlDaayitvaFor.SelectedValue);
                //    swayamsevak.objSwayamsevakDaayitva.LevelID = ddlDaayitvaLevel.SelectedValue != null && ddlDaayitvaLevel.SelectedValue != "" ? Convert.ToInt32(ddlDaayitvaLevel.SelectedValue) : 0;
                //    swayamsevak.objSwayamsevakDaayitva.DaayitvaGeoUnitID = ddlDaayitvaLevelName.SelectedValue != null && ddlDaayitvaLevelName.SelectedValue != "" ? Convert.ToInt32(ddlDaayitvaLevelName.SelectedValue) : 0;
                //    swayamsevak.objSwayamsevakDaayitva.DaayitvaID = ddlDaayitvaName.SelectedValue != null && ddlDaayitvaName.SelectedValue != "" ? Convert.ToInt32(ddlDaayitvaName.SelectedValue) : 0;
                //    swayamsevak.objSwayamsevakDaayitva.StartYear = txtStartYear.Text.Trim() == "" ? null : (Int32?)Convert.ToInt32(txtStartYear.Text);
                //    swayamsevak.objSwayamsevakDaayitva.EndYear = txtEndYear.Text.Trim() == "" ? null : (Int32?)Convert.ToInt32(txtEndYear.Text);
                //    swayamsevak.objSwayamsevakDaayitva.GatividhiID = ddlGatividhi.SelectedValue != null && ddlGatividhi.SelectedValue != "" ? Convert.ToInt32(ddlGatividhi.SelectedValue) : 0;
                //    swayamsevak.objSwayamsevakDaayitva.AayaamID = ddlAayaam.SelectedValue != null && ddlAayaam.SelectedValue != "" ? Convert.ToInt32(ddlAayaam.SelectedValue) : 0;
                //    swayamsevak.objSwayamsevakDaayitva.SanghaPreritSansthaaID = ddlSanghaSanstha.SelectedValue != null && ddlSanghaSanstha.SelectedValue != "" ? Convert.ToInt32(ddlSanghaSanstha.SelectedValue) : 0;
                //    swayamsevak.objSwayamsevakDaayitva.SocialOrganizationName = txtOtherSocialOrg.Text;
                //    swayamsevak.objSwayamsevakDaayitva.OtherDesignation = txtDesignation.Text;
                //    swayamsevak.objSwayamsevakDaayitva.OtherRemark = txtRemarks.Text;
                //    swayamsevak.objSwayamsevakDaayitva.IsCurrent = chkIsCurrent.Checked;

                //    string strAreaOfOpr = "";

                //    if (chklstOrgArea.Items.Count > 0)
                //    {
                //        foreach (ListItem li in chklstOrgArea.Items)
                //        {
                //            if (li.Selected)
                //            {
                //                strAreaOfOpr += li.Value + ", ";
                //            }
                //        }
                //        strAreaOfOpr = strAreaOfOpr.Trim().Substring(0, strAreaOfOpr.Length - 1);
                //    }

                //    swayamsevak.objSwayamsevakDaayitva.AreaOfOperationIDs = strAreaOfOpr;
                //    swayamsevak.objSwayamsevakDaayitva.MainAreaOfOperationID = 0;
                //}

                int NewSwayamsevakID = SwayamsevakDAL.SaveSwayamsevakBasicInfo(swayamsevak, UserID: UserDetails.UserID);

                if (NewSwayamsevakID == -12)
                {
                    ErrorMessage = "Mobile number is already used.";
                }
                else
                {

                    if (ddlDaayitvaFor.SelectedValue != null && ddlDaayitvaFor.SelectedValue != "" && ddlDaayitvaFor.SelectedValue != "0")
                    {
                        SwayamsevakDaayitvaBAL objSwayamsevakDaayitva = new SwayamsevakDaayitvaBAL();
                        objSwayamsevakDaayitva.SwayamsevakID = NewSwayamsevakID;
                        objSwayamsevakDaayitva.DaayitvaForID = Convert.ToInt32(ddlDaayitvaFor.SelectedValue);
                        objSwayamsevakDaayitva.LevelID = ddlDaayitvaLevel.SelectedValue != null && ddlDaayitvaLevel.SelectedValue != "" ? Convert.ToInt32(ddlDaayitvaLevel.SelectedValue) : 0;
                        objSwayamsevakDaayitva.DaayitvaGeoUnitID = ddlDaayitvaLevelName.SelectedValue != null && ddlDaayitvaLevelName.SelectedValue != "" ? Convert.ToInt32(ddlDaayitvaLevelName.SelectedValue) : 0;
                        objSwayamsevakDaayitva.DaayitvaID = ddlDaayitvaName.SelectedValue != null && ddlDaayitvaName.SelectedValue != "" ? Convert.ToInt32(ddlDaayitvaName.SelectedValue) : 0;
                        objSwayamsevakDaayitva.StartYear = txtStartYear.Text.Trim() == "" ? null : (Int32?)Convert.ToInt32(txtStartYear.Text);
                        objSwayamsevakDaayitva.EndYear = txtEndYear.Text.Trim() == "" ? null : (Int32?)Convert.ToInt32(txtEndYear.Text);
                        objSwayamsevakDaayitva.GatividhiID = ddlGatividhi.SelectedValue != null && ddlGatividhi.SelectedValue != "" ? Convert.ToInt32(ddlGatividhi.SelectedValue) : 0;
                        objSwayamsevakDaayitva.AayaamID = ddlAayaam.SelectedValue != null && ddlAayaam.SelectedValue != "" ? Convert.ToInt32(ddlAayaam.SelectedValue) : 0;
                        objSwayamsevakDaayitva.SanghaPreritSansthaaID = ddlSanghaSanstha.SelectedValue != null && ddlSanghaSanstha.SelectedValue != "" ? Convert.ToInt32(ddlSanghaSanstha.SelectedValue) : 0;
                        objSwayamsevakDaayitva.SocialOrganizationName = txtOtherSocialOrg.Text;
                        objSwayamsevakDaayitva.OtherDesignation = txtDesignation.Text;
                        objSwayamsevakDaayitva.OtherRemark = txtRemarks.Text;
                        objSwayamsevakDaayitva.IsCurrent = chkIsCurrent.Checked;

                        string strAreaOfOpr = "";

                        if (chklstOrgArea.Items.Count > 0)
                        {
                            foreach (ListItem li in chklstOrgArea.Items)
                            {
                                if (li.Selected)
                                {
                                    strAreaOfOpr += li.Value + ", ";
                                }
                            }
                            strAreaOfOpr = strAreaOfOpr.Trim().Substring(0, strAreaOfOpr.Length - 1);
                        }

                        objSwayamsevakDaayitva.AreaOfOperationIDs = strAreaOfOpr;
                        objSwayamsevakDaayitva.MainAreaOfOperationID = 0;

                        SwayamsevakDAL.SaveSwayamsevakDaayitva(objSwayamsevakDaayitva, UserID: UserDetails.UserID);

                        ErrorMessage = "Data Saved Successfully";
                    }

                }

            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetEditForm();
        }

        protected void btnOtherInfo_Click(object sender, EventArgs e)
        {
            Response.Redirect("SwayamsevakOtherInfo");
        }

        protected void btnSanghShikshan_Click(object sender, EventArgs e)
        {
            Response.Redirect("SwayamsevakSanghShikshan");
        }

        protected void btnGhoshVishay_Click(object sender, EventArgs e)
        {
            Response.Redirect("SwayamsevakGhoshVishay");
        }

        protected void btnOccupation_Click(object sender, EventArgs e)
        {
            Response.Redirect("SwayamsevakOccupation");
        }
    }
}