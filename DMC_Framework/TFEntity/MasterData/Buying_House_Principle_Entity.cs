using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.MasterData
{
   public class Buying_House_Principle_Entity
    {

        public string SL_NO { get; set; }
        public string Customer_ID { get; set; }
        public string Non_Cus_ID { get; set; }
        public string Approval_no { get; set; }
        public DateTime Approval_Date { get; set; }
        public string Contract_No { get; set; }
        public DateTime Expiry_date { get; set; }
        public string Remarks { get; set; }
        public int florabank_id { get; set; }
        public DateTime ServerDate { get; set; }
    }
}
