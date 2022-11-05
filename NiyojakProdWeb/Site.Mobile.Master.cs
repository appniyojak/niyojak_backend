using BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace NiyojakProdWeb
{
    public partial class Site_Mobile : System.Web.UI.MasterPage
    {
        UserMasterBAL userDetails;
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            LoadScriptsandCSS();
            if (!IsPostBack)
            {
                userDetails = (UserMasterBAL)(HttpContext.Current.Session["UserDetails"]);

                if (userDetails != null)
                {
                    populateMenuItems();
                    lblCopyRightName.Text = userDetails.CopyrightName + " " + DateTime.Now.Year;
                    lblOrganization.Text = userDetails.PraantName;
                    //lblLoggedInUserName.Text = userDetails.UserNameWithBranchAndDepartmentName;
                    lblBranchAndDepartment.Text = "";// "Branch: "+ userDetails.BranchName + "<br /> " + "Dept: "+ userDetails.DepartmentName;
                    lblLoggedInUserName.Text = userDetails.FullName;
                    imgLogo.ImageUrl = userDetails.LogoFilePath;
                    //hdnHomePageURL.Value = userDetails.HomePageURL;
                    hdnAsOnDate.Value = DateTime.Now.Date.ToShortDateString();
                }
            }
        }

        void LoadScriptsandCSS()
        {
            bootstrap.Href = "~/Scripts/bootstrap.min.css";
            appTheme.Href = "~/App_Themes/Default/jquery-ui.css";
            select2.Href = "~/Scripts/select2.min.css";
        }

        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            RegisterAsyncPostBackControls();
        }


        #endregion

        #region Methods
        protected void populateMenuItems()
        {
            List<MenuMasterBAL> menuItems = CacheMaster.PopulateMenusByUser(userDetails.UserID, (Int32)userDetails.PraantID);

            List<MenuMasterBAL> parentMenuItems = menuItems.FindAll(x => x.ParentMenuID == 0 && x.MenuID != 0);

            foreach (MenuMasterBAL item in parentMenuItems)
            {
                MenuItem mnuParent = new MenuItem();
                mnuParent.Text = item.MenuName;
                //mnuParent.NavigateUrl = item.PageURL;
                mnuParent.NavigateUrl = string.IsNullOrWhiteSpace(item.RouteURL) ? item.PageURL : ("~/" + item.RouteURL);
                mnuParent.Value = item.MenuID.ToString();

                populateChildItems(ref mnuParent, menuItems);

                mnuMain.Items.Add(mnuParent);
            }

        }

        protected void populateChildItems(ref MenuItem parentMenuItem, List<MenuMasterBAL> menuList)
        {
            Int32 parentMenuID = Convert.ToInt32(parentMenuItem.Value);
            List<MenuMasterBAL> childItems = menuList.FindAll(x => x.ParentMenuID == parentMenuID);

            foreach (MenuMasterBAL item in childItems)
            {
                MenuItem childMenu = new MenuItem();

                childMenu.Text = item.MenuName;
                //childMenu.NavigateUrl = item.PageURL;
                childMenu.NavigateUrl = string.IsNullOrWhiteSpace(item.RouteURL) ? item.PageURL : ("~/" + item.RouteURL);

                childMenu.Value = item.MenuID.ToString();

                populateChildItems(ref childMenu, menuList);

                parentMenuItem.ChildItems.Add(childMenu);
            }
        }

        protected void RegisterAsyncPostBackControls()
        {
            foreach (LinkButton l in ContentPlaceHolder1.Controls.OfType<LinkButton>())
                ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);

            foreach (GridView grd in ContentPlaceHolder1.Controls.OfType<GridView>())
            {
                ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(grd);
                foreach (GridViewRow gvr in grd.Rows)
                    foreach (Control c in gvr.Controls)
                        foreach (LinkButton l in c.Controls.OfType<LinkButton>())
                            ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);
                if (grd.HeaderRow != null)
                    foreach (Control c in grd.HeaderRow.Controls)
                        foreach (LinkButton l in c.Controls.OfType<LinkButton>())
                            ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);
                if (grd.FooterRow != null)
                    foreach (Control c in grd.FooterRow.Controls)
                        foreach (LinkButton l in c.Controls.OfType<LinkButton>())
                            ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);
            }

            foreach (HtmlGenericControl div in ContentPlaceHolder1.Controls.OfType<HtmlGenericControl>())
            {
                foreach (LinkButton l in div.Controls.OfType<LinkButton>())
                    ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);

                foreach (GridView grd in div.Controls.OfType<GridView>())
                {
                    foreach (GridViewRow gvr in grd.Rows)
                        foreach (Control c in gvr.Controls)
                            foreach (LinkButton l in c.Controls.OfType<LinkButton>())
                                ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);
                }

                foreach (UserControl uc1 in div.Controls.OfType<UserControl>())
                {
                    foreach (HtmlGenericControl divUC in uc1.Controls.OfType<HtmlGenericControl>())
                    {
                        foreach (LinkButton l in divUC.Controls.OfType<LinkButton>())
                            ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);

                        foreach (GridView grd in divUC.Controls.OfType<GridView>())
                        {
                            foreach (GridViewRow gvr in grd.Rows)
                                foreach (Control c in gvr.Controls)
                                    foreach (LinkButton l in c.Controls.OfType<LinkButton>())
                                        ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);
                        }
                    }
                    foreach (GridView grd in uc1.Controls.OfType<GridView>())
                    {
                        foreach (GridViewRow gvr in grd.Rows)
                            foreach (Control c in gvr.Controls)
                                foreach (LinkButton l in c.Controls.OfType<LinkButton>())
                                    ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(l);
                    }
                }
            }
        }
        #endregion
    }
}