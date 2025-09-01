using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class Voucher_Info_Entity
    {
        public string customer { get; set; }
        public string reference_no { get; set; }
        public string bill_no { get; set; }
        public DateTime tdate { get; set; }
        public string Module { get; set; }
        public string operation_type { get; set; }
        public string Operation_name { get; set; }
        public string accountno { get; set; }
        public string dr_cr { get; set; }
        public decimal amount_tk { get; set; }
        public string Charge_Code { get; set; }
        public string charge_Name { get; set; }
        public string rep_sequence { get; set; }
        public string sub_module_code { get; set; }
        public decimal total_amt { get; set; }
        public string glcode { get; set; }
        public string remark { get; set; }
    }
}
