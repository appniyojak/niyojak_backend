using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace BAL
{
    public class UserMasterBAL
    {
        #region Properties
        public int UserID { get; set; }
        public Int32? PraantID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public Boolean? IsFirstLogin { get; set; }
        public Boolean? IsLocked { get; set; }
        public bool IsActive { get; set; }
        public string PraantCode { get; set; }
        public string PraantName { get; set; }
        public string LogoFilePath { get; set; }
        public string CopyrightName { get; set; }
        public Boolean ViewEnabled { get; set; }
        public Boolean AddEnabled { get; set; }
        public Boolean EditEnabled { get; set; }
        public Boolean PrintEnabled { get; set; }
        public Boolean ExportEnabled { get; set; }
        public string RoleIDs { get; set; }
        public string Roles { get; set; }
        public string EncryptionKey { get; set; }
        public DateTime? PasswordExpiryDate { get; set; }
        public string PraantCulture { get; set; }
        public int DaayitvaGeoUnitID { get; set; }
        public string DaayitvaLevelName { get; set; }
        public string DaayitvaGeoUnitName { get; set; }
        


        #endregion
    }
}
