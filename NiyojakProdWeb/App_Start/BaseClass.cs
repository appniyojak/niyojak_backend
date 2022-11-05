using System;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using AjaxControlToolkit;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using BAL;
using System.Web.Routing;
using System.Globalization;
using System.Threading;

/// <summary>
/// Base Class For All Pages
/// </summary>
namespace NiyojakProdWeb
{
    public class BaseClass : System.Web.UI.Page
    {
        #region Properties
        public UserMasterBAL UserDetails
        {
            get { return (UserMasterBAL)Session["UserDetails"]; }
        }

        public string PageTitle
        {
            set
            {
                if (this.Master != null)
                {
                    ((HtmlGenericControl)this.Master.FindControl("dvTitle")).InnerText = !SiteMapPath.Equals("") ? SiteMapPath + " - " + value : value;
                }
                this.Title = value;
            }
            get
            {
                if (this.Master != null)
                {
                    return ((HtmlGenericControl)this.Master.FindControl("dvTitle")).InnerText;
                }
                return "";
            }
        }
        public string ErrorMessage
        {
            set
            {
                try
                {
                    if (value != "" && this.Master != null)
                    {
                        ((HtmlGenericControl)this.Master.FindControl("popupheader")).InnerHtml = "Status Message";
                        ((HtmlGenericControl)this.Master.FindControl("popupbody")).InnerHtml = value;
                        ((ModalPopupExtender)this.Master.FindControl("ModalPopupExtender1")).Show();
                    }
                }
                catch (Exception)
                {

                }
            }
        }
        public static string SiteMapPath { get; set; }
        #endregion

        #region Methods
        protected override void OnInit(EventArgs e)
        {
            try
            {
                if (HttpContext.Current.Session["UserDetails"] == null)
                {
                    Response.Redirect("~/Login.aspx?Reason=SessionExpired", true);
                }

                if (!IsPostBack)
                {
                    SiteMapPath = "";
                    string RouteURL = Request.AppRelativeCurrentExecutionFilePath.ToString().Split('/')[1].ToLower();
                    bool isAuthorizedUser = false;
                    //Check if User has the rights to access the requsted Page
                    List<MenuMasterBAL> PagesAccessibleByUser = CacheMaster.PopulateMenusByUser(UserDetails.UserID, (Int32)UserDetails.PraantID).FindAll(x => x.PageID != null);
                    //if (!Request.AppRelativeCurrentExecutionFilePath.ToString().ToLower().Contains("default.aspx"))
                    if (!RouteURL.Contains("default"))
                    {
                        foreach (MenuMasterBAL pageAccessible in PagesAccessibleByUser)
                        {
                            //if (Request.AppRelativeCurrentExecutionFilePath.ToLower().Equals(pageAccessible.PageURL.ToLower()))
                            if (RouteURL.Equals(pageAccessible.RouteURL.ToLower()))
                            {
                                isAuthorizedUser = true;
                                SiteMapPath = HttpContext.Current.Server.HtmlDecode(pageAccessible.SiteMapPath);
                                if (this.Master != null)
                                {
                                    //if (pageAccessible.MenuID == 0)
                                    //{
                                    //    ((HtmlGenericControl)this.Master.FindControl("divBookmark")).InnerText = "";
                                    //}
                                    //else
                                    //{
                                    //    ((HtmlGenericControl)this.Master.FindControl("divBookmark")).Attributes.Add("pageid", pageAccessible.PageID.ToString());
                                    //    ((HiddenField)this.Master.FindControl("hdnIsBookmarked")).Value = pageAccessible.IsBookmarked.ToString().ToLower();
                                    //}
                                    ((HtmlGenericControl)this.Master.FindControl("dvTitle")).InnerText = SiteMapPath; //+(UserDetails.PasswordExpiryDate <= DateTime.Today.AddDays(7) ? " (Your password shall expire on " + Convert.ToDateTime(UserDetails.PasswordExpiryDate).ToString("dd/MM/yyyy") + ". Please change your password.)" : "");
                                }
                                UserMasterBAL userClone = UserDetails;
                                //userClone.ViewEnabled = Convert.ToBoolean(pageAccessible.ViewEnabled);
                                //userClone.AddEnabled = Convert.ToBoolean(pageAccessible.AddEnabled);
                                //userClone.EditEnabled = Convert.ToBoolean(pageAccessible.EditEnabled);
                                //userClone.PrintEnabled = Convert.ToBoolean(pageAccessible.PrintEnabled);
                                //userClone.ExportEnabled = Convert.ToBoolean(pageAccessible.ExportEnabled);
                                Session["UserDetails"] = userClone;
                                this.Title = pageAccessible.PageName;
                                break;
                            }
                        }
                    }

                    //if (Request.AppRelativeCurrentExecutionFilePath.ToString().ToLower().Contains("default.aspx"))
                    if (RouteURL.Contains("default"))
                    {
                        //((HtmlGenericControl)this.Master.FindControl("divBookmark")).InnerText = "";
                        ((HtmlGenericControl)this.Master.FindControl("dvTitle")).InnerText = "Dashboard"; // +(UserDetails.PasswordExpiryDate <= DateTime.Today.AddDays(7) ? " (Your password shall expire on " + Convert.ToDateTime(UserDetails.PasswordExpiryDate).ToString("dd/MM/yyyy") + ". Please change your password.)" : "");
                        //((HtmlGenericControl)this.Master.FindControl("divBookmark")).Attributes.Add("PageID", "0");
                        //((HiddenField)this.Master.FindControl("hdnIsBookmarked")).Value = "false";

                    }
                    //if (isAuthorizedUser == false && !Request.AppRelativeCurrentExecutionFilePath.ToString().ToLower().Contains("default.aspx"))
                    if (isAuthorizedUser == false && !RouteURL.Contains("default"))
                    {
                        if (HttpContext.Current.Session["UserDetails"] != null)
                            Response.Redirect("~/Default.aspx", false);
                        else
                            Response.Redirect("~/Login.aspx", true);
                    }
                }

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Login.aspx?Reason=" + (ex.Message == "Thread was being aborted." ? "SessionExpired" : ""), false);
            }
            finally
            {
                base.OnInit(e);
            }
        }

        protected override void OnPreInit(EventArgs e)
        {
            //if (UserDetails != null)
            //{
            //    Theme = !UserDetails.ColorThemeName.Equals("") ? UserDetails.ColorThemeName : Theme;
            //}
            base.OnPreInit(e);
        }
        protected override void InitializeCulture()
        {
            if (Session["UserDetails"] != null)
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(UserDetails.PraantCulture == "" || UserDetails.PraantCulture == "0" ? "en-Us" : UserDetails.PraantCulture);
            }
            base.InitializeCulture();
        }
        #endregion
    }
}