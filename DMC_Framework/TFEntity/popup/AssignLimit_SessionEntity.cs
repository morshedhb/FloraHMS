using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.popup
{
    public class AssignLimit_SessionEntity
    {
        public string Customer { get; set; }
        public string AccountNo { get; set; }
        public string AtypeCode { get; set; }
        public string LimitLineIds { get; set; }
        public string Module { get; set; }
        public decimal LimitAmount { set; get; }
    }
}
