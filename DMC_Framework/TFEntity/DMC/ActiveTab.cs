using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    public class ActiveTab
    {
        public string TabName { get; set; }
        public string FormID { get; set; }
        public string QueryString { get; set; }
        public dynamic dmcObject { get; set; }
    }
}
