using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BAL
{
    public class StaticMasterBAL
    {
        #region Properties
        public Int32 StaticID { get; set; }
        public string EntityType { get; set; }
        public string Code { get; set; }
        public string CodeForDisplay { get; set; }
        public string Description { get; set; }
        public int? DisplaySequence { get; set; }
        public Boolean IsActive { get; set; }
        #endregion
    }

    public class GatividhiMasterDAL
    {
        public int GatividhiID { get; set; }
        public string GatividhiName { get; set; }
        public bool IsActive { get; set; }
    }

    public class AayaamMasterDAL
    {
        public int AayaamID { get; set; }
        public string AayaamName { get; set; }
        public bool IsActive { get; set; }
    }

    public class SanghaPreritSansthaDAL
    {
        public int SanghaPreritSansthaID { get; set; }
        public string SansthaaName { get; set; }
        public bool IsActive { get; set; }
    }
}
