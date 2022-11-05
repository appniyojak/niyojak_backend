using System;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace NiyojakProdControls
{
    public class UserNavigator: WebControl
    {

        #region Control Declarations

        private LinkButton lnkbBasicInfo;
        private LinkButton lnkbManager;
        private LinkButton lnkbRole;
        private LinkButton lnkbPage;

        #endregion

        #region Properties

        // To Endble/Disable Links
        public bool EnableLnkbBasicInfo { get { return lnkbBasicInfo.Enabled; } set { lnkbBasicInfo.Enabled = value; } }
        public bool EnableLnkbManager { get { return lnkbManager.Enabled; } set { lnkbManager.Enabled = value; } }
        public bool EnableLnkbRole { get { return lnkbRole.Enabled; } set { lnkbRole.Enabled = value; } }
        public bool EnableLnkbPage { get { return lnkbPage.Enabled; } set { lnkbPage.Enabled = value; } }

        // To Set Links Active
        public string SetLnkbBasicInfoCSSClass { get { return lnkbBasicInfo.CssClass; } set { lnkbBasicInfo.CssClass = value; } }
        public string SetLnkbManagerCSSClass { get { return lnkbManager.CssClass; } set { lnkbManager.CssClass = value; } }
        public string SetLnkbRoleCSSClass { get { return lnkbRole.CssClass; } set { lnkbRole.CssClass = value; } }
        public string SetLnkbPageCSSClass { get { return lnkbPage.CssClass; } set { lnkbPage.CssClass = value; } }

        // To Show/Hide Links
        public bool HideLnkbBasicInfo { get { return lnkbBasicInfo.Visible; } set { lnkbBasicInfo.Visible = !value; } }
        public bool HideLnkbManager { get { return lnkbManager.Visible; } set { lnkbManager.Visible = !value; } }
        public bool HideLnkbRole { get { return lnkbRole.Visible; } set { lnkbRole.Visible = !value; } }
        public bool HideLnkbPage { get { return lnkbPage.Visible; } set { lnkbPage.Visible = !value; } }

        #endregion

        #region Methods

        //Constructor
        public UserNavigator()
        {
            EnsureChildControls();
        }

        protected override void CreateChildControls()
        {
            lnkbBasicInfo = new LinkButton(); lnkbBasicInfo.Text = "Basic Info"; lnkbBasicInfo.ID = "lnkbBasicInfo"; lnkbBasicInfo.ClientIDMode = ClientIDMode.Static; lnkbBasicInfo.EnableTheming = false; lnkbBasicInfo.PostBackUrl = "~/UserBasicInfo";
            lnkbManager = new LinkButton(); lnkbManager.Text = "Manager"; lnkbManager.ID = "lnkbManager"; lnkbManager.ClientIDMode = ClientIDMode.Static; lnkbManager.EnableTheming = false; lnkbManager.PostBackUrl = "~/UserManager";
            lnkbRole = new LinkButton(); lnkbRole.Text = "Role"; lnkbRole.ID = "lnkbRole"; lnkbRole.ClientIDMode = ClientIDMode.Static; lnkbRole.EnableTheming = false; lnkbRole.PostBackUrl = "~/UserRole";
            lnkbPage = new LinkButton(); lnkbPage.Text = "Page Rights"; lnkbPage.ID = "lnkbPage"; lnkbPage.ClientIDMode = ClientIDMode.Static; lnkbPage.EnableTheming = false; lnkbPage.PostBackUrl = "~/UserPageRights";
            this.Controls.Add(lnkbBasicInfo);
            this.Controls.Add(lnkbManager);
            this.Controls.Add(lnkbRole);
            this.Controls.Add(lnkbPage);

            base.CreateChildControls();
        }

        protected override void RenderContents(HtmlTextWriter writer)
        {
            if (HasControls())
            {
                writer.AddAttribute(HtmlTextWriterAttribute.Class, "nav nav-tabs");
                writer.RenderBeginTag(HtmlTextWriterTag.Ul);
                foreach (Control c in Controls)
                {
                    LinkButton l = (LinkButton)c;
                    if (l.CssClass == "active")
                        writer.AddAttribute(HtmlTextWriterAttribute.Class, "active");
                    writer.RenderBeginTag(HtmlTextWriterTag.Li);
                    c.RenderControl(writer);
                    writer.RenderEndTag();
                }
                writer.RenderEndTag();
            }
        }

        public void SetLinks(int userID, string encryptionKey)
        {
            //string eUserID = NavigatorCommonUtils.Encrypt(userID.ToString(), encryptionKey);

            lnkbManager.Enabled = lnkbRole.Enabled = lnkbPage.Enabled = userID > 0;
        }

        #endregion
    }
}
