using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BAL
{
    public class ApplicationErrorLogBAL
    {
        public Int32? UserID { get; set; }
        public string ExceptionType { get; set; }
        public string InnerException { get; set; }
        public string PageName { get; set; }
        public string StackTrace { get; set; }
    }
}
