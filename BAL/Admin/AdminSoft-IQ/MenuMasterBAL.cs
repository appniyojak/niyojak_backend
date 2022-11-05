using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BAL
{
    public class MenuMasterBAL
    {
        #region Properties

        public Int32 MenuID  { get; set; }
        public string MenuName  { get; set; }
        public Int32? ParentMenuID  { get; set; }
        public Int32 DisplayOrder { get; set; }
        public string ParentMenuName  { get; set; }
        public Int32? PageID { get; set; }
        public string PageURL  { get; set; }
        public string RouteURL { get; set; }
        public string PageName { get; set; }
        public string SiteMapPath  { get; set; }
        public Boolean? ViewEnabled { get; set; }
        public Boolean? AddEnabled { get; set; }
        public Boolean? EditEnabled { get; set; }
        public Boolean? PrintEnabled { get; set; }
        public Boolean? ExportEnabled { get; set; }
        public Boolean? IsBookmarked { get; set; }
        public Boolean IsActive  { get; set; }
        public Int32 TotalRows  { get; set; }
        #endregion
    }
}
