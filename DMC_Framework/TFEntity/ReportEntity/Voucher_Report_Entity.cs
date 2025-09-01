using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class Voucher_Report_Entity
    {
        public string TraceNo { get; set; }
        public string customer { get; set; }
        public int user_code { get; set; }
        public string Module { get; set; }
        public string Sub_Module_Code { get; set; }
        public string Operation_Type { get; set; }
        public string accountno { get; set; }
        public string account_name { get; set; }
        public string glcode { get; set; }
        public string glhead { get; set; }
        public string Reference_No { get; set; }
        public DateTime Tdate { get; set; }
        public DateTime refdate { get; set; }
        public string trn_code { get; set; }
        public string dr_cr { get; set; }
        public decimal amount_tk { get; set; }
        public string curr_code { get; set; }
        public decimal Amount_fc { get; set; }
        public decimal total_Lc_amt { get; set; }
        public string curr_code1 { get; set; }
        public decimal fcrate { get; set; }
        public string pass_yn { get; set; }
        public string remark { get; set; }
        public string Charge_Code { get; set; }
        public string Cheque_no { get; set; }
        public string bill_no { get; set; }
        public string batchno { get; set; }
        public string bank_code { get; set; }
        public string cibt_trn_code { get; set; }
        public string advice_no { get; set; }
        public string dd_no { get; set; }
        public string orgin_respon { get; set; }
        public DateTime orgin_date { get; set; }
        public string fc_bank_code { get; set; }
        public string zone_code { get; set; }
        public string Instrument_dt { get; set; }
        public string FullTraceNo { get; set; }
        public string username { get; set; }
        public string customer_name { get; set; }
        public string dr_accountno { get; set; }
        public int pass_user_id { get; set; }
        public string pass_UserName { get; set; }

        public string particulers { get; set; }
        public string AmountFcText { get; set; }
        public string CreditAmountInWord { get; set; }
        public string DebitAmountInWord { get; set; }


        public byte[] Logo { get; set; }
    }
}
