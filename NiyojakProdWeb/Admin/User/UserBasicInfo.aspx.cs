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
    public partial class UserBasicInfo : BaseClass
    {
        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    hdnUserID.Value = Request.QueryString["UserID"] == null ? (Session["SelectedUser"] == null ? "-1" : Session["SelectedUser"].ToString()) : CommonUtils.Decrypt(Request.QueryString["UserID"].ToString(), UserDetails.EncryptionKey);
                    if (Convert.ToInt32(hdnUserID.Value) < 0)
                        Response.Redirect("~/SearchUser");
                    Session["SelectedUser"] = hdnUserID.Value;
                    ung.SetLinks(Convert.ToInt32(hdnUserID.Value), UserDetails.EncryptionKey);
                    //btnSave.Enabled = UserDetails.AddEnabled || UserDetails.EditEnabled;
                    if (Convert.ToInt32(hdnUserID.Value) > 0)
                    {
                        PopulateDetails();
                        txtUsername.Enabled = false;
                    }
                    else
                        PageTitle = "New User";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #region Button

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                UserMasterBAL user = new UserMasterBAL();
                user.UserID = Convert.ToInt32(hdnUserID.Value);
                user.UserName = txtUsername.Text.Trim();
                user.Name = txtFName.Text.Trim();
                user.IsLocked = chkIsLocked.Checked;
                user.IsActive = chkIsActive.Checked;

                hdnUserID.Value = UserMasterDAL.SaveUser(user, UserDetails.UserID, UserDetails.PraantID).ToString();
                ErrorMessage = "Saved Successfully";
                Session["SelectedUser"] = hdnUserID.Value;
                chkIsActive.Enabled = true;
                txtUsername.Enabled = false;
                ung.SetLinks(Convert.ToInt32(hdnUserID.Value), UserDetails.EncryptionKey);
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #endregion

        #endregion

        #region Methods

        protected void PopulateDetails()
        {
            DataRow dr = UserMasterDAL.GetUsers((Int32)UserDetails.PraantID, Convert.ToInt32(hdnUserID.Value), null).Rows[0];

            PageTitle = dr["FullNameWithUsername"].ToString();
            txtUsername.Text = dr["UserName"].ToString();
            txtFName.Text = dr["Name"].ToString();
            lblManager.Text = dr["Manager"].ToString();
            chkIsLocked.Checked = Convert.ToBoolean(dr["IsLocked"]);
            chkIsActive.Checked = Convert.ToBoolean(dr["IsActive"]);
            chkIsActive.Enabled = true;
            EnableDisableControls(chkIsActive.Checked);
        }
        protected void EnableDisableControls(Boolean status)
        {
            txtFName.Enabled = btnSave.Enabled = status;//= 
        }

        #endregion
    }
}