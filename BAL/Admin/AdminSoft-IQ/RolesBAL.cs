using System;

namespace BAL
{
    public class RolesBAL
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public int? RolePageID { get; set; }
        public int? PageID { get; set; }
        public string RolePageIDs { get; set; }
        public string PageIDs { get; set; }
    }
}
