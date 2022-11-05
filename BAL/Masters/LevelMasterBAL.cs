using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class LevelMasterBAL
    {
        public int LevelID { get; set; }
        public string LevelName { get; set; }
        public int? Hierarchy { get; set; }
        public bool? IsActive { get; set; }
    }
}
