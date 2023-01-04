using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BAL
{
    public class SwayamsevakBAL
    {
        public int SwayamsevakID { get; set; }
        public string Fullname { get; set; }
        public string MobileNumber { get; set; }
        public string EmailID { get; set; }
        public int? PraantID { get; set; }
        public int? LinkedGeoUnitID { get; set; }
        public int? LinkedShaakhaaID { get; set; }
        public bool CanUseApp { get; set; }
        //public SwayamsevakDaayitva objSwayamsevakDaayitva { get; set; }
    }

    public class SwayamsevakDaayitvaBAL
    {
        public Int32 SwayamsevakID { get; set; }
        public int DaayitvaForID { get; set; }
        public int? LevelID { get; set; }
        public int? DaayitvaGeoUnitID { get; set; }
        public int? DaayitvaID { get; set; }
        public int? StartYear { get; set; }
        public int? EndYear { get; set; }
        public int? GatividhiID { get; set; }
        public int? AayaamID { get; set; }
        public int? SanghaPreritSansthaaID { get; set; }
        public string SocialOrganizationName { get; set; }
        public string OtherDesignation { get; set; }
        public string OtherRemark { get; set; }
        public bool IsCurrent { get; set; }
        public string AreaOfOperationIDs { get; set; }
        public int? MainAreaOfOperationID { get; set; }
    }
}
