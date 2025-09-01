using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.Remittance
{
    public class OutwardRemittance_NonLC_Entity
    {
        public string IR_No { get; set; }
        public DateTime tDate { get; set; }
        public string Branch_Code { get; set; }
        public string Customer { get; set; }
        public string DP_Account_No { get; set; }
        public string Sender_Name { get; set; }
        public string Sender_Occupation { get; set; }
        public string Nostro_Ac_No { get; set; }
        public DateTime Sending_Date { get; set; }
        public decimal Amount_FC { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount_TK { get; set; }
        public decimal Incentive_Percent { get; set; }
        public decimal Incentive_Amount_FC { get; set; }
        public decimal Incentive_Amount_TK { get; set; }
        public DateTime Incentive_Payment_Date { get; set; }
        public string Status { get; set; }
        public int User_Code { get; set; }
        public DateTime Sys_Date { get; set; }
        public int Edit_User_Code { get; set; }
        public DateTime Edit_tDate { get; set; }
        public DateTime Edit_Sys_Date { get; set; }
        public string PassYN { get; set; }
        public int Auth_User_Code { get; set; }
        public DateTime Auth_tDate { get; set; }
        public DateTime Auth_Sys_Date { get; set; }
        public string lc_type_code { get; set; }
        public string payment_mode { get; set; }
        public string curr_code { get; set; }
        public string Module { set; get; }

        public string Country_Code { set; get; }
        public string SwiftRef61 { set; get; }
        public decimal CreditFcRate { set; get; }
        public decimal Encash_Rate { set; get; }

        public string beni_customer { set; get; }
        public string Purpose_Code { set; get; }
        public string CustomerType { set; get; }
        public string ReportingBranch { set; get; }
        public string Remarks { set; get; }
        public string FDD_No { set; get; }
        public string mode_of_payment { set; get; }

        public string AD_Code { set; get; }
        public string category_code { set; get; }
        public string beneficiary_name { set; get; }
    }
}
