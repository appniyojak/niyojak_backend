using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    [System.Web.Script.Services.ScriptService]
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["Reason"] == "SessionExpired")
                {
                    dvError.InnerText = "Your Session Expired! Please Login again.";
                }
                Session.Abandon();
                Session.Clear();
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                SessionSetUpBAL SessionSetUpDetails = SessionSetUpDAL.UpdateSessionSetUp(txtOrgCode.Text, txtUserName.Text.Trim());

                SessionSetUpDetails.UserDetails.EncryptionKey = Guid.NewGuid().ToString();
                Session["UserDetails"] = SessionSetUpDetails.UserDetails;

                if (Convert.ToBoolean(SessionSetUpDetails.UserDetails.IsFirstLogin))
                    Response.Redirect("~/ChangePassword", false);
                else
                {
                    if (Directory.Exists(Server.MapPath(@"~/Temp/")))
                    {
                        //To Delete Temp Files of the User
                        IEnumerable<string> TempFiles = Directory.EnumerateFiles(Server.MapPath(@"~/Temp/"), SessionSetUpDetails.UserDetails.UserID.ToString() + "_*");
                        foreach (string file in TempFiles)
                        {
                            File.Delete(file);
                        }
                    }
                    Response.Redirect("Default.aspx", false);
                }
            }
            catch (Exception ex)
            {
                dvError.InnerText = CommonUtils.GetErrorMessage(ex).Replace("<br>", "");
            }
        }

        [WebMethod]
        public static string ValidateUser(string OrgCode, string UserName, string Password)
        {
            return UserMasterDAL.ValidateUser(UserName, Password, OrgCode);
        }
    }
}