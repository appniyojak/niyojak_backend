using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class DaayitvaMasterBAL
    {
        public int DaayitvaID { get; set; }
        public string DaayitvaName { get; set; }
        public int? DaayitvaForID { get; set; }
        public bool? IsPravaasiDaayitva { get; set; }
        public bool? IsActive { get; set; }
    }
}
