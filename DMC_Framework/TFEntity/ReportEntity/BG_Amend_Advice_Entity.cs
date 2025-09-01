using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class BG_Amend_Advice_Entity
    {
        public string BG_no { get; set; }
        public DateTime expiry_date { get; set; }
        public DateTime Issue_date { get; set; }
        public int AmendmentNo { get; set; }
        public DateTime tDate { get; set; }
        public string sub_head_name { get; set; }
        public string sub_head_addr { get; set; }
        public string dr_cr { get; set; }
        public string accountno { get; set; }
        public decimal Amount { get; set; }
        public string charge_ac_name { get; set; }
        public decimal Margin_Amount { get; set; }
        public decimal Commission { get; set; }
        public decimal Stamp_Charges { get; set; }
        public decimal VAT_Commission { get; set; }
        public decimal Total { get; set; }
    }
}
