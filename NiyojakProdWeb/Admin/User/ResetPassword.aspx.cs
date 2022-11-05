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
    public partial class ResetPassword : BaseClass
    {
        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    PopulateUsers();
                    ddlUser.Enabled = ddlLockedUser.Enabled = btnReset.Enabled = btnUnlock.Enabled = UserDetails.EditEnabled;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                UserMasterDAL.ResetPassword((Int32)UserDetails.PraantID, Convert.ToInt32(ddlUser.SelectedValue), UserDetails.UserID);
                ErrorMessage = "Successfully Reset";
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                UserMasterDAL.UnlockUser((Int32)UserDetails.PraantID, Convert.ToInt32(ddlLockedUser.SelectedValue), UserDetails.UserID);
                ErrorMessage = "Successfully Unlocked";
                PopulateUsers();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #endregion

        #region Methods

        protected void PopulateUsers()
        {
            DataTable dt = UserMasterDAL.GetUsers((Int32)UserDetails.PraantID, null, true);

            ddlUser.Items.Clear();
            ddlUser.Items.Add(new ListItem("Select", "0"));
            ddlUser.DataSource = dt;
            ddlUser.DataTextField = "FullNameWithUsername";
            ddlUser.DataValueField = "UserID";
            ddlUser.DataBind();

            ddlLockedUser.Items.Clear();
            ddlLockedUser.Items.Add(new ListItem("Select", "0"));

            if (dt.Select("IsLocked=1").Length > 0)
            {
                ddlLockedUser.DataSource = dt.Select("IsLocked=1").CopyToDataTable();
                ddlLockedUser.DataTextField = "FullNameWithUsername";
                ddlLockedUser.DataValueField = "UserID";
                ddlLockedUser.DataBind();
            }
        }

        #endregion
    }
}