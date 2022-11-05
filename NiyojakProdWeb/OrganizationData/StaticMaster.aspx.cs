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
    public partial class StaticMaster : BaseClass
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    populateDropdown();
                    btnAdd.Enabled = UserDetails.AddEnabled;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = (DataTable)ViewState["grid"];

                foreach (GridViewRow gvr in grdStaticMaster.Rows)
                {
                    DropDownList ddlgEntityType = (DropDownList)gvr.FindControl("ddlgEntityType");
                    TextBox txtgCode = (TextBox)gvr.FindControl("txtgCode");
                    TextBox txtgCodeForDisplay = (TextBox)gvr.FindControl("txtgCodeForDisplay");
                    TextBox txtgDescription = (TextBox)gvr.FindControl("txtgDescription");
                    CheckBox chkgIsActive = (CheckBox)gvr.FindControl("chkgIsActive");

                    dt.Rows[gvr.RowIndex]["StaticID"] = Convert.ToInt32(grdStaticMaster.DataKeys[gvr.RowIndex].Value);
                    dt.Rows[gvr.RowIndex]["EntityType"] = ddlgEntityType.SelectedValue == "0" ? DBNull.Value : (object)ddlgEntityType.SelectedValue;
                    dt.Rows[gvr.RowIndex]["Code"] = txtgCode.Text == "" ? DBNull.Value : (object)txtgCode.Text;
                    dt.Rows[gvr.RowIndex]["CodeForDisplay"] = txtgCodeForDisplay.Text == "" ? DBNull.Value : (object)txtgCodeForDisplay.Text;
                    dt.Rows[gvr.RowIndex]["Description"] = txtgDescription.Text == "" ? DBNull.Value : (object)txtgDescription.Text;
                    dt.Rows[gvr.RowIndex]["IsActive"] = chkgIsActive.Checked;

                }

                if (dt == null)
                    dt = CommonUtils.getStaticMasterDT();
                DataRow dr = dt.NewRow();

                dr["StaticID"] = 0;
                dr["EntityType"] = "0";
                dr["Code"] = DBNull.Value;
                dr["CodeForDisplay"] = DBNull.Value;
                dr["Description"] = DBNull.Value;
                dr["IsActive"] = true;

                dt.Rows.Add(dr);
                grdStaticMaster.DataSource = dt;
                grdStaticMaster.DataBind();
                ViewState["grid"] = dt;
                btnSave.Enabled = btnCancel.Enabled = dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdStaticMaster_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DropDownList ddlgEntityType = (DropDownList)e.Row.FindControl("ddlgEntityType");

                    ddlgEntityType.Items.Clear();
                    ddlgEntityType.Items.Add(new ListItem("Select", "0"));
                    ddlgEntityType.AppendDataBoundItems = true;
                    ddlgEntityType.DataSource = StaticMasterDAL.getEntityType();
                    ddlgEntityType.DataTextField = "EntityType";
                    ddlgEntityType.DataValueField = "EntityType";
                    ddlgEntityType.DataBind();

                    ddlgEntityType.SelectedValue = DataBinder.Eval(e.Row.DataItem, "EntityType") == DBNull.Value ? "0" : DataBinder.Eval(e.Row.DataItem, "EntityType").ToString();
                    ddlgEntityType.Enabled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsActive"));

                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = CommonUtils.getStaticMasterDT();

                foreach (GridViewRow gvr in grdStaticMaster.Rows)
                {
                    CheckBox chkgSelect = (CheckBox)gvr.FindControl("chkgSelect");

                    if (chkgSelect.Checked)
                    {
                        DropDownList ddlgEntityType = (DropDownList)gvr.FindControl("ddlgEntityType");
                        TextBox txtgCode = (TextBox)gvr.FindControl("txtgCode");
                        TextBox txtgCodeForDisplay = (TextBox)gvr.FindControl("txtgCodeForDisplay");
                        TextBox txtgDescription = (TextBox)gvr.FindControl("txtgDescription");
                        CheckBox chkgIsActive = (CheckBox)gvr.FindControl("chkgIsActive");

                        DataRow dr = dt.NewRow();

                        dr["StaticID"] = Convert.ToInt32(grdStaticMaster.DataKeys[gvr.RowIndex].Value);
                        dr["EntityType"] = ddlgEntityType.SelectedValue == "0" ? DBNull.Value : (object)ddlgEntityType.SelectedValue;
                        dr["Code"] = txtgCode.Text == "" ? DBNull.Value : (object)txtgCode.Text;
                        dr["CodeForDisplay"] = txtgCodeForDisplay.Text == "" ? DBNull.Value : (object)txtgCodeForDisplay.Text;
                        dr["Description"] = txtgDescription.Text == "" ? DBNull.Value : (object)txtgDescription.Text;
                        dr["IsActive"] = chkgIsActive.Checked;
                        dt.Rows.Add(dr);

                    }
                }
                if (dt.Rows.Count > 0)
                {
                    StaticMasterDAL.saveStaticMaster(dt, UserDetails.UserID);
                    ErrorMessage = "Successfully Saved";
                    PopulateGrid();
                }
                else
                    ErrorMessage = "Please Select Records To Save";
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            PopulateGrid();
        } 
        #endregion

        #region Methods
        protected void PopulateGrid()
        {
            if (ddlSearchEntityType.SelectedValue == "0" && txtSearchCode.Text == "")
            {
                DataTable dt = null;
                grdStaticMaster.DataSource = dt;
                grdStaticMaster.DataBind();
                ViewState["grid"] = dt;
            }
            else
            {
                DataTable dt = StaticMasterDAL.GetStaticsDT(null, ddlSearchEntityType.SelectedValue == "0" ? null : ddlSearchEntityType.SelectedValue, txtSearchCode.Text == "" ? null : txtSearchCode.Text, null);
                grdStaticMaster.DataSource = dt;
                grdStaticMaster.DataBind();
                ViewState["grid"] = dt;
                btnSave.Enabled = dt.Rows.Count > 0;
            }
        }
        protected void populateDropdown()
        {
            ddlSearchEntityType.Items.Clear();
            ddlSearchEntityType.AppendDataBoundItems = true;
            ddlSearchEntityType.Items.Add(new ListItem("Select", "0"));
            ddlSearchEntityType.DataSource = StaticMasterDAL.getEntityType();
            ddlSearchEntityType.DataTextField = "EntityType";
            ddlSearchEntityType.DataValueField = "EntityType";
            ddlSearchEntityType.DataBind();

        }
        #endregion
    }
}