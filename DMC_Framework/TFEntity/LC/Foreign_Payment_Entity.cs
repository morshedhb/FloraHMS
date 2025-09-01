using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Foreign_Payment_Entity
    {
       public string Serial_No { get; set; }
        public DateTime tdate { get; set; }
        public string LC_No { get; set; }
        public string payment_ref { get; set; }
        public string curr_code { get; set; }
        public decimal rate { get; set; }
        public decimal amount_fc { get; set; }
        public decimal amount_tk { get; set; }
        public string accountno { get; set; }
        public string paying_bank { get; set; }
        public string receive_bank { get; set; }
        public string advice_no { get; set; }
        public string description { get; set; }
        public string remarks { get; set; }
        public string customer { get; set; }
        public int user_code { get; set; }
        public string branch_code { get; set; }
        public string beneficiary { get; set; }
        public string intermediary_ins { get; set; }
        public string LC_Type_Code { get; set; }
        public string payment_mode { get; set; }
        public decimal tt_rate { get; set; }
        public string ImportYN { get; set; }
        public string Ref_of_Forwarding_Bank { get; set; }
        public string Contract_no { get; set; }
        public DateTime Contract_dt { get; set; }
        public string Bill_of_Lading_No { get; set; }
        public DateTime Bill_of_Lading_dt { get; set; }
        public string IMP_No { get; set; }
        public DateTime IMP_dt { get; set; }
        public decimal margin_amount { get; set; }
        public string status { get; set; }
        public string myear { get; set; }
        public string Doc_no { set; get; }
        public string PassYN { set; get; }
    }
}
