using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class PackingCredit_Entity
    {

        /////////fe_lc_open_packing_credit
        public int florabank_ID { get; set; }
        public string accountno { get; set; }
        public string lc_type_code { get; set; }
        public string control_no { get; set; }
        public string customer { get; set; }
        public string curr_code_fe { get; set; }
        public decimal fe_rate { get; set; }
        public decimal amount_fc { get; set; }
        public decimal amount_local { get; set; }
        public string Branch_code { get; set; }
        public int user_code_fe { get; set; }
        public string remarks { get; set; }
        public string retire_link_acno { get; set; }
        public string AutomatedYN { get; set; }
        public string trn_Assign_Branch { set; get; }
        public string non_ad_YN { set; get; }
        public string master_lc_no { set; get; }


        //////////Cus_ac_1_ins
        public int user_code { get; set; }
        public int edituser_code { get; set; }
        public string module { get; set; }
        public string accountno1 { get; set; }
        public string oldaccountno { get; set; }
        public string acname { get; set; }
        public string pre_add { get; set; }
        public string atype_code { get; set; }
        public decimal interest_rate { get; set; }
        public DateTime opend { get; set; }
        public int duration { get; set; }
        public string curr_code { get; set; }
        public string branch_code1 { get; set; }
        public DateTime Expiry_dt { get; set; }
        public string Loan_Adv { get; set; }
        public string int_period_code { get; set; }
        public string int_type { get; set; }
        public string int_rate_fv { get; set; }
        public string Deposit_OD_allowYN { get; set; }
        public string int_YN { get; set; }
        public string status { get; set; }
        public DateTime status_date { get; set; }
        public DateTime CHANGE_STATUS_DT { get; set; }
        public string classified { get; set; }
        public DateTime classified_dt { get; set; }
        public string Excise_dutyYN { get; set; }
        public decimal margin { get; set; }
        public string customer1 { get; set; }
        public string forexYN { get; set; }
        public decimal limit { get; set; }
        public decimal dp { get; set; }
        public DateTime due_date { get; set; }
        public int instal_period { get; set; }
        public decimal panel_interest_rate { get; set; }
        public string appryn { get; set; }
        public DateTime open_sys_date { get; set; }
        public string ent_time { get; set; }


        /////////Cus_ac_2_ins
        public string accountno2 { get; set; }
        public string sector { get; set; }
        public string borrower2_no { get; set; }
        public string auto_classifyYN { get; set; }
        public string goods_disc { get; set; }
        public string ins_co { get; set; }
        public string sanction_no { get; set; }
        public DateTime sanction_dt { get; set; }
        public string cl_no { get; set; }
        public decimal Elegble_Security { get; set; }
        public string economic { get; set; }
        public string security { get; set; }
        public string sbs3_bill_code { get; set; }
        public decimal primary_security { get; set; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }



        public DateTime tdate { get; set; }

        public string atypeCode { get; set; }

        public decimal dp_Limit { get; set; }
        public string flag_new { get; set; }

        public string cuslimit_id { get; set; }

        public string description { get; set; }
        public string flag_new_ACLimit { get; set; }


    }
}
