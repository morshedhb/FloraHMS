using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class Foreign_Bill_TT_Detail_Entity
    {
        public int SL_No { get; set; }
        public string FBTT_No { get; set; }
        public string IRM_No { get; set; }
        public decimal IRM_Amount { get; set; }
        public decimal IRM_Available_Amt { get; set; }
        public decimal IRM_Assign_Amt { get; set; }
        public DateTime tdate { get; set; }
        public int user_code { get; set; }
        public DateTime sys_date { get; set; }

    }
}
