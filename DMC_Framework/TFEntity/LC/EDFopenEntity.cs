using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class EDFopenEntity
    {
        public int florabank_id { set; get; }
        public string atype_code { get; set; }
        public string accountno1 { get; set; }
        public DateTime opend { get; set; }
        public DateTime due_date { get; set; }
        public DateTime Expiry_dt { get; set; }
        public string customer { get; set; }
        public string acname { get; set; }
        public string pre_add { get; set; }
        public string sector { get; set; }
        public string security { get; set; }
        public string economic { get; set; }
        public string pad_no { get; set; }
        public string curr_code { get; set; }
        public Decimal Amount { get; set; }
        public Decimal fc_Rate { get; set; }
        public string paying_bank { get; set; }
        public Decimal interest_rate { get; set; }
        public string status { get; set; }
        public string cl_no { get; set; }
        public string Remarks { get; set; }
        public DateTime Application_Date { get; set; }
        public string Reimbursement_bank_code { get; set; }
        public DateTime Sanction_Date { get; set; }
        public string sanction_no { get; set; }
        public decimal primary_security { get; set; }
        public DateTime Date_of_Return { get; set; }
        public Decimal BB_interest_rate { get; set; }
        public Decimal BB_interest_amt { get; set; }
        public Decimal RB_interest_amt { get; set; }
        public string tax_id_no { get; set; }
        public string rm_name { get; set; }
        public string rm_id { get; set; }
        public string father_name { get; set; }
        public string mother_name { get; set; }
        public string per_addr { get; set; }
        public string per_dist { get; set; }
        public string account_name { get; set; }
        public string accountno { get; set; }
        public string Bal_tk { get; set; }
        public string bal_fc { get; set; }
        public string sub_head_name { get; set; }

        /*-------------fe_lc_open_edf-------------*/
        public string BTB_LC_No { get; set; }
        public string branch_code { get; set; }
        public string Accountno { get; set; }
        public int user_code { get; set; }
        public string lc_type_code { get; set; }
        public decimal libor_int_rate { get; set; }
        public Decimal Amount_FC { get; set; }
        public DateTime Negotiation_Date { get; set; }
        public string L_batchno { get; set; }
        public string RL_batchno { get; set; }
        public string O_Batchno { get; set; }
        public string O_BatchnoYN { get; set; }
        public string EX_Batchno { get; set; }
        public string EX_BatchnoYN { get; set; }
        public string RT_Batchno { get; set; }
        public string RT_BatchnoYN { get; set; }
        public string Int_Batchno { get; set; }
        public string Int_BatchnoYN { get; set; }
        public string lc_curr_code { get; set; }
        public DateTime bb_sanction_dt { get; set; }

        /*--------cus_ac_1_ins-----------*/
        public int edituser_code { get; set; }
        public string module { get; set; }
        public string oldaccountno { get; set; }
        public int duration { get; set; }
        public string Loan_Adv { get; set; }
        public string int_period_code { get; set; }
        public string int_type { get; set; }
        public string int_rate_fv { get; set; }
        public string Deposit_OD_allowYN { get; set; }
        public string int_YN { get; set; }
        public DateTime status_date { get; set; }
        public DateTime change_status_dt { get; set; }
        public string classified { get; set; }
        public DateTime classified_dt { get; set; }
        public string Excise_dutyYN { get; set; }
        public int margin { get; set; }
        public string forexYN { get; set; }
        public Decimal limit { get; set; }
        public Decimal dp { get; set; }
        public int instal_period { get; set; }
        public Decimal panel_interest_rate { get; set; }
        public string appryn { get; set; }
        public int appr_user_code { get; set; }
        public DateTime open_sys_date { get; set; }
        public string ent_time { get; set; }
        public string appr_time { get; set; }
        public int instalment_pri { get; set; }
        public Decimal instalment { get; set; }
        public int instalment_no { get; set; }
        public string grace_period { get; set; }
        public DateTime next_repayment_dt { get; set; }


        /*------------cus_ac_2_ins------------*/
        public string borrower_no { get; set; }
        public string auto_classifyYN { get; set; }
        public string goods_disc { get; set; }
        public string ins_co { get; set; }
        public DateTime sanction_dt { get; set; }
        public decimal elegble_security { get; set; }
        public string sbs3_bill_code { get; set; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }

        public string MSG { get; set; }
        public string msg_code { get; set; }


        /*---------LOAN SECURITY-----------*/
        public int recordno { get; set; }
        public string Security_code { get; set; }
        public string Security_category_code { get; set; }
        public string Ref_No { get; set; }
        public DateTime Ref_date { get; set; }
        public decimal Security_value { get; set; }
        public string Item { get; set; }
        public int qty { get; set; }
        public decimal Force_sale_value { get; set; }
        public string Location { get; set; }
        public string shipment_validity { get; set; }
        public string position_of_goods { get; set; }
        public string status_of_security { get; set; }
        public string action_taken_of_security { get; set; }
        public string ins_company { get; set; }
        public decimal ins_value { get; set; }
        public DateTime ins_expiry_dt { get; set; }
        public DateTime last_verify_date { get; set; }
        public int last_verify_id { get; set; }
        public string other_description { get; set; }
        public string control_no { get; set; }
        public string beneficiary { get; set; }
        public string sub_head_addr { get; set; }
        public string lc_no { get; set; }
        public string Tenor { get; set; }
        public Decimal avg_rate { get; set; }
        public Decimal lc_amount_tk { get; set; }
        public Decimal lc_amount_fc { get; set; }
        public Decimal amount_of_margin { get; set; }
        public Decimal lc_margin { get; set; }
        public Decimal bc_selling_rate { get; set; }
        public string curr_code_usd { get; set; }
        public Decimal amt_fc { get; set; }
        public Decimal amt_tk { get; set; }
        public Decimal available_cus_limit { get; set; }
        public string operation_type { get; set; }

        public string cuslimit_id { get; set; }
        public DateTime serverDate { get; set; }
        public string description { get; set; }
        public string flag_new_ACLimit { get; set; }


        #region Non AD Branch

        public string non_ad_YN { get; set; }
        public string trn_Assign_Branch { get; set; }
        #endregion


        public decimal BR_interest_rate { get; set; }
        public decimal interest_value { get; set; }
        public decimal principal_amt { get; set; }
        public decimal principal_amt_fc { get; set; }
    }
}