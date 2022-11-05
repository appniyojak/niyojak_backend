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
    public partial class GeoLevel : BaseClass
    {
        #region Event_Handlers
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    string[] SearchCriteria = Session["SearchLevel"] == null ? null : Session["SearchLevel"].ToString().Split('|');
                    if (SearchCriteria != null)
                    {
                        txtSearchGeoLevels.Text = hdnSearchLevelName.Value = SearchCriteria[0];
                        hdnSearchGeoLevelsID.Value = SearchCriteria[1];
                        hdnPageNo.Value = SearchCriteria[2];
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
                Session["SearchLevel"] = hdnSearchLevelName.Value + "|" + hdnSearchGeoLevelsID.Value + "|" + hdnPageNo.Value;
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnAddLevel_Click(object sender, EventArgs e)
        {
            try
            {
                mtlMainView.SetActiveView(EdtView);
                LevelHeader.Visible = dvLevelButtons.Visible = true;
                LevelHeader.InnerText = "New Geo-Level";
                hdnCurrentLevelID.Value = "0";
                ClearControlsOfPanel();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdLevel_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditLevel")
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    mtlMainView.SetActiveView(EdtView);
                    LevelHeader.Visible = dvLevelButtons.Visible = true;
                    LevelHeader.InnerText = "Edit Geo-Level";
                    hdnCurrentLevelID.Value = grdLevel.DataKeys[gvr.RowIndex]["LevelID"].ToString();
                    ClearControlsOfPanel();
                    PopulateDetails();
                }
                if (e.CommandName == "DeleteLevel")
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    mtlMainView.SetActiveView(SearchView);
                    int Id = Convert.ToInt32(grdLevel.DataKeys[gvr.RowIndex]["LevelID"]);
                    LevelMasterDAL.DeactivateGeoLevels(Id, UserDetails.UserID, UserDetails.PraantID);
                    PopulateGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdLevel_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                grdLevel.PageIndex = e.NewPageIndex;
                hdnPageNo.Value = e.NewPageIndex.ToString();
                PopulateGrid();
                Session["SearchLocation"] = hdnSearchLevelName.Value + "|" + hdnSearchGeoLevelsID.Value + "|" + hdnPageNo.Value;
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
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                LevelMasterBAL level = new LevelMasterBAL();

                level.LevelID = Convert.ToInt32(hdnCurrentLevelID.Value);
                level.LevelName = txtLevelName.Text.Trim().Equals("") ? null : txtLevelName.Text.Trim();
                level.Hierarchy = txtHierarchy.Text.Trim().Equals("") ? null : (int?)Convert.ToInt32(txtHierarchy.Text);
                level.IsActive = chkpIsActive.Checked;

                hdnCurrentLevelID.Value = LevelMasterDAL.SaveGeoLevel(level, UserDetails.UserID, UserDetails.PraantID).ToString();
                ErrorMessage = "Data Saved Successfully";
                PopulateGrid();
                LevelHeader.InnerText = "Edit Geo-Level";
                PopulateDetails();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnCurrentLevelID.Value != "0" && hdnCurrentLevelID.Value != "")
                    PopulateDetails();
                else
                    ClearControlsOfPanel();
                mtlMainView.SetActiveView(EdtView);
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        } 
        #endregion

        #region Methods
        protected void PopulateGrid()
        {
            DataTable dt = LevelMasterDAL.GetGeoLevelsForGrid(
                            LevelID: hdnSearchGeoLevelsID.Value.Equals("") || hdnSearchGeoLevelsID.Value.Equals("0") ? null : (int?)Convert.ToInt32(hdnSearchGeoLevelsID.Value)
                            , pageNo: Convert.ToInt32(hdnPageNo.Value) + 1
                            , pageSize: grdLevel.PageSize
                            , isActive: true
                            , PraantID: UserDetails.PraantID);

            if (dt.Rows.Count > 0)
                grdLevel.VirtualItemCount = Convert.ToInt32(dt.Rows[0]["TotalRows"]);

            grdLevel.DataSource = dt;
            grdLevel.PageIndex = Convert.ToInt32(hdnPageNo.Value);
            grdLevel.DataBind();
        }

        protected void ClearControlsOfPanel()
        {
            txtHierarchy.Text = txtLevelName.Text = "";
            chkpIsActive.Checked = true;
        }

        protected void PopulateDetails()
        {
            DataTable dt = LevelMasterDAL.GetGeoLevelDetails((Int32)UserDetails.PraantID, LevelID: Convert.ToInt32(hdnCurrentLevelID.Value));
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                txtLevelName.Text = dr["LevelName"].ToString();
                txtHierarchy.Text = dr["Hierarchy"].ToString();
                chkpIsActive.Checked = dr["IsActive"].ToString() == "" || dr["IsActive"].ToString() == "0" ? false : true;
            }
            else
                ErrorMessage = "Record not found";
        }

        #endregion
    }
}