using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class TestMail : System.Web.UI.Page
    {
        BaseClass bc = new BaseClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    SmtpClient smtpServer = new SmtpClient();
                    mail.From = new MailAddress("info@soft-iq.com", "Soft-IQ(Pariksha)");
                    mail.ReplyToList.Add(new MailAddress("info@soft-iq.com"));
                    mail.To.Add(HttpUtility.HtmlEncode(txtEmail.Text));

                    mail.CC.Add(HttpUtility.HtmlEncode(txtEmail.Text));

                    mail.Subject = "Test Mail";
                    mail.Body = "<p>Hello This Is The Test Mail</p>";
                    mail.IsBodyHtml = true;

                    smtpServer.Port = 25;
                    smtpServer.Host = "relay-hosting.secureserver.net";
                    smtpServer.EnableSsl = false;
                    smtpServer.UseDefaultCredentials = false;
                    smtpServer.Credentials = new System.Net.NetworkCredential("info@soft-iq.com", "test");
                    smtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpServer.Send(mail);
                }

                lblErr.Text = "Mail Sent Successfully";
            }
            catch (Exception ex)
            {
                lblErr.Text = ex.Message;
            }
        }

        protected void btnConnectDB_Click(object sender, EventArgs e)
        {
            String name = "vinay";
            //Boolean isValidUser = UserMasterDAL.CheckUsername(1, "Admin");
            // name = UserMasterDAL.ValidateUser("Admin", "", "Konkan");
            HomeScreenDataForApp refreshData = DALwcf.RefreshHomeScreenForApp(185,
                null);

            String sName = "soman";
        }
    }
}