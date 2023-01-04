using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using BAL;
using DAL;
using System.Net;
using System.Net.Mail;
using System.Web.Routing;
using System.Web.Caching;
//using MySql.Data.MySqlClient;

/// <summary>
/// Summary description for CommonUtils
/// </summary>
namespace NiyojakProdWeb
{
    public class CommonUtils
    {
        #region Properties
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["NiyojakProdDBConn"].ToString(); }
        }

        public static string DBType
        {
            get { return (ConfigurationManager.AppSettings["DBType"].ToString()); }
        }

        public static string InactiveRecordForeColor
        {
            get { return (ConfigurationManager.AppSettings["InactiveRecordForeColor"].ToString()); }
        }

        public static string ServerPath
        {
            get { return (ConfigurationManager.AppSettings["ServerPath"].ToString()); }
        }
        public static string DefaultFocusColor
        {
            get { return ConfigurationManager.AppSettings["DefaultFocusColor"].ToString(); }
        }
        public static string ValidFocusColor
        {
            get { return ConfigurationManager.AppSettings["ValidFocusColor"].ToString(); }
        }
        public static string InvalidFocusColor
        {
            get { return ConfigurationManager.AppSettings["InvalidFocusColor"].ToString(); }
        }
        public static string FromEmailID
        {
            get { return ConfigurationManager.AppSettings["FromEmailId"].ToString(); }
        }
        public static string FromEmailPassword
        {
            get { return ConfigurationManager.AppSettings["FromEmailPassword"].ToString(); }
        }
        public static string DocumentUploadFilePath
        {
            get { return ConfigurationManager.AppSettings["DocumentUploadFilePath"].ToString(); }
        }
        public static string PolicyDocumentUploadFilePath
        {
            get { return ConfigurationManager.AppSettings["PolicyDocumentUploadFilePath"].ToString(); }
        }
        public static string EmailHostName
        {
            get { return ConfigurationManager.AppSettings["EmailHostName"].ToString(); }
        }
        public static int EmailHostPort
        {
            get { return Convert.ToInt32(ConfigurationManager.AppSettings["EmailHostPort"].ToString()); }
        }
        public static string HREmail
        {
            get { return ConfigurationManager.AppSettings["HREmail"].ToString(); }
        }
        public static string AccountsPuneEmail
        {
            get { return ConfigurationManager.AppSettings["AccountsPuneEmail"].ToString(); }
        }
        public static string AccountsThaneEmail
        {
            get { return ConfigurationManager.AppSettings["AccountsThaneEmail"].ToString(); }
        }
        public static string AccountsMumbaiEmail
        {
            get { return ConfigurationManager.AppSettings["AccountsMumbaiEmail"].ToString(); }
        }
        public static string AccountsNagpurEmail
        {
            get { return ConfigurationManager.AppSettings["AccountsNagpurEmail"].ToString(); }
        }
        public static string VisaPuneEmail
        {
            get { return ConfigurationManager.AppSettings["VisaPuneEmail"].ToString(); }
        }
        public static string ThaneDineshEmail
        {
            get { return ConfigurationManager.AppSettings["ThaneDineshEmail"].ToString(); }
        }
        public static string VisaMumbaiEmail
        {
            get { return ConfigurationManager.AppSettings["VisaMumbaiEmail"].ToString(); }
        }
        public static string VisaNagpurEmail
        {
            get { return ConfigurationManager.AppSettings["VisaNagpurEmail"].ToString(); }
        }
        public static string InsuranceTeam
        {
            get { return ConfigurationManager.AppSettings["InsuranceTeam"].ToString(); }
        }

        public static string AirTicketingEmail
        {
            get { return ConfigurationManager.AppSettings["AirTicketingEmail"].ToString(); }
        }

        public static string SalesFollowupEmail
        {
            get { return ConfigurationManager.AppSettings["SalesFollowupEmail"].ToString(); }
        }

        public static string TeamPuneEmail
        {
            get { return ConfigurationManager.AppSettings["TeamPuneEmail"].ToString(); }
        }
        public static string TeamMumbaiEmail
        {
            get { return ConfigurationManager.AppSettings["TeamMumbaiEmail"].ToString(); }
        }
        public static string TeamNagpurEmail
        {
            get { return ConfigurationManager.AppSettings["TeamNagpurEmail"].ToString(); }
        }
        #endregion

        #region Methods

        public static void RegisterRoutes(RouteCollection routes)
        {
            foreach (DataRow dr in PageMasterDAL.GetPage().Rows)
            {
                if (routes[dr["PageName"].ToString()] == null)
                    routes.MapPageRoute(dr["PageName"].ToString(), dr["RouteURL"].ToString(), dr["PageURL"].ToString());
            }
        }

        public static void EnableCacheNotifications()
        {
            // Code that runs on application startup
            //SqlCacheDependencyAdmin.EnableNotifications(Common.ConnectionString);
            //SqlCacheDependencyAdmin.EnableTableForNotifications(Common.ConnectionString, "MenuMaster");
            //SqlCacheDependencyAdmin.EnableTableForNotifications(Common.ConnectionString, "PageMaster");
            //SqlCacheDependencyAdmin.EnableTableForNotifications(Common.ConnectionString, "UserPage");
            //SqlCacheDependencyAdmin.EnableTableForNotifications(Common.ConnectionString, "StaticMaster");
            //SqlCacheDependencyAdmin.EnableTableForNotifications(Common.ConnectionString, "ModuleMaster");
        }
        //public static void RegisterAsyncPostBackControls(Page sender, GridView grd)
        //{
        //    foreach (GridViewRow gvr in grd.Rows)
        //    {
        //        foreach (Control c in gvr.Controls)
        //        {
        //            foreach (Control ctrl in c.Controls.OfType<Button>())
        //                ScriptManager.GetCurrent(sender).RegisterAsyncPostBackControl(ctrl);
        //            foreach (Control ctrl in c.Controls.OfType<LinkButton>())
        //                ScriptManager.GetCurrent(sender).RegisterAsyncPostBackControl(ctrl);
        //        }
        //    }
        //}

        public static string GetErrorMessage(Exception ex)
        {
            try
            {
                if (ex.Message == "Padding is invalid and cannot be removed.")
                    HttpContext.Current.Response.Redirect("~/Login.aspx?Reason=SessionExpired", true);

                //Returning User friendly error message to screen
                string errorMessage = "";
                if (ex.Data["HelpLink.EvtID"] != null)
                {
                    if (ex.Data["HelpLink.EvtID"].ToString().Equals("50000"))
                    {
                        errorMessage = ex.Message;
                    }
                }

                if (errorMessage.Equals(""))
                {
                    //Logging an Exception(Excluding the Custom Exception raised through SP) into the Database
                    BaseClass bc = new BaseClass();
                    ApplicationErrorLogBAL errorDetails = new ApplicationErrorLogBAL();

                    errorDetails.UserID = bc.UserDetails == null ? null : (Int32?)bc.UserDetails.UserID;
                    errorDetails.PageName = HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath;
                    errorDetails.ExceptionType = ex.InnerException == null ? ex.GetType().ToString() : ex.InnerException.GetType().ToString();
                    errorDetails.InnerException = ex.InnerException == null ? ex.Message : ex.InnerException.Message;
                    errorDetails.StackTrace = ex.InnerException == null ? ex.StackTrace : ex.InnerException.StackTrace;

                    ApplicationErrorLogDAL.SaveApplicationErrorLog(errorDetails);
                }
                errorMessage = errorMessage.Equals("") ? "Some Technical Issue. Please try after some time.<br> If the problem persists, please contact Vendor" : errorMessage;
                return errorMessage;
            }
            catch (Exception e)
            {
                return "Some Technical Issue. Log-In Process Halted. Please try after some time.<br> If the problem persists, please contact Vendor";
            }
        }

        public static void PopulateDropdown(DropDownList ddl, DataTable dataSource, string dataTextField, string dataValueField, string selectedValue = "0", bool enabled = true, bool appendDataBoundItems = true)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = appendDataBoundItems;
            if (appendDataBoundItems)
                ddl.Items.Add(new ListItem("Select", "0"));
            ddl.DataSource = dataSource;
            ddl.DataTextField = dataTextField;
            ddl.DataValueField = dataValueField;
            ddl.DataBind();
            if (ddl.Items.FindByValue(selectedValue) != null)
                ddl.SelectedValue = selectedValue;
            ddl.Enabled = enabled;
        }
        public static void PopulateDropdown<T>(DropDownList ddl, List<T> dataSource, string dataTextField, string dataValueField, string selectedValue = "0", bool enabled = true, bool appendDataBoundItems = true)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = appendDataBoundItems;
            if (appendDataBoundItems)
                ddl.Items.Add(new ListItem("Select", "0"));
            ddl.DataSource = dataSource;
            ddl.DataTextField = dataTextField;
            ddl.DataValueField = dataValueField;
            ddl.DataBind();
            if (ddl.Items.FindByValue(selectedValue) != null)
                ddl.SelectedValue = selectedValue;
            ddl.Enabled = enabled;
        }

        #region Export to Excel
        public static string ExportToExcel(string FileName, string siteMapPath, DataTable dtRecords, bool IsEditable, string FilterCriteria, String Sheetname = "Eported Data", bool? showHeader = true)
        {
            try
            {

                string ExportFileName = GenerateExcelFile(FileName, siteMapPath, dtRecords, IsEditable, FilterCriteria, Sheetname, (bool)showHeader);
                DownloadFile(ExportFileName);
                return ExportFileName;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string ExportToExcel(string FileName, string siteMapPath, DataSet dsRecords, bool IsEditable, string FilterCriteria, Dictionary<string, int> dicSheetNameAndDtNo, Dictionary<int, string> DtHeaders = null)
        {
            try
            {
                string ExportFileName = GenerateExcelFile(FileName, siteMapPath, dsRecords, IsEditable, FilterCriteria, dicSheetNameAndDtNo, DtHeaders);
                DownloadFile(ExportFileName);
                return ExportFileName;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string GenerateExcelFile(string FileName, string siteMapPath, DataTable dtRecords, bool IsEditable, string FilterCriteria, String Sheetname = null, bool showHeader = true)
        {
            try
            {
                using (ExcelPackage pkg = new ExcelPackage())
                {
                    BaseClass bc = new BaseClass();

                    string UploadFolderPath = "~/Temp/";
                    string fileName = bc.UserDetails.UserID + "_" + FileName + "_" + DateTime.Now.Ticks.ToString().Substring(7) + ".xlsx";
                    string ExportFileName = UploadFolderPath + fileName;

                    //create directory if not exist
                    if (System.IO.Directory.Exists(HttpContext.Current.Server.MapPath(UploadFolderPath)) == false)
                    {
                        System.IO.Directory.CreateDirectory(HttpContext.Current.Server.MapPath(UploadFolderPath));
                    }
                    ExcelWorksheet sheet = pkg.Workbook.Worksheets.Add(Sheetname);
                    int headerStart = 1;
                    if (showHeader)
                    {
                        //add Praant logo at left corner
                        System.Drawing.Image i = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(bc.UserDetails.LogoFilePath));
                        ExcelPicture pic = sheet.Drawings.AddPicture("OrganizationLogo", HttpContext.Current.Server.MapPath(bc.UserDetails.LogoFilePath));
                        pic.SetPosition(0, 0);
                        pic.SetSize(240, 60);

                        sheet.Cells[1, 1, 3, 3].Merge = true;//space for logo

                        //insert site map path at top
                        ExcelRange cellSitemapPath = sheet.Cells[1, 5, 1, 8];
                        cellSitemapPath.Merge = true;
                        cellSitemapPath.Value = siteMapPath;
                        cellSitemapPath.Style.Font.Bold = true;

                        // insert FilterCriteria
                        if (FilterCriteria.Length > 0)
                        {
                            ExcelRange cellFilterCriteria = sheet.Cells[2, 5, 2, 6];

                            cellFilterCriteria.Merge = true;
                            cellFilterCriteria.Style.Font.Bold = true;
                            cellFilterCriteria.Value = "FilterCriteria :";
                        }

                        string[] FilterCriteriaArray = FilterCriteria.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                        headerStart = 3;
                        //insert FilterCriteria row by row
                        for (int iCol = 0; iCol < FilterCriteriaArray.Length; iCol++)
                        {
                            sheet.Cells[iCol + 3, 5].Style.Font.Bold = true;
                            sheet.Cells[iCol + 3, 5].Value = FilterCriteriaArray[iCol].ToString().Substring(0, (FilterCriteriaArray[iCol].ToString().IndexOf(':') + 1));
                            sheet.Cells[iCol + 3, 6].Value = FilterCriteriaArray[iCol].ToString().Substring((FilterCriteriaArray[iCol].ToString().IndexOf(':') + 1));
                            headerStart++;
                        }
                        headerStart++;
                    }
                    //insert datatable
                    sheet.Cells[headerStart, 1].LoadFromDataTable(dtRecords, true);
                    ExcelRange headers = sheet.Cells[headerStart, 1, headerStart, dtRecords.Columns.Count];
                    headers.Style.Font.Bold = true;
                    headers.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    headers.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    headers.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    headers.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    sheet.Cells[sheet.Dimension.Address].AutoFitColumns();

                    if (!IsEditable)
                    {
                        sheet.Protection.IsProtected = IsEditable;
                        sheet.Protection.SetPassword(bc.UserDetails.UserName);
                    }
                    pkg.SaveAs(new FileInfo(HttpContext.Current.Server.MapPath(ExportFileName)));
                    return ExportFileName;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static string GenerateExcelFile(string FileName, string siteMapPath, DataSet dsRecords, bool IsEditable, string FilterCriteria, Dictionary<string, int> dicSheetNameAndDtNo, Dictionary<int, string> DtHeaders = null)
        {
            try
            {
                using (ExcelPackage pkg = new ExcelPackage())
                {
                    BaseClass bc = new BaseClass();

                    string UploadFolderPath = "~/Temp/";
                    string fileName = bc.UserDetails.UserID + "_" + FileName + "_" + DateTime.Now.Ticks.ToString().Substring(7) + ".xlsx";
                    string ExportFileName = UploadFolderPath + fileName;

                    //create directory if not exist
                    if (System.IO.Directory.Exists(HttpContext.Current.Server.MapPath(UploadFolderPath)) == false)
                    {
                        System.IO.Directory.CreateDirectory(HttpContext.Current.Server.MapPath(UploadFolderPath));
                    }
                    //add Praant logo at left corner
                    int sheetNo = 1, DtNo = 0;
                    foreach (KeyValuePair<string, int> data in dicSheetNameAndDtNo) //KeyValuePair<string, Int16> author in AuthorList
                    {
                        ExcelWorksheet sheet = pkg.Workbook.Worksheets.Add(data.Key);
                        System.Drawing.Image i = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(bc.UserDetails.LogoFilePath));
                        ExcelPicture pic = sheet.Drawings.AddPicture("OrganizationLogo", HttpContext.Current.Server.MapPath(bc.UserDetails.LogoFilePath));
                        pic.SetPosition(0, 0);
                        pic.SetSize(240, 60);

                        sheet.Cells[1, 1, 3, 3].Merge = true;//space for logo

                        //insert site map path at top
                        ExcelRange cellSitemapPath = sheet.Cells[1, 5, 1, 8];
                        cellSitemapPath.Merge = true;
                        cellSitemapPath.Value = siteMapPath;
                        cellSitemapPath.Style.Font.Bold = true;

                        // insert FilterCriteria
                        if (FilterCriteria.Length > 0)
                        {
                            ExcelRange cellFilterCriteria = sheet.Cells[2, 5, 2, 6];

                            cellFilterCriteria.Merge = true;
                            cellFilterCriteria.Style.Font.Bold = true;
                            cellFilterCriteria.Value = "FilterCriteria :";
                        }

                        string[] FilterCriteriaArray = FilterCriteria.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                        int headerStart = 3;
                        //insert FilterCriteria row by row
                        for (int iCol = 0; iCol < FilterCriteriaArray.Length; iCol++)
                        {
                            sheet.Cells[iCol + 3, 5].Style.Font.Bold = true;
                            sheet.Cells[iCol + 3, 5].Value = FilterCriteriaArray[iCol].ToString().Substring(0, (FilterCriteriaArray[iCol].ToString().IndexOf(':') + 1));
                            sheet.Cells[iCol + 3, 6].Value = FilterCriteriaArray[iCol].ToString().Substring((FilterCriteriaArray[iCol].ToString().IndexOf(':') + 1));
                            headerStart++;
                        }
                        headerStart++;

                        //insert datatable=
                        int NomOfDt = DtNo + data.Value;
                        for (int k = DtNo; k < NomOfDt; k++)
                        {
                            DataTable dt = dsRecords.Tables[k];
                            if (dt.Rows.Count > 0)
                            {
                                if (DtHeaders != null && DtHeaders.ContainsKey(DtNo))
                                {
                                    ExcelRange dtHeaderCell = sheet.Cells[headerStart, 1, headerStart, dt.Columns.Count];
                                    dtHeaderCell.Value = DtHeaders[DtNo];
                                    dtHeaderCell.Merge = true;
                                    headerStart++;
                                }
                                sheet.Cells[headerStart, 1].LoadFromDataTable(dt, true);
                                ExcelRange headers = sheet.Cells[headerStart, 1, headerStart, dt.Columns.Count];
                                headers.Style.Font.Bold = true;
                                headers.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                                headers.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                                headers.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                headers.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                sheet.Cells[sheet.Dimension.Address].AutoFitColumns();
                                headerStart = headerStart + dt.Rows.Count + 2;
                            }
                            DtNo = k + 1;
                        }

                        if (!IsEditable)
                        {
                            sheet.Protection.IsProtected = IsEditable;
                            sheet.Protection.SetPassword(bc.UserDetails.UserName);
                        }
                        sheetNo++;
                    }
                    pkg.SaveAs(new FileInfo(HttpContext.Current.Server.MapPath(ExportFileName)));
                    return ExportFileName;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static void DownloadFile(string FileName)
        {
            try
            {

                WebClient req = new WebClient();
                HttpResponse response = HttpContext.Current.Response;
                response.Clear();
                response.ClearContent();
                response.ClearHeaders();
                response.Buffer = true;

                response.AddHeader("Content-Disposition", "attachment;filename=\"" + System.IO.Path.GetFileName(HttpContext.Current.Server.MapPath(FileName)) + "\"");
                byte[] data = req.DownloadData(HttpContext.Current.Server.MapPath(FileName));
                response.BinaryWrite(data);
                response.End();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                try
                {
                    System.IO.File.Delete(HttpContext.Current.Server.MapPath(FileName));
                }
                catch (Exception)
                {

                }

            }

        }
        #endregion

        #region Security Methods
        public static string Encrypt(string clearText, string key)
        {
            string EncryptionKey = key;
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string Decrypt(string cipherText, string key)
        {
            string EncryptionKey = key;
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        #endregion

        #region Send Email
        //public static void SendEmail(string emailTo, string emailCC, string emailSubject, string emailBody, FileUpload fuAttachments, bool isBodyHTML = true)
        //{
        //    using (MailMessage mail = new MailMessage())
        //    {
        //        BaseClass bc = new BaseClass();
        //        OrganizationMasterBAL org = OrganizationMasterDAL.GetOrganizations(bc.null, PageSize: 1)[0];
        //        SmtpClient SmtpServer = new SmtpClient(org.InfoEmailHostName);
        //        mail.From = new MailAddress(org.InfoEmail, bc.UserDetails.OrganizationName);
        //        mail.ReplyToList.Add(new MailAddress(bc.UserDetails.Email));
        //        mail.To.Add(HttpUtility.HtmlEncode(emailTo.Trim()));
        //        if (emailCC != null && !emailCC.Trim().Equals(""))
        //            mail.CC.Add(HttpUtility.HtmlEncode(emailCC.Trim()));
        //        mail.Subject = emailSubject.Trim();
        //        mail.Body = emailBody;
        //        mail.IsBodyHtml = isBodyHTML;

        //        if (fuAttachments.HasFiles)
        //        {
        //            foreach (HttpPostedFile attachment in fuAttachments.PostedFiles)
        //            {
        //                string FileName = Path.GetFileName(attachment.FileName);
        //                mail.Attachments.Add(new Attachment(attachment.InputStream, FileName));
        //            }
        //        }

        //        SmtpServer.Port = (int)org.InfoEmailPort;
        //        SmtpServer.Credentials = new System.Net.NetworkCredential(org.InfoEmail, org.InfoEmailPassword);
        //        SmtpServer.EnableSsl = true;
        //        SmtpServer.Send(mail);
        //    }
        //}

        //public static void SendEmail(string emailTo, string emailCC, string emailSubject, string emailBody, List<string> attachments, bool isBodyHTML = true)
        //{
        //    try
        //    {
        //        using (MailMessage mail = new MailMessage())
        //        {
        //            BaseClass bc = new BaseClass();
        //            OrganizationMasterBAL org = OrganizationMasterDAL.GetOrganizations(bc.null, PageSize: 1)[0];
        //            SmtpClient SmtpServer = new SmtpClient(org.InfoEmailHostName);
        //            mail.From = new MailAddress(org.InfoEmail, bc.UserDetails.OrganizationName);
        //            mail.ReplyToList.Add(new MailAddress(bc.UserDetails.Email));
        //            mail.To.Add(HttpUtility.HtmlEncode(emailTo.Trim()));
        //            if (!string.IsNullOrWhiteSpace(emailCC))
        //                mail.CC.Add(HttpUtility.HtmlEncode(emailCC.Trim()));
        //            mail.Subject = emailSubject.Trim();
        //            mail.Body = emailBody;
        //            mail.IsBodyHtml = isBodyHTML;

        //            foreach (string a in attachments)
        //            {
        //                mail.Attachments.Add(new Attachment(HttpContext.Current.Server.MapPath(@"~/Temp/" + a)) { Name = a.Split('_')[1] });
        //            }

        //            SmtpServer.Port = (int)org.InfoEmailPort;
        //            SmtpServer.Credentials = new System.Net.NetworkCredential(org.InfoEmail, org.InfoEmailPassword);
        //            SmtpServer.EnableSsl = true;
        //            SmtpServer.Send(mail);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        foreach (string a in attachments)
        //        {
        //            if (!string.IsNullOrWhiteSpace(a))
        //                File.Delete(HttpContext.Current.Server.MapPath(@"~/Temp/" + a));
        //        }
        //    }
        //}

        //public static void SendEmail(string emailTo, string emailCC, string emailSubject, string emailBody, List<System.Net.Mail.Attachment> mailAttachments, bool isBodyHTML = true)
        //{
        //    using (MailMessage mail = new MailMessage())
        //    {
        //        BaseClass bc = new BaseClass();
        //        OrganizationMasterBAL org = OrganizationMasterDAL.GetOrganizations(bc.null, PageSize: 1)[0];
        //        SmtpClient SmtpServer = new SmtpClient(org.InfoEmailHostName);
        //        mail.From = new MailAddress(org.InfoEmail, bc.UserDetails.OrganizationName);
        //        mail.ReplyToList.Add(new MailAddress(bc.UserDetails.Email));
        //        mail.To.Add(HttpUtility.HtmlEncode(emailTo.Trim()));
        //        if (emailCC != null && !emailCC.Trim().Equals(""))
        //            mail.CC.Add(HttpUtility.HtmlEncode(emailCC.Trim()));
        //        mail.Subject = emailSubject.Trim();
        //        mail.Body = emailBody;
        //        mail.IsBodyHtml = isBodyHTML;

        //        foreach (System.Net.Mail.Attachment attachment in mailAttachments)
        //        {
        //            mail.Attachments.Add(attachment);
        //        }

        //        SmtpServer.Port = (int)org.InfoEmailPort;
        //        SmtpServer.Credentials = new System.Net.NetworkCredential(org.InfoEmail, org.InfoEmailPassword);
        //        SmtpServer.EnableSsl = true;
        //        SmtpServer.Send(mail);
        //    }
        //}
        //public static void SendEmail(string emailTo, string emailCC, string emailSubject, string emailBody, bool isBodyHTML = true)
        //{
        //    using (MailMessage mail = new MailMessage())
        //    {
        //        BaseClass bc = new BaseClass();
        //        OrganizationMasterBAL org = OrganizationMasterDAL.GetOrganizations(bc.null, PageSize: 1)[0];
        //        SmtpClient SmtpServer = new SmtpClient(org.InfoEmailHostName);
        //        mail.From = new MailAddress(org.InfoEmail, bc.UserDetails.OrganizationName);
        //        mail.ReplyToList.Add(new MailAddress(bc.UserDetails.Email));
        //        mail.To.Add(HttpUtility.HtmlEncode(emailTo.Trim()));
        //        if (emailCC != null && !emailCC.Trim().Equals(""))
        //            mail.CC.Add(HttpUtility.HtmlEncode(emailCC.Trim()));
        //        mail.Subject = emailSubject.Trim();
        //        mail.Body = emailBody;
        //        mail.IsBodyHtml = isBodyHTML;

        //        SmtpServer.Port = (int)org.InfoEmailPort;
        //        SmtpServer.Credentials = new System.Net.NetworkCredential(org.InfoEmail, org.InfoEmailPassword);
        //        SmtpServer.EnableSsl = true;
        //        SmtpServer.Send(mail);
        //    }
        //}
        #endregion

        #region Send SMS
        /// <summary>
        /// This Method provides facility to send Transactional SMS 
        /// </summary>
        /// <param name="toMobileNo">Comma Separated Mobile nos with ISDCode e.g.919833486870,919819062701</param>
        /// <param name="smsText">SMS Text to be sent</param>
        //public static void SendSMSTr(string toMobileNo, string smsText)
        //{
        //    Common.SendSMSTr((new BaseClass()).toMobileNo, smsText);
        //}
        #endregion

        #region Function for Converting Number(s) to Words

        public static string NumberToWord(string number)
        {
            string words = String.Empty;
            string[] numArray = number.Split('.');
            numArray = numArray.Where(n => Convert.ToInt32(n) > 0).ToArray();
            foreach (string num in numArray)
            {
                if (numArray.Length > 1 && num == numArray[1])
                    words += " And ";
                int flag = 0; int lflag = 0;

                string[] places = { "Ones", "Ten", "Hundred", "Thousand", "Ten Thousand", "Lakh", "Ten lakh", "Crore", "Ten Crore", "Billon" };

                char[] a = num.ToCharArray();

                Array.Reverse(a);

                if (a.Length >= 2)
                {
                    for (int i = a.Length - 1; i >= 0; i--)
                    {
                        if (i % 2 == 0 && i > 2)
                        {
                            if (int.Parse(a[i].ToString()) > 1)
                            {
                                if (int.Parse(a[i - 1].ToString()) == 0)
                                {
                                    words = words + getNumberStringty(int.Parse(a[i].ToString())) + " " + places[i - 1] + " ";
                                }
                                else
                                {
                                    words = words + getNumberStringty(int.Parse(a[i].ToString())) + " ";
                                }
                            }

                            else if (int.Parse(a[i].ToString()) == 1)
                            {
                                if (int.Parse(a[i - 1].ToString()) == 0)
                                {
                                    words = words + "Ten" + " ";
                                }
                                else
                                {
                                    words = words + getNumberStringteen(int.Parse(a[i - 1].ToString())) + " ";
                                }

                                flag = 1;
                            }
                        }
                        else
                        {
                            if (i == 1 || i == 0)
                            {
                                if (int.Parse(a[i].ToString()) > 1)
                                {
                                    words = words + getNumberStringty(int.Parse(a[i].ToString())) + " " + getNumberString(int.Parse(a[0].ToString())) + " ";
                                    break;
                                }
                                else if (int.Parse(a[i].ToString()) == 1)
                                {
                                    if (int.Parse(a[i - 1].ToString()) == 0)
                                    {
                                        words = words + "Ten" + " ";
                                    }
                                    else
                                    {
                                        words = words + getNumberStringteen(int.Parse(a[i - 1].ToString())) + " ";
                                    }
                                    break;
                                }

                                else if (int.Parse(a[i - 1].ToString()) != 0)
                                {
                                    words = words + getNumberString(int.Parse(a[i - 1].ToString())) + " ";
                                    break;
                                }
                                else
                                {
                                    break;
                                }
                            }

                            else
                            {
                                if (flag == 0)
                                {
                                    for (int l = i; l >= 0; l--)
                                    {
                                        if (int.Parse(a[l].ToString()) != 0)
                                        {
                                            lflag = 1;
                                        }
                                    }

                                    if (lflag == 1 && int.Parse(a[i].ToString()) != 0)
                                    {
                                        words = words + getNumberString(int.Parse(a[i].ToString())) + " " + places[i] + " ";
                                        lflag = 0;
                                    }
                                    else if (lflag == 0)
                                    {
                                        lflag = 0;
                                        break;
                                    }
                                }
                                else
                                {
                                    words = words + " " + places[i] + " ";
                                    flag = 0;
                                }
                            }
                        }
                    }
                }
                else
                {
                    words = getNumberString(int.Parse(a[0].ToString()));
                }
            }
            return words.Trim() + (numArray.Length > 1 ? " Paisa" : "") + " Only";
        }

        static string getNumberString(int num)
        {
            string Word = String.Empty;

            switch (num)
            {
                case 1:
                    Word = "One";
                    break;
                case 2:
                    Word = "Two";
                    break;
                case 3:
                    Word = "Three";
                    break;
                case 4:
                    Word = "Four";
                    break;
                case 5:
                    Word = "Five";
                    break;
                case 6:
                    Word = "Six";
                    break;
                case 7:
                    Word = "Seven";
                    break;
                case 8:
                    Word = "Eight";
                    break;
                case 9:
                    Word = "Nine";
                    break;
            }

            return Word;
        }

        static string getNumberStringty(int num)
        {

            string Word = String.Empty;

            switch (num)
            {
                case 2:
                    Word = "Twenty";
                    break;
                case 3:
                    Word = "Thirty";
                    break;
                case 4:
                    Word = "Fourty";
                    break;
                case 5:
                    Word = "Fifty";
                    break;
                case 6:
                    Word = "Sixty";
                    break;
                case 7:
                    Word = "Seventy";
                    break;
                case 8:
                    Word = "Eighty";
                    break;
                case 9:
                    Word = "Ninety";
                    break;
            }
            return Word;
        }

        static string getNumberStringteen(int num)
        {

            string Word = String.Empty;

            switch (num)
            {
                case 1:
                    Word = "Eleven";
                    break;
                case 2:
                    Word = "Twelve";
                    break;
                case 3:
                    Word = "Thirteen";
                    break;
                case 4:
                    Word = "Fourteen";
                    break;
                case 5:
                    Word = "Fifteen";
                    break;
                case 6:
                    Word = "Sixteen";
                    break;
                case 7:
                    Word = "Seventeen";
                    break;
                case 8:
                    Word = "Eighteen";
                    break;
                case 9:
                    Word = "Nineteen";
                    break;
            }
            return Word;
        }

        #endregion

        #endregion

        #region DataTables

        public static DataTable getStaticMasterDT()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("StaticID", typeof(Int32));
            dt.Columns.Add("EntityType", typeof(String));
            dt.Columns.Add("Code", typeof(String));
            dt.Columns.Add("CodeForDisplay", typeof(String));
            dt.Columns.Add("Description", typeof(String));
            dt.Columns.Add("IsActive", typeof(Boolean));

            return dt;
        }

        public static DataTable GetUserManagerDT()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("UserManagerID", typeof(int));
            dt.Columns.Add("UserID", typeof(int));
            dt.Columns.Add("ManagerID", typeof(int));
            dt.Columns.Add("FromDate", typeof(DateTime));
            dt.Columns.Add("ToDate", typeof(DateTime));
            dt.Columns.Add("Comment", typeof(string));
            dt.Columns.Add("IsActive", typeof(bool));

            return dt;
        }
        public static DataTable GetUserPageDT()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("UserPageID", typeof(int));
            dt.Columns.Add("ViewEnabled", typeof(bool));
            dt.Columns.Add("AddEnabled", typeof(bool));
            dt.Columns.Add("EditEnabled", typeof(bool));
            dt.Columns.Add("PrintEnabled", typeof(bool));
            dt.Columns.Add("ExportEnabled", typeof(bool));
            dt.Columns.Add("IsActive", typeof(bool));

            return dt;
        }
        public static DataTable GetUserRoleDT()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("UserRoleID", typeof(int));
            dt.Columns.Add("UserID", typeof(int));
            dt.Columns.Add("RoleID", typeof(int));
            dt.Columns.Add("Pages", typeof(string));
            dt.Columns.Add("IsActive", typeof(bool));

            return dt;
        }

        public static DataTable GetInventoryMovementDT()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("InventoryMovementID", typeof(int));
            dt.Columns.Add("ItemID", typeof(int));
            dt.Columns.Add("FromLocationID", typeof(int));
            dt.Columns.Add("ToLocationID", typeof(int));
            dt.Columns.Add("BatchID", typeof(int));
            dt.Columns.Add("Quantity", typeof(double));
            dt.Columns.Add("MovementDate", typeof(string));
            dt.Columns.Add("SalesOrderID", typeof(int));
            dt.Columns.Add("DeliveryReference", typeof(string));
            dt.Columns.Add("Remark", typeof(string));
            dt.Columns.Add("IsActive", typeof(bool));

            return dt;
        }

        public static DataTable GetSalesOrderLineGrid()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("SaleOrderLineID", typeof(int));
            dt.Columns.Add("SalesOrderID", typeof(int));
            dt.Columns.Add("ItemID", typeof(int));
            dt.Columns.Add("Quantity", typeof(double));
            dt.Columns.Add("Rate", typeof(double));
            dt.Columns.Add("CGSTRate", typeof(double));
            dt.Columns.Add("SGSTRate", typeof(double));
            dt.Columns.Add("IGSTRate", typeof(double));
            dt.Columns.Add("BatchID", typeof(int));
            dt.Columns.Add("IsActive", typeof(bool));

            return dt;
        }
        #endregion
    }
}