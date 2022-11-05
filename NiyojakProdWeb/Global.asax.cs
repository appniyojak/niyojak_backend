using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace NiyojakProdWeb
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            CommonUtils.RegisterRoutes(RouteTable.Routes);
            CommonUtils.EnableCacheNotifications();
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            string sessionId = Session.SessionID;
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            BaseClass bc = new BaseClass();
            Exception ex = Server.GetLastError();

            //Logging an Exception into the Database
            ApplicationErrorLogBAL errorDetails = new ApplicationErrorLogBAL();

            errorDetails.UserID = bc.UserDetails == null ? null : (Int32?)bc.UserDetails.UserID;
            errorDetails.PageName = HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath;
            errorDetails.ExceptionType = ex.InnerException == null ? ex.GetType().ToString() : ex.InnerException.GetType().ToString();
            errorDetails.InnerException = ex.InnerException == null ? ex.Message : ex.InnerException.Message;
            errorDetails.StackTrace = ex.InnerException == null ? ex.StackTrace : ex.InnerException.StackTrace;

            ApplicationErrorLogDAL.SaveApplicationErrorLog(errorDetails);

            Server.ClearError();
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}