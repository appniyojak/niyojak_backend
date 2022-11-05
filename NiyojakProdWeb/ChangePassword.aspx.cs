using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class ChangePassword : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserDetails"] == null)
                {
                    Response.Redirect("~/Login.aspx");
                }
                else
                {
                    hdnUserName.Value = UserDetails.UserName;
                    hdnOrgCode.Value = UserDetails.PraantName;
                    imgLogo.ImageUrl = UserDetails.LogoFilePath;
                    //hdnExpiryNotice.Value = "Your Password shall expire on " + Convert.ToDateTime(UserDetails.PasswordExpiryDate).ToString("dd/MM/yyyy");
                    //dvError.InnerText = hdnExpiryNotice.Value;
                }
            }
        }
        protected void btnChangePass_Click(object sender, EventArgs e)
        {
            try
            {
                UserMasterDAL.ChangePassword(UserDetails.UserID, txtNewPass.Text.Trim(), UserDetails.PraantID);
                Response.Redirect("~/Default.aspx", false);
            }
            catch (Exception ex)
            {
                dvError.InnerText = ex.Message;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx", false);
        }
    }
}