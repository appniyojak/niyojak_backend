using BAL;
using DAL;
using Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class SwayamsevakGhoshVishay : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            try
            {
                if (!IsPostBack)
                {
                    formTitle.InnerText = LanguageResource.EditSanghShikshan;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Swayamsevak");
        }

        [WebMethod]
        public static string GetVaadyaList()
        {
            string strVaadyaList = "";

            List<StaticMasterBAL> lst = CacheMaster.GetStatics("GhoshVishay");

            strVaadyaList = string.Join(",", lst.Select(x => x.CodeForDisplay).AsEnumerable());

            return strVaadyaList;
        }

        

    }
}