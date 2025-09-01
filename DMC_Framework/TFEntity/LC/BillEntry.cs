using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class BillEntry
    {
        public String BillNo { set; get; }
        public String BillEntryYN { set; get; }
        public DateTime tdate { set; get; }
        public int user_code { set; get; }
        public String branch_Code { set; get; }
        public String accountno { set; get; }
        public int florabank_id { get; set; }
        public DateTime ServerDate { get; set; }


        public string Pay_Country { get; set; }//Added by Bristi for MTBL 15-nov-2018
      
    }
}
