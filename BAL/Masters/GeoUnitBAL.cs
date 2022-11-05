using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class GeoUnitBAL
    {
        public int GeoUnitID { get; set; }
        public string GeoUnitName { get; set; }
        public int? LevelID { get; set; }
        public int? DisplaySequence { get; set; }
        public int? ParentMahaanagarID { get; set; }
        public int? ParentVibhaagID { get; set; }
        public int? ParentBhaagID { get; set; }
        public int? ParentNagarID { get; set; }
        public int? ParentShaharID { get; set; }
        public int? ParentMandalID { get; set; }
        public int? ParentGraamID { get; set; }
        public int? ParentVastiID { get; set; }
        public bool? HasGraaminKshetra { get; set; }
        public bool? IsActive { get; set; }
    }
}
