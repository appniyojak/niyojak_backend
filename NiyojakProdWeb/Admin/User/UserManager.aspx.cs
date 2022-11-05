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
    public partial class UserManager : BaseClass
    {
        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    hdnUserID.Value = Request.QueryString["UserID"] == null ? (Session["SelectedUser"] == null ? "0" : Session["SelectedUser"].ToString()) : CommonUtils.Decrypt(Request.QueryString["UserID"], UserDetails.EncryptionKey);
                    if (Convert.ToInt32(hdnUserID.Value) <= 0)
                        Response.Redirect("~/SearchUser");
                    Session["SelectedUser"] = hdnUserID.Value;
                    ung.SetLinks(Convert.ToInt32(hdnUserID.Value), UserDetails.EncryptionKey);
                    ung.EnableLnkbManager = false;

                    DataTable dt = UserMasterDAL.GetUsers((Int32)UserDetails.PraantID, Convert.ToInt32(hdnUserID.Value), null);
                    if (dt.Rows.Count > 0 && dt != null)
                    {
                        PageTitle = dt.Rows[0]["FullNameWithUsername"].ToString();
                        hdnIsActiveUser.Value = dt.Rows[0]["IsActive"].ToString();
                    }
                    PopulateGrid();
                    btnAdd.Enabled = (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #region Button

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateGrid();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = ViewState["grdManagers"] == null ? CommonUtils.GetUserManagerDT() : (DataTable)ViewState["grdManagers"];

                foreach (GridViewRow gvr in grdManagers.Rows)
                {
                    TextBox txtFromDate = (TextBox)gvr.FindControl("txtFromDate");
                    TextBox txtToDate = (TextBox)gvr.FindControl("txtToDate");
                    dt.Rows[gvr.RowIndex]["UserManagerID"] = Convert.ToInt32(grdManagers.DataKeys[gvr.RowIndex].Value);
                    dt.Rows[gvr.RowIndex]["UserID"] = Convert.ToInt32(hdnUserID.Value);
                    dt.Rows[gvr.RowIndex]["ManagerID"] = Convert.ToInt32(((DropDownList)gvr.FindControl("ddlManager")).SelectedValue);
                    dt.Rows[gvr.RowIndex]["FromDate"] = txtFromDate.Text.Trim() == "" ? DBNull.Value : (object)Convert.ToDateTime(txtFromDate.Text.Trim());
                    dt.Rows[gvr.RowIndex]["ToDate"] = txtToDate.Text.Trim() == "" ? DBNull.Value : (object)Convert.ToDateTime(txtToDate.Text.Trim());
                    dt.Rows[gvr.RowIndex]["Comment"] = ((TextBox)gvr.FindControl("txtComment")).Text.Trim();
                    dt.Rows[gvr.RowIndex]["IsActive"] = ((CheckBox)gvr.FindControl("chkIsActive")).Checked;
                }

                DataRow dr = dt.NewRow();

                dr["UserManagerID"] = 0;
                dr["UserID"] = Convert.ToInt32(hdnUserID.Value);
                dr["ManagerID"] = DBNull.Value;
                dr["FromDate"] = DBNull.Value;
                dr["ToDate"] = DBNull.Value;
                dr["Comment"] = null;
                dr["IsActive"] = true;

                dt.Rows.Add(dr);
                grdManagers.DataSource = dt;
                grdManagers.DataBind();
                ViewState["grdManagers"] = dt;
                btnSave.Enabled = dt.Rows.Count > 0 && (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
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
                DataTable dt = CommonUtils.GetUserManagerDT();

                foreach (GridViewRow gvr in grdManagers.Rows)
                {
                    if (((CheckBox)gvr.FindControl("chkgSelect")).Checked)
                    {
                        DataRow dr = dt.NewRow();

                        TextBox txtToDate = (TextBox)gvr.FindControl("txtToDate");
                        dr["UserManagerID"] = Convert.ToInt32(grdManagers.DataKeys[gvr.RowIndex].Value);
                        dr["UserID"] = Convert.ToInt32(hdnUserID.Value);
                        dr["ManagerID"] = Convert.ToInt32(((DropDownList)gvr.FindControl("ddlManager")).SelectedValue);
                        dr["FromDate"] = Convert.ToDateTime(((TextBox)gvr.FindControl("txtFromDate")).Text.Trim());
                        dr["ToDate"] = txtToDate.Text.Trim() == "" ? DBNull.Value : (object)Convert.ToDateTime(txtToDate.Text.Trim());
                        dr["Comment"] = ((TextBox)gvr.FindControl("txtComment")).Text.Trim();
                        dr["IsActive"] = ((CheckBox)gvr.FindControl("chkIsActive")).Checked;

                        dt.Rows.Add(dr);
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    UserMasterDAL.SaveUserManager(dt, UserDetails.UserID, UserDetails.PraantID);
                    PopulateGrid();
                    ErrorMessage = "Successfully Saved";
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.StartsWith("Please enter To Date") || ex.Message.Equals("Dates Overlapping"))
                {
                    ErrorMessage = ex.Message;
                }
                else
                {
                    ErrorMessage = CommonUtils.GetErrorMessage(ex);
                }
            }
        }

        #endregion

        #region Grid

        protected void grdManagers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DropDownList ddlManager = (DropDownList)e.Row.FindControl("ddlManager");
                    ddlManager.Items.Clear();
                    ddlManager.Items.Add(new ListItem("Select", "0"));
                    DataTable dt = UserMasterDAL.GetUsers((Int32)UserDetails.PraantID, null, true);
                    ddlManager.DataSource = (dt.Rows.Count == 1 || dt.Rows.Count == 0) ? dt : dt.Select("UserID<>" + hdnUserID.Value).CopyToDataTable();
                    ddlManager.DataTextField = "FullNameWithUsername";
                    ddlManager.DataValueField = "UserID";
                    ddlManager.DataBind();
                    ddlManager.SelectedValue = DataBinder.Eval(e.Row.DataItem, "ManagerID") == DBNull.Value ? "0" : DataBinder.Eval(e.Row.DataItem, "ManagerID").ToString();
                    ddlManager.Enabled = DataBinder.Eval(e.Row.DataItem, "UserManagerID").ToString() == "0";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #endregion

        #endregion

        #region Methods

        protected void PopulateGrid()
        {
            DataTable dt = UserMasterDAL.GetUserManager(null, UserDetails.PraantID, Convert.ToInt32(hdnUserID.Value));
            grdManagers.DataSource = dt;
            grdManagers.DataBind();
            ViewState["grdManagers"] = dt;
            grdManagers.Enabled = (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
            btnSave.Enabled = dt.Rows.Count > 0 && (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
        }

        #endregion

    }
}