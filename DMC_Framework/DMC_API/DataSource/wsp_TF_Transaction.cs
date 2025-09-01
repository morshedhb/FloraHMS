using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DMC_API.DataSource
{
    public class wsp_TF_Transaction
    {
        public string Branch_Code { get; set; }
        public DateTime Server_Date { get; set; }
        public int User_Code { get; set; }
        public string LC_Reference_No { get; set; }
        public string LC_Type_Code { get; set; }
        public string module_type { get; set; }
        public string Bill_Ac_No { get; set; }
        public decimal Amount_FC { get; set; }
        public string Curr_Code { get; set; }
        public decimal FC_Rate { get; set; }
        public string Operation_Type { get; set; }
        public string FCRate_Type { get; set; }
        public string Customer { get; set; }
        public string Bank_Code { get; set; }
        public string VoucherInfo { get; set; }
        public string CustomerRemark { get; set; }
        public string AddMoreRemarkYN { get; set; } = "Y";
        public string Current_FCRate_AppliedYN { get; set; } = "N";
        public string Account_Wise_CurrencyYN { get; set; } = "N";

    }
}
