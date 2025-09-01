using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.SessionEntity.Voucher
{
    public class Step_1_Session_Entity
    {
        public string lcref { get; set; }
        public string lcCustomer { get; set; }
        public string psp_Curr_Code { get; set; }
        public string lc_type_code { get; set; }
        public string mod_type { get; set; }
        public string lcBill_Type { get; set; }
        public decimal psp_Amount_FC { get; set; }
        public decimal psp_FC_Rate { get; set; }
        public decimal Amount_Tk { get; set; }
    }
}
