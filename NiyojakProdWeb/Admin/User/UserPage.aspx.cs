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
    public partial class UserPage : BaseClass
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
                    ung.EnableLnkbPage = false;

                    DataTable dt = UserMasterDAL.GetUsers((Int32)UserDetails.PraantID, Convert.ToInt32(hdnUserID.Value), null);
                    if (dt.Rows.Count > 0 && dt != null)
                    {
                        PageTitle = dt.Rows[0]["FullNameWithUsername"].ToString();
                        hdnIsActiveUser.Value = dt.Rows[0]["IsActive"].ToString();
                    }
                    PopulateDropdowns();
                    PopulateGrid();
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
                ddlModule.SelectedValue = "0";
                PopulateGrid();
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
                PopulateGrid();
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
                DataTable dt = CommonUtils.GetUserPageDT();

                foreach (GridViewRow gvr in grdPages.Rows)
                {
                    if (((CheckBox)gvr.FindControl("chkgSelect")).Checked)
                    {
                        DataRow dr = dt.NewRow();

                        dr["UserPageID"] = Convert.ToInt32(grdPages.DataKeys[gvr.RowIndex].Value);
                        dr["ViewEnabled"] = ((CheckBox)gvr.FindControl("chkView")).Checked;
                        dr["AddEnabled"] = ((CheckBox)gvr.FindControl("chkAdd")).Checked;
                        dr["EditEnabled"] = ((CheckBox)gvr.FindControl("chkEdit")).Checked;
                        dr["PrintEnabled"] = ((CheckBox)gvr.FindControl("chkPrint")).Checked;
                        dr["ExportEnabled"] = ((CheckBox)gvr.FindControl("chkExport")).Checked;
                        dr["IsActive"] = ((CheckBox)gvr.FindControl("chkIsActive")).Checked;

                        dt.Rows.Add(dr);
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    UserMasterDAL.SaveUserPage(dt, UserDetails.UserID, (Int32)UserDetails.PraantID);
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

        #endregion

        #region Methods

        protected void PopulateDropdowns()
        {
            ddlModule.Items.Clear();
            ddlModule.Items.Add(new ListItem("Select", "0"));
            ddlModule.DataSource = ModuleMasterDAL.PopulateModuleMaster();
            ddlModule.DataTextField = "ModuleName";
            ddlModule.DataValueField = "ModuleID";
            ddlModule.DataBind();
        }

        protected void PopulateGrid()
        {
            DataTable dt = UserMasterDAL.GetUserPage((Int32)UserDetails.PraantID, null, Convert.ToInt32(hdnUserID.Value), ddlModule.SelectedValue == "0" ? null : (int?)Convert.ToInt32(ddlModule.SelectedValue));
            grdPages.DataSource = dt;
            grdPages.DataBind();
            grdPages.Enabled = UserDetails.EditEnabled && dt.Rows.Count > 0 && (hdnIsActiveUser.Value == "" || hdnIsActiveUser.Value == "0" ? false : true);
        }

        #endregion
    }
}