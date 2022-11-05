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
    public partial class SearchUser : BaseClass
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Session.Remove("SelectedUser");
                    //btnSearch.Enabled = UserDetails.ViewEnabled || UserDetails.EditEnabled;
                    //btnAddUser.Enabled = UserDetails.AddEnabled;

                    string[] SearchCriteria = Session["SearchUser"] == null ? null : Session["SearchUser"].ToString().Split('|');
                    if (SearchCriteria != null)
                    {
                        hdnPageNo.Value = SearchCriteria[0];
                        hdnUserID.Value = SearchCriteria[1];
                        hdnUserName.Value = SearchCriteria[2];
                        txtSearchUsers.Text = SearchCriteria[2];
                        ddlIsLocked.SelectedValue = SearchCriteria[3];
                        ddlIsActive.SelectedValue = SearchCriteria[4];
                        PopulateGrid();
                    }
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
                Session["SearchUser"] = hdnPageNo.Value + "|" + hdnUserID.Value + "|" + hdnUserName.Value + "|" + ddlIsLocked.SelectedValue + "|" + ddlIsActive.SelectedValue;
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            //Response.Redirect(string.Format("~/Admin/User/UserBasicInfo.aspx?UserID={0}", HttpUtility.UrlEncode(CommonUtils.Encrypt("0", UserDetails.EncryptionKey))));
            Session["SelectedUser"] = "0";
            Response.Redirect("~/UserBasicInfo");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                hdnPageNo.Value = hdnUserID.Value = "0";
                ddlIsLocked.SelectedValue = ddlIsActive.SelectedValue = "-1";
                hdnUserName.Value = txtSearchUsers.Text = "";
                grdUser.DataSource = null;
                grdUser.DataBind();
                Session.Remove("SearchUser");
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                hdnPageNo.Value = e.NewPageIndex.ToString();
                PopulateGrid();
                Session["SearchUser"] = hdnPageNo.Value + "|" + hdnUserID.Value + "|" + hdnUserName.Value + "|" + ddlIsLocked.SelectedValue + "|" + ddlIsActive.SelectedValue;
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdUser_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow && !Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsActive")))
                    e.Row.ForeColor = System.Drawing.ColorTranslator.FromHtml(CommonUtils.InvalidFocusColor);

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox cbIsLock = (CheckBox)e.Row.FindControl("chkIsLocked");
                    HiddenField hdnIsLckd = (HiddenField)e.Row.FindControl("hdnIsLocked");
                    cbIsLock.Checked = hdnIsLckd.Value == "0" ? false : true;

                    CheckBox chkIsAct = (CheckBox)e.Row.FindControl("chkIsAct");
                    HiddenField hdnIsAct = (HiddenField)e.Row.FindControl("hdnIsAct");
                    chkIsAct.Checked = hdnIsAct.Value == "0" ? false : true;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void grdUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditUser")
            {
                GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                Session["SelectedUser"] = grdUser.DataKeys[gvr.RowIndex]["UserID"].ToString();
                Response.Redirect("~/UserBasicInfo");
            }
            if (e.CommandName == "ResetPassword")
            {
                try
                {
                    GridViewRow gvr = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
                    hdnSelectedUserID.Value = grdUser.DataKeys[gvr.RowIndex]["UserID"].ToString();
                    UserMasterDAL.ResetPassword(Convert.ToInt32(UserDetails.PraantID), Convert.ToInt32(hdnSelectedUserID.Value), UserDetails.UserID);
                    //ExamineeDetailDAL.ResetPasswordOfSelectedUser(Convert.ToInt32(hdnSelectedUserID.Value), CollegeID: UserDetails.CollegeID, UserID: UserDetails.UserID);
                    ErrorMessage = "Password Changed Successfully";
                    PopulateGrid();
                }
                catch (Exception ex)
                {
                    if (ex.Message.StartsWith("Marks Uploaded For Students"))
                        ErrorMessage = ex.Message;
                    else
                        ErrorMessage = CommonUtils.GetErrorMessage(ex);
                }
            }
        }

        #endregion

        #region Methods


        protected void PopulateGrid()
        {
            DataTable dt = UserMasterDAL.GetUsersForGrid(
                            (Int32)UserDetails.PraantID
                            , hdnUserID.Value == "0" ? null : (int?)Convert.ToInt32(hdnUserID.Value)
                            , null
                            , ddlIsLocked.SelectedValue == "-1" ? null : (Boolean?)(ddlIsLocked.SelectedValue == "1" ? true : false)
                            , ddlIsActive.SelectedValue == "-1" ? null : (Boolean?)(ddlIsActive.SelectedValue == "1" ? true : false)
                            , Convert.ToInt32(hdnPageNo.Value) + 1
                            , grdUser.PageSize);
            if (dt.Rows.Count > 0)
                grdUser.VirtualItemCount = Convert.ToInt32(dt.Rows[0]["TotalRows"]);
            grdUser.DataSource = dt;
            grdUser.PageIndex = Convert.ToInt32(hdnPageNo.Value);
            grdUser.DataBind();
            //grdUser.Enabled = UserDetails.EditEnabled;
        }

        #endregion
    }
}