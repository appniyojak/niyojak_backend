using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class GeoUnit : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    PopulateDropDowns();
                    string[] SearchCriteria = Session["SearchGeoUnit"] == null ? null : Session["SearchGeoUnit"].ToString().Split('|');
                    if (SearchCriteria != null)
                    {
                        ddlSearchBhaag.SelectedValue = SearchCriteria[0];
                        ddlSearchNagar.SelectedValue = SearchCriteria[1];
                        ddlSearchShahar.SelectedValue = SearchCriteria[2];
                        ddlSearchMandal.SelectedValue = SearchCriteria[3];
                        rblLevel.SelectedValue = SearchCriteria[4];
                        hdnPageNo.Value = SearchCriteria[5];
                        PopulateGrid();
                    }
                    mtlMainView.SetActiveView(SearchView);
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
                Session["SearchGeoUnit"] = ddlSearchBhaag.SelectedValue + "|" +
                                            ddlSearchNagar.SelectedValue + "|" + ddlSearchShahar.SelectedValue + "|" + ddlSearchMandal.SelectedValue + "|" +
                                            rblLevel.SelectedValue + "|" + hdnPageNo.Value;
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnAddGeoUnit_Click(object sender, EventArgs e)
        {
            try
            {
                mtlMainView.SetActiveView(EdtView);
                GeoUnitHeader.Visible = true;
                GeoUnitHeader.InnerText = "Geo-Unit Maintenance";
                hdnCurrentGeoUnitID.Value = "0";
                ClearControlsOfPanel();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallMyFunction", "GetParents()", true);
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdGeoUnit_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditGeoUnit")
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    mtlMainView.SetActiveView(EdtView);
                    GeoUnitHeader.Visible = dvDaayitvaButtons.Visible = true;
                    GeoUnitHeader.InnerText = "Geo-Unit Maintenance";
                    hdnCurrentGeoUnitID.Value = grdGeoUnit.DataKeys[gvr.RowIndex]["GeoUnitID"].ToString();
                    ClearControlsOfPanel();
                    PopulateDetails();
                }
                if (e.CommandName == "DeleteGeoUnit")
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    mtlMainView.SetActiveView(SearchView);
                    int Id = Convert.ToInt32(grdGeoUnit.DataKeys[gvr.RowIndex]["GeoUnitID"]);
                    GeoUnitDAL.DeactivateGeoUnitMaster(Id, UserDetails.UserID, UserDetails.PraantID);
                    PopulateGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdGeoUnit_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                grdGeoUnit.PageIndex = e.NewPageIndex;
                hdnPageNo.Value = e.NewPageIndex.ToString();
                PopulateGrid();
                Session["SearchGeoUnit"] = ddlSearchBhaag.SelectedValue + "|" +
                                            ddlSearchNagar.SelectedValue + "|" + ddlSearchShahar.SelectedValue + "|" + ddlSearchMandal.SelectedValue + "|" +
                                            rblLevel.SelectedValue + "|" + hdnPageNo.Value;
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnBackMod2_Click(object sender, EventArgs e)
        {
            ClearControlsOfPanel();
            mtlMainView.SetActiveView(SearchView);
            PopulateGrid();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                GeoUnitBAL geoUnit = new GeoUnitBAL();

                //string Hierarchy = ddlLevel.SelectedValue.Equals("0") ? null : ddlLevel.SelectedItem.Text;

                geoUnit.GeoUnitID = Convert.ToInt32(hdnCurrentGeoUnitID.Value);
                geoUnit.GeoUnitName = txtGeoUnitName.Text.Trim().Equals("") ? null : txtGeoUnitName.Text.Trim();
                geoUnit.LevelID = ddlLevel.SelectedValue.Equals("0") ? null : (int?)Convert.ToInt32(ddlLevel.SelectedValue.Split('~')[0]);
                geoUnit.DisplaySequence = txtDisplaySequence.Text.Trim().Equals("") ? null : (int?)Convert.ToInt32(txtDisplaySequence.Text);
                geoUnit.HasGraaminKshetra = chkGraminKshetra.Checked;
                geoUnit.ParentBhaagID = (hdnBhaag.Value == "" || hdnBhaag.Value == "0" ? null : (int?)Convert.ToInt32(hdnBhaag.Value));
                geoUnit.ParentNagarID = (hdnNagar.Value == "" || hdnNagar.Value == "0" ? null : (int?)Convert.ToInt32(hdnNagar.Value));
                geoUnit.ParentShaharID = (hdnShahar.Value == "" || hdnShahar.Value == "0" ? null : (int?)Convert.ToInt32(hdnShahar.Value));
                geoUnit.ParentMandalID = (hdnMandal.Value == "" || hdnMandal.Value == "0" ? null : (int?)Convert.ToInt32(hdnMandal.Value));
                geoUnit.ParentGraamID = (hdnGraam.Value == "" || hdnGraam.Value == "0" ? null : (int?)Convert.ToInt32(hdnGraam.Value));
                geoUnit.ParentVastiID = (hdnVasti.Value == "" || hdnVasti.Value == "0" ? null : (int?)Convert.ToInt32(hdnVasti.Value));

                geoUnit.IsActive = chkpIsActive.Checked;

                hdnCurrentGeoUnitID.Value = GeoUnitDAL.SaveGeoUnitMaster(geoUnit, UserDetails.UserID, UserDetails.PraantID).ToString();
                ErrorMessage = "Data Saved Successfully";
                //PopulateGrid();
                //PopulateDropDowns();
                GeoUnitHeader.InnerText = "Geo-Unit Maintenance";
                PopulateDetails();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallMyFunction", "GetChild()", true);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnCurrentGeoUnitID.Value != "0" && hdnCurrentGeoUnitID.Value != "")
                    PopulateDetails();
                else
                    ClearControlsOfPanel();
                mtlMainView.SetActiveView(EdtView);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallMyFunction", "GetParents()", true);
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }


        #region Methods
        protected void PopulateDropDowns()
        {
            DataTable dtLevel = LevelMasterDAL.GetGeoLevelDetails(PraantID: (int)UserDetails.PraantID, type: "GeoUnit", isActive: true);
            //DataTable rblData = dtLevel.Copy();

            rblLevel.Items.Clear();
            rblLevel.AppendDataBoundItems = true;
            rblLevel.DataSource = dtLevel.Select("LevelID<7").CopyToDataTable<DataRow>();
            rblLevel.DataTextField = "LevelName";
            rblLevel.DataValueField = "LevelID";
            rblLevel.DataBind();

            ddlLevel.Items.Clear();
            ddlLevel.AppendDataBoundItems = true;
            ddlLevel.Items.Add(new ListItem("Select", "0"));
            ddlLevel.DataSource = dtLevel;
            ddlLevel.DataTextField = "LevelName";
            ddlLevel.DataValueField = "LevelID";
            ddlLevel.DataBind();

            //ddlMahaNagar.Items.Clear();
            //ddlMahaNagar.AppendDataBoundItems = true;
            //ddlMahaNagar.Items.Add(new ListItem("Select", "0"));
            //ddlMahaNagar.DataSource = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Mahaanagar", isActive: true); ;
            //ddlMahaNagar.DataTextField = "GeoUnitName";
            //ddlMahaNagar.DataValueField = "GeoUnitID";
            //ddlMahaNagar.DataBind();

            ddlSearchBhaag.Items.Clear();
            ddlSearchBhaag.AppendDataBoundItems = true;
            ddlSearchBhaag.Items.Add(new ListItem("Select", "0"));
            ddlSearchBhaag.DataSource = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Bhaag", isActive: true);
            ddlSearchBhaag.DataTextField = "GeoUnitName";
            ddlSearchBhaag.DataValueField = "GeoUnitID";
            ddlSearchBhaag.DataBind();

            ddlSearchNagar.Items.Clear();
            ddlSearchNagar.AppendDataBoundItems = true;
            ddlSearchNagar.Items.Add(new ListItem("Select", "0"));
            ddlSearchNagar.DataSource = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Nagar", isActive: true);
            ddlSearchNagar.DataTextField = "GeoUnitName";
            ddlSearchNagar.DataValueField = "GeoUnitID";
            ddlSearchNagar.DataBind();

            ddlSearchShahar.Items.Clear();
            ddlSearchShahar.AppendDataBoundItems = true;
            ddlSearchShahar.Items.Add(new ListItem("Select", "0"));
            ddlSearchShahar.DataSource = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Shahar", isActive: true);
            ddlSearchShahar.DataTextField = "GeoUnitName";
            ddlSearchShahar.DataValueField = "GeoUnitID";
            ddlSearchShahar.DataBind();

            ddlSearchMandal.Items.Clear();
            ddlSearchMandal.AppendDataBoundItems = true;
            ddlSearchMandal.Items.Add(new ListItem("Select", "0"));
            ddlSearchMandal.DataSource = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Mandal", isActive: true);
            ddlSearchMandal.DataTextField = "GeoUnitName";
            ddlSearchMandal.DataValueField = "GeoUnitID";
            ddlSearchMandal.DataBind();
        }

        protected void PopulateGrid()
        {
            DataTable dt = GeoUnitDAL.GetGeoUnitMasterForGrid(
                UserID: UserDetails.UserID, GeoUnitID: null, GeoUnitName: null
            , LevelID: rblLevel.SelectedValue == null || rblLevel.SelectedValue == "" ? null : (int?)Convert.ToInt32(rblLevel.SelectedValue)
            , ParentBhaagID: ddlSearchBhaag.SelectedValue.Equals("0") ? null : (int?)Convert.ToInt32(ddlSearchBhaag.SelectedValue)
            , ParentShaharID: ddlSearchShahar.SelectedValue.Equals("0") ? null : (int?)Convert.ToInt32(ddlSearchShahar.SelectedValue)
            , ParentNagarID: ddlSearchNagar.SelectedValue.Equals("0") ? null : (int?)Convert.ToInt32(ddlSearchNagar.SelectedValue)
            , ParentMandalID: ddlSearchMandal.SelectedValue.Equals("0") ? null : (int?)Convert.ToInt32(ddlSearchMandal.SelectedValue)
            , ParentGraamID: null
            , ParentVastiID: null
            , isActive: true, pageNo: Convert.ToInt32(hdnPageNo.Value) + 1, pageSize: grdGeoUnit.PageSize
            , PraantID: UserDetails.PraantID);

            if (dt.Rows.Count > 0)
                grdGeoUnit.VirtualItemCount = Convert.ToInt32(dt.Rows[0]["TotalRows"]);

            grdGeoUnit.DataSource = dt;
            grdGeoUnit.DataBind();
            grdGeoUnit.PageIndex = Convert.ToInt32(hdnPageNo.Value);
        }

        protected void ClearControlsOfPanel()
        {
            txtDisplaySequence.Text = txtGeoUnitName.Text = "";
            ddlLevel.SelectedValue = hdnBhaag.Value = hdnShahar.Value = hdnNagar.Value =
                hdnMandal.Value = hdnGraam.Value = hdnVasti.Value = "0";
            chkpIsActive.Checked = true;
            chkGraminKshetra.Checked = false;
            ddlLevel.Enabled = ddlBhaag.Enabled = ddlNagar.Enabled = ddlShahar.Enabled = ddlMandal.Enabled = ddlGraam.Enabled = ddlVasti.Enabled = true;
        }

        protected void PopulateDetails()
        {
            //PopulateDropDowns();
            DataTable dt = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: (Int32)UserDetails.PraantID, GeoUnitID: Convert.ToInt32(hdnCurrentGeoUnitID.Value), 
                isActive: true);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                txtGeoUnitName.Text = dr["GeoUnitName"].ToString();
                ddlLevel.SelectedValue = dr["LevelID"].ToString() == "" ? "0" : dr["LevelID"].ToString();
                txtDisplaySequence.Text = dr["DisplaySequence"].ToString();
                //ddlMahaNagar.SelectedValue = dr["ParentMahaanagarID"].ToString() == "" ? "0" : dr["ParentMahaanagarID"].ToString();
                //hdnMahaNagar.Value= dr["ParentMahaanagarID"].ToString() == "" ? "0" : dr["ParentMahaanagarID"].ToString(); 

                //hdnVibhaag.Value = dr["ParentVibhaagID"].ToString() == "" ? "0" : dr["ParentVibhaagID"].ToString();
                //ddlVibhaag.SelectedValue = dr["ParentVibhaagID"].ToString() == "" ? "0" : dr["ParentVibhaagID"].ToString();
                hdnBhaag.Value = dr["ParentBhaagID"].ToString() == "" ? "0" : dr["ParentBhaagID"].ToString();
                hdnNagar.Value = dr["ParentNagarID"].ToString() == "" ? "0" : dr["ParentNagarID"].ToString();
                hdnShahar.Value = dr["ParentShaharID"].ToString() == "" ? "0" : dr["ParentShaharID"].ToString();
                hdnMandal.Value = dr["ParentMandalID"].ToString() == "" ? "0" : dr["ParentMandalID"].ToString();
                hdnGraam.Value = dr["ParentGraamID"].ToString() == "" ? "0" : dr["ParentGraamID"].ToString();
                hdnVasti.Value = dr["ParentVastiID"].ToString() == "" ? "0" : dr["ParentVastiID"].ToString();

                ddlBhaag.SelectedValue = dr["ParentBhaagID"].ToString() == "" ? "0" : dr["ParentBhaagID"].ToString();
                ddlNagar.SelectedValue = dr["ParentNagarID"].ToString() == "" ? "0" : dr["ParentNagarID"].ToString();
                ddlShahar.SelectedValue = dr["ParentShaharID"].ToString() == "" ? "0" : dr["ParentShaharID"].ToString();
                ddlMandal.SelectedValue = dr["ParentMandalID"].ToString() == "" ? "0" : dr["ParentMandalID"].ToString();
                ddlGraam.SelectedValue = dr["ParentGraamID"].ToString() == "" ? "0" : dr["ParentGraamID"].ToString();
                ddlVasti.SelectedValue = dr["ParentVastiID"].ToString() == "" ? "0" : dr["ParentVastiID"].ToString();
                chkGraminKshetra.Checked = dr["HasGraaminKshetra"].ToString() == "" 
                    || dr["HasGraaminKshetra"].ToString() == "0" 
                    || dr["HasGraaminKshetra"].ToString() == "False"
                    || dr["HasGraaminKshetra"].ToString() == "false" ? false : true;
                chkpIsActive.Checked = dr["IsActive"].ToString() == "" || dr["IsActive"].ToString() == "0" ? false : true;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallMyFunction", "GetChild()", true);
                ddlLevel.Enabled = false;
            }
            else
                ErrorMessage = "Record not found";
        }
        #endregion
    }
}