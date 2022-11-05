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
    public partial class UserRole : BaseClass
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
                    ung.EnableLnkbRole = false;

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
                DataTable dt = ViewState["grdRoles"] == null ? CommonUtils.GetUserRoleDT() : (DataTable)ViewState["grdRoles"];

                foreach (GridViewRow gvr in grdRoles.Rows)
                {
                    dt.Rows[gvr.RowIndex]["UserRoleID"] = Convert.ToInt32(grdRoles.DataKeys[gvr.RowIndex].Value);
                    dt.Rows[gvr.RowIndex]["UserID"] = Convert.ToInt32(hdnUserID.Value);
                    dt.Rows[gvr.RowIndex]["RoleID"] = Convert.ToInt32(((DropDownList)gvr.FindControl("ddlRole")).SelectedValue);
                    dt.Rows[gvr.RowIndex]["Pages"] = ((HiddenField)gvr.FindControl("hdnPages")).Value;
                    dt.Rows[gvr.RowIndex]["IsActive"] = ((CheckBox)gvr.FindControl("chkIsActive")).Checked;
                }

                DataRow dr = dt.NewRow();

                dr["UserRoleID"] = 0;
                dr["UserID"] = Convert.ToInt32(hdnUserID.Value);
                dr["RoleID"] = DBNull.Value;
                dr["Pages"] = DBNull.Value;
                dr["IsActive"] = true;

                dt.Rows.Add(dr);
                grdRoles.DataSource = dt;
                grdRoles.DataBind();
                ViewState["grdRoles"] = dt;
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
                DataTable dt = CommonUtils.GetUserRoleDT();
                dt.Columns.Remove("Pages");
                foreach (GridViewRow gvr in grdRoles.Rows)
                {
                    if (((CheckBox)gvr.FindControl("chkgSelect")).Checked)
                    {
                        DataRow dr = dt.NewRow();

                        dr["UserRoleID"] = Convert.ToInt32(grdRoles.DataKeys[gvr.RowIndex].Value);
                        dr["UserID"] = Convert.ToInt32(hdnUserID.Value);
                        dr["RoleID"] = Convert.ToInt32(((DropDownList)gvr.FindControl("ddlRole")).SelectedValue);
                        dr["IsActive"] = ((CheckBox)gvr.FindControl("chkIsActive")).Checked;

                        dt.Rows.Add(dr);
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    UserMasterDAL.SaveUserRole(dt, UserDetails.UserID, UserDetails.PraantID);
                    PopulateGrid();
                    ErrorMessage = "Successfully Saved";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #endregion

        #region Grid

        protected void grdRoles_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DropDownList ddlRole = (DropDownList)e.Row.FindControl("ddlRole");
                    ddlRole.Items.Clear();
                    ddlRole.Items.Add(new ListItem("Select", "0"));
                    ddlRole.DataSource = RolesDAL.GetRole(null, UserDetails.PraantID, true);
                    ddlRole.DataTextField = "RoleName";
                    ddlRole.DataValueField = "RoleID";
                    ddlRole.DataBind();
                    ddlRole.SelectedValue = DataBinder.Eval(e.Row.DataItem, "RoleID") == DBNull.Value ? "0" : DataBinder.Eval(e.Row.DataItem, "RoleID").ToString();
                    ddlRole.Enabled = DataBinder.Eval(e.Row.DataItem, "UserRoleID").ToString() == "0" && (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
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
            DataTable dt = UserMasterDAL.GetUserRole((Int32)UserDetails.PraantID, null, Convert.ToInt32(hdnUserID.Value));
            grdRoles.DataSource = dt;
            grdRoles.DataBind();
            ViewState["grdRoles"] = dt;
            grdRoles.Enabled = (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
            btnSave.Enabled = dt.Rows.Count > 0 && (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
        }

        #endregion
    }
}