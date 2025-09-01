using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class ChargeVoucherDetailsReport_LC_Entity
    {
        public string Module { get; set; }
        public string accountno { get; set; }
        public string dr_cr { get; set; }
        public decimal amount_tk { get; set; }
        public string Charge_Code { get; set; }
        public string charge_Name { get; set; }
        public string rep_sequence { get; set; }
        public int input_user { get; set; }
        public string username { get; set; }
        public int pass_user_id { get; set; }
        public string pass_user { get; set; }
        public byte[] Logo { get; set; }
        public decimal amount_fc { get; set; }
        public decimal fcrate { get; set; }
    }
}
