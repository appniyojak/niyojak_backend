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
    public partial class Daayitva : BaseClass
    {
        #region Event_Handlers
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    PopulateDropDowns();
                    string[] SearchCriteria = Session["SearchDaayitva"] == null ? null : Session["SearchDaayitva"].ToString().Split('|');
                    if (SearchCriteria != null)
                    {
                        txtSearchDaayitvaName.Text = SearchCriteria[0];
                        ddlSearchDaayitvaFor.SelectedValue = SearchCriteria[1];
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
                Session["SearchDaayitva"] = txtSearchDaayitvaName.Text + "|" + ddlSearchDaayitvaFor.SelectedValue + "|" + hdnPageNo.Value;
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnAddDaayitva_Click(object sender, EventArgs e)
        {
            try
            {
                mtlMainView.SetActiveView(EdtView);
                DaayitvaHeader.Visible = dvDaayitvaButtons.Visible = true;
                DaayitvaHeader.InnerText = "New Daayitva";
                hdnCurrentDaayitvaID.Value = "0";
                ClearControlsOfPanel();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdDaayitva_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditDaayitva")
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    mtlMainView.SetActiveView(EdtView);
                    DaayitvaHeader.Visible = dvDaayitvaButtons.Visible = true;
                    DaayitvaHeader.InnerText = "Edit Daayitva";
                    hdnCurrentDaayitvaID.Value = grdDaayitva.DataKeys[gvr.RowIndex]["DaayitvaID"].ToString();
                    ClearControlsOfPanel();
                    PopulateDetails();
                }
                if (e.CommandName == "DeleteDaayitva")
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    mtlMainView.SetActiveView(SearchView);
                    int Id = Convert.ToInt32(grdDaayitva.DataKeys[gvr.RowIndex]["DaayitvaID"]);
                    DaayitvaMasterDAL.DeactivateDaayitvaMaster(Id, UserDetails.UserID, UserDetails.PraantID);
                    PopulateGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdDaayitva_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                grdDaayitva.PageIndex = e.NewPageIndex;
                hdnPageNo.Value = e.NewPageIndex.ToString();
                PopulateGrid();
                Session["SearchDaayitva"] = txtSearchDaayitvaName.Text + "|" + ddlSearchDaayitvaFor.SelectedValue + "|" + hdnPageNo.Value;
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
                DaayitvaMasterBAL daayitva = new DaayitvaMasterBAL();

                daayitva.DaayitvaID = Convert.ToInt32(hdnCurrentDaayitvaID.Value);
                daayitva.DaayitvaName = txtDaayitvaName.Text.Trim().Equals("") ? null : txtDaayitvaName.Text.Trim();
                daayitva.DaayitvaForID = ddlDaayitvaFor.SelectedValue.Equals("0") ? null : (int?)Convert.ToInt32(ddlDaayitvaFor.SelectedValue);
                daayitva.IsPravaasiDaayitva = chkpIsPravaasiDaayitva.Checked;
                daayitva.IsActive = chkpIsActive.Checked;

                hdnCurrentDaayitvaID.Value = DaayitvaMasterDAL.SaveDaayitvaMaster(daayitva, UserDetails.UserID, UserDetails.PraantID).ToString();
                ErrorMessage = "Data Saved Successfully";
                PopulateGrid();
                DaayitvaHeader.InnerText = "Edit Daayitva";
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
                if (hdnCurrentDaayitvaID.Value != "0" && hdnCurrentDaayitvaID.Value != "")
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
        protected void PopulateDropDowns()
        {
            ddlSearchDaayitvaFor.Items.Clear();
            ddlSearchDaayitvaFor.AppendDataBoundItems = true;
            ddlSearchDaayitvaFor.Items.Add(new ListItem("Select", "0"));
            ddlSearchDaayitvaFor.DataSource = CacheMaster.GetStatics("DaayitvaFor");
            ddlSearchDaayitvaFor.DataTextField = "CodeForDisplay";
            ddlSearchDaayitvaFor.DataValueField = "StaticID";
            ddlSearchDaayitvaFor.DataBind();

            ddlDaayitvaFor.Items.Clear();
            ddlDaayitvaFor.AppendDataBoundItems = true;
            ddlDaayitvaFor.Items.Add(new ListItem("Select", "0"));
            ddlDaayitvaFor.DataSource = CacheMaster.GetStatics("DaayitvaFor");
            ddlDaayitvaFor.DataTextField = "CodeForDisplay";
            ddlDaayitvaFor.DataValueField = "StaticID";
            ddlDaayitvaFor.DataBind();

        }

        protected void PopulateGrid()
        {
            DataTable dt = DaayitvaMasterDAL.GetDaayitvaMasterForGrid(
                            DaayitvaName: txtSearchDaayitvaName.Text.Trim().Equals("") ? null : txtSearchDaayitvaName.Text
                            , DaayitvaForID: ddlSearchDaayitvaFor.SelectedValue.Equals("0") ? null : (int?)Convert.ToInt32(ddlSearchDaayitvaFor.SelectedValue)
                            , pageNo: Convert.ToInt32(hdnPageNo.Value) + 1
                            , pageSize: grdDaayitva.PageSize
                            , isActive: true
                            , PraantID: UserDetails.PraantID);

            if (dt.Rows.Count > 0)
                grdDaayitva.VirtualItemCount = Convert.ToInt32(dt.Rows[0]["TotalRows"]);

            grdDaayitva.DataSource = dt;
            grdDaayitva.PageIndex = Convert.ToInt32(hdnPageNo.Value);
            grdDaayitva.DataBind();
        }

        protected void ClearControlsOfPanel()
        {
            txtDaayitvaName.Text = "";
            ddlDaayitvaFor.SelectedValue = "0";
            chkpIsActive.Checked = true;
            chkpIsPravaasiDaayitva.Checked = false;
        }

        protected void PopulateDetails()
        {
            DataTable dt = DaayitvaMasterDAL.GetDaayitvaMasterDetails((Int32)UserDetails.PraantID, DaayitvaID: Convert.ToInt32(hdnCurrentDaayitvaID.Value));
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                txtDaayitvaName.Text = dr["DaayitvaName"].ToString();
                ddlDaayitvaFor.SelectedValue = dr["DaayitvaForID"].ToString() == "" ? "0" : dr["DaayitvaForID"].ToString();
                chkpIsPravaasiDaayitva.Checked = dr["IsPravaasiDaayitva"].ToString() == "" || dr["IsPravaasiDaayitva"].ToString() == "0" ? false : true;
                chkpIsActive.Checked = dr["IsActive"].ToString() == "" || dr["IsActive"].ToString() == "0" ? false : true;
            }
            else
                ErrorMessage = "Record not found";
        }

        #endregion
    }
}