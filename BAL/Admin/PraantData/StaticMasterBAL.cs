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
}
