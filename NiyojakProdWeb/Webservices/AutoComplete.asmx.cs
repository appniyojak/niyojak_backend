using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace NiyojakProdWeb
{
    /// <summary>
    /// Summary description for AutoComplete
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class AutoComplete : System.Web.Services.WebService
    {
        [WebMethod(EnableSession = true)]
        public string[] GetUsers(string prefixText, int count)
        {
            BaseClass bc = new BaseClass();
            DataTable dt = UserMasterDAL.GetAutocompleteUsers((Int32)bc.UserDetails.PraantID, prefixText, count, true);
            string[] Users = new string[dt.Rows.Count];
            foreach (DataRow dr in dt.Rows)
            {
                Users[dt.Rows.IndexOf(dr)] = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["UserName"].ToString(), dr["UserID"].ToString());
            }
            return Users;
        }

        [WebMethod(EnableSession = true)]
        public string[] GetGeoLevelsForAutoComplete(string prefixText, int count)
        {
            BaseClass bc = new BaseClass();
            DataTable dt = LevelMasterDAL.GetGeoLevelsForAutoComplete(prefixText, count, true, bc.UserDetails.PraantID);
            string[] level = new string[dt.Rows.Count];
            foreach (DataRow dr in dt.Rows)
            {
                level[dt.Rows.IndexOf(dr)] = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["LevelName"].ToString(), dr["LevelID"].ToString());
            }
            return level;
        }

        

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
    }
}
