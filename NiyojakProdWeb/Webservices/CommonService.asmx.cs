using BAL;
using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace NiyojakProdWeb
{
    /// <summary>
    /// Summary description for CommonService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class CommonService : System.Web.Services.WebService
    {
        BaseClass bc = new BaseClass();
        public CommonService()
        {
            if (bc.UserDetails == null)
                HttpContext.Current.Response.Redirect("~/Login.aspx", true);
            //Uncomment the following line if using designed components 
            //InitializeComponent();
        }

        [WebMethod(EnableSession = true)]
        public string GetRole(int? roleID, bool? isActive)
        {
            return JsonConvert.SerializeObject(RolesDAL.GetRole(roleID, bc.UserDetails.PraantID, isActive));
        }

        [WebMethod(EnableSession = true)]
        public string GetUsers(int? userID, int? branchID, bool? isActive)
        {
            return JsonConvert.SerializeObject(UserMasterDAL.GetUsers((Int32)bc.UserDetails.PraantID, userID, isActive));
        }

        [WebMethod(EnableSession = true)]
        public string GetAllUsers(int? userID = null, bool? isActive = null)
        {
            return JsonConvert.SerializeObject(UserMasterDAL.GetUsers((Int32)bc.UserDetails.PraantID, userID, isActive));
        }
        [WebMethod(EnableSession = true)]
        public bool CheckUsername(string username)
        {
            return UserMasterDAL.CheckUsername((Int32)bc.UserDetails.PraantID, username);
        }

        [WebMethod(EnableSession = true)]
        public List<StaticMasterBAL> GetStatics(int? staticID, string entityType1, string entityType2, string code, bool? isActive)
        {
            if (entityType2 == null)
                return StaticMasterDAL.GetStatics((Int32)bc.UserDetails.PraantID, staticID, entityType1, code, isActive);
            else
                return StaticMasterDAL.GetStatics((Int32)bc.UserDetails.PraantID, staticID, entityType1, code, isActive).Concat(StaticMasterDAL.GetStatics((Int32)bc.UserDetails.PraantID, staticID, entityType2, code, isActive)).ToList();
        }

        [WebMethod(EnableSession = true)]
        public string GetGeoUnitMasterDetails(string LevelName, string BhaagID,string NagarID,string ShaharID,string MandalID,string GraamID,
                                    string VastiID)
        {
            string str = "";

            str = JsonConvert.SerializeObject(GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: (int)bc.UserDetails.PraantID,
                                                ParentBhaagID: (BhaagID == "0" || BhaagID == "") ? null : (int?)Convert.ToInt32(BhaagID),
                                                ParentNagarID: (NagarID == "0" || NagarID == "") ? null : (int?)Convert.ToInt32(NagarID),
                                                ParentShaharID: (ShaharID == "0" || ShaharID == "") ? null : (int?)Convert.ToInt32(ShaharID),
                                                ParentMandalID: (MandalID == "0" || MandalID == "") ? null : (int?)Convert.ToInt32(MandalID),
                                                ParentGraamID: (GraamID == "0" || GraamID == "") ? null : (int?)Convert.ToInt32(GraamID),
                                                ParentVastiID: (VastiID == "0" || VastiID == "") ? null : (int?)Convert.ToInt32(VastiID),
                                                LevelName: LevelName,
                                                isActive: true));
            return str;
        }


        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
    }
}
