using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class Pad_Voucher_Entity
    {
        public string bill_no { get; set; }
        public string accountno { get; set; }
        public string sub_head_name { get; set; }
        public string Reference_No { get; set; }
        public DateTime Tdate { get; set; }
        public string dr_cr { get; set; }
        public string curr_code { get; set; }
        public decimal fcrate { get; set; }
        public decimal Amount_fc { get; set; }
        public decimal amount_tk { get; set; }
        public decimal sum_amt_tk { get; set; }
        public string caption_name { get; set; }
    }
}
