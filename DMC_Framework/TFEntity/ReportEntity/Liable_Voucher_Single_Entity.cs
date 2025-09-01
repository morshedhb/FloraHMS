using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class Liable_Voucher_Single_Entity
    {
        public string traceno { get; set; }
        public int Sub_Module_Code { get; set; }
        public string Operation_Type { get; set; }
        public string Reference_No { get; set; }
        public DateTime Tdate { get; set; }
        public string glcode { get; set; }
        public string glhead { get; set; }
        public string accountno { get; set; }
        public string account_name { get; set; }
        public string dr_cr { get; set; }
        public string curr_code { get; set; }
        public decimal Amount_fc { get; set; }
        public decimal fcrate { get; set; }
        public decimal amount_tk { get; set; }
        public string batchno { get; set; }
        public string remark { get; set; }
        public string Branch_code { get; set; }
        public string bill_no { get; set; }
        public string bank_code { get; set; }
        public string cibt_trn_code { get; set; }
        public int advice_no { get; set; }
        public string dd_no { get; set; }
        public string orgin_respon { get; set; }
        public DateTime orgin_date { get; set; }
        public string fc_bank_code { get; set; }
        public string zone_code { get; set; }
        public DateTime Instrument_dt { get; set; }
        public string username { get; set; }
        public decimal total_lc_amt { get; set; }
        public string customer_name { get; set; }
        public string dr_accountno { get; set; }
        public decimal dr_amt { get; set; }
        public decimal cr_amt { get; set; }
        public string dr_traceNo { get; set; }
        public string cr_traceNo { get; set; }

        public string particulers { get; set; }
        public string AmountFcText { get; set; }

        public string CreditAmountInWord { get; set; }
        public string DebitAmountInWord { get; set; }

        public string passusername { get; set; }
        public byte[] Logo { get; set; }
    }
}
