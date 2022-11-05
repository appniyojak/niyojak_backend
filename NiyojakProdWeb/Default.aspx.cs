using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class Default : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                populateDashboard();
            }
        }
        protected void populateDashboard()
        {
            //TimeZoneInfo India_Standard_Time = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            //DateTime dateTime_Indian = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, India_Standard_Time);

            //DataTable dt = DashBoardDAL.GetBillDashboard(isActive: true, PraantID: UserDetails.PraantID,curDate: dateTime_Indian.ToString("yyyy-MM-dd"));

            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    if (dt.Rows[i]["Typ"].ToString() == "Todays")
            //        spnTodayBill.InnerText =  dt.Rows[i]["Count"].ToString() + " / " + dt.Rows[i]["TotalAmt"].ToString();
            //    if (dt.Rows[i]["Typ"].ToString() == "MTD")
            //        spnMTDBill.InnerText = dt.Rows[i]["Count"].ToString() + " / " + dt.Rows[i]["TotalAmt"].ToString();
            //    if (dt.Rows[i]["Typ"].ToString() == "YTD")
            //        spnYTDBill.InnerText = dt.Rows[i]["Count"].ToString() + " / " + dt.Rows[i]["TotalAmt"].ToString();
            //}
            //dt = DashBoardDAL.GetReceiptsDashboard(isActive: true, PraantID: UserDetails.PraantID, curDate: dateTime_Indian.ToString("yyyy-MM-dd"));

            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    if (dt.Rows[i]["Typ"].ToString() == "Todays")
            //        spnTodaysReceipt.InnerText = dt.Rows[i]["Count"].ToString() + " / " + dt.Rows[i]["TotalAmt"].ToString();
            //    if (dt.Rows[i]["Typ"].ToString() == "MTD")
            //        spnMTDReceipt.InnerText = dt.Rows[i]["Count"].ToString() + " / " + dt.Rows[i]["TotalAmt"].ToString();
            //    if (dt.Rows[i]["Typ"].ToString() == "YTD")
            //        spnYTDReceipt.InnerText = dt.Rows[i]["Count"].ToString() + " / " + dt.Rows[i]["TotalAmt"].ToString();
            //}
        }

        //protected void btnRemoveBookmark_Click(object sender, EventArgs e)
        //{
        //    MenuMasterBAL lst = new MenuMasterBAL();
        //    Button btn = (Button)sender;
        //    lst.PageID = Convert.ToInt32(btn.CommandArgument.ToString());
        //    lst.IsBookmarked = false;
        //    MenuMasterDAL.updateBookmarked(lst, UserDetails.UserID);
        //}
    }
}