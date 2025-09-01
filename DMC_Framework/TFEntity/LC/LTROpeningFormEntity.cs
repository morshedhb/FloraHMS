using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TFEntity;
using TFEntity.General;

namespace TFEntity.LC
{
    public class LTROpeningFormEntity
    {

        /*LTR Opening Form*/

        public string loan_type { get; set; }
        public int florabank_id { get; set; }
        public int user_code { get; set; }
        public int edituser_code { get; set; }
        public string module { get; set; }
        public string accountno { get; set; }
        public string acname { get; set; }
        public string pre_add { get; set; }
        public string atype_code { get; set; }
        public decimal interest_rate { get; set; }
        public DateTime opend { get; set; }
        public int duration { get; set; }
        public string curr_code { get; set; }
        public string branch_code { get; set; }
        public DateTime Expiry_dt { get; set; }
        public string Loan_Adv { get; set; }
        public string int_period_code { get; set; }
        public string int_type { get; set; }
        public string int_rate_fv { get; set; }
        public string Deposit_OD_allowYN { get; set; }
        public string int_YN { get; set; }
        public string status { get; set; }
        public DateTime status_date { get; set; }
        public DateTime change_status_dt { get; set; }
        public string classified { get; set; }
        public DateTime classified_dt { get; set; }
        public string Excise_dutyYN { get; set; }
        public decimal margin { get; set; }
        public string customer { get; set; }
        public string forexYN { get; set; }
        public decimal limit { get; set; }
        public decimal dp { get; set; }
        public DateTime due_date { get; set; }
        public int instal_period { get; set; }
        public int classcode { get; set; }
        public decimal panel_interest_rate { get; set; }
        public string apprYN { get; set; }
        public int appr_user_code { get; set; }
        public DateTime open_sys_date { get; set; }
        public string ent_time { get; set; }
        public string appr_time { get; set; }
        public decimal instalment_pri { get; set; }
        public decimal instalment { get; set; }
        public int instalment_no { get; set; }
        public string grace_period { get; set; }
        public DateTime next_repayment_dt { get; set; }
        public string sector { get; set; }
        public string borrower_no { get; set; }
        public string auto_classifyYN { get; set; }
        public string goods_disc { get; set; }
        public string ins_co { get; set; }
        public string sanction_no { get; set; }
        public DateTime sanction_dt { get; set; }
        public string cl_no { get; set; }
        public decimal elegble_security { get; set; }
        public string economic { get; set; }
        public string security { get; set; }
        public decimal primary_security { get; set; }
        public string sbs3_bill_code { get; set; }
        public DateTime ref_date { get; set; }
        public string LC_no { get; set; }
        public string lc_type_code { get; set; }
        public DateTime LC_Open_Date { get; set; }
        public string LC_CurrCode { get; set; }
        public decimal LC_Amount_fc { get; set; }
        public decimal LC_FCRate { get; set; }
        public decimal Landed_Cost { get; set; }
        public decimal Short_Fall { get; set; }
        public string Vasel_Name { get; set; }
        public string Voyage_No { get; set; }
        public string Bill_of_Lading { get; set; }
        public DateTime Bill_of_Lading_Date { get; set; }
        public string Clearing_Agent { get; set; }
        public string phone_no { get; set; }
        public string Offset_loan_type { get; set; }
        public string Offset_loan_NO { get; set; }
        public decimal Offset_loan_FcRate { get; set; }
        public decimal Offset_amount_FC { get; set; }
        public decimal Total_offset_amount { get; set; }
        public decimal ltr_rate { get; set; }
        public decimal ltr_amount_fc { get; set; }
        public decimal ltr_amount_tk { get; set; }
        public decimal Margin_amt { get; set; }
        public DateTime Adjustment_Expect { get; set; }
        public string Merchandise { get; set; }
        public DateTime insurance_goods_exp_dt { get; set; }
        public string Bill_Ex_No { get; set; }
        public string invoice_no { get; set; }
        public DateTime date_of_store { get; set; }
        public string where_stored { get; set; }
        public DateTime insurance_godown_exp_dt { get; set; }
        public decimal duty_sales_tax { get; set; }
        public decimal CandF_charge { get; set; }
        public string ForceYN { get; set; }
        public string remarks { get; set; }
        public string O_Batchno { get; set; }
        public string Int_Batchno { get; set; }
        public string RT_Batchno { get; set; }
        public string O_BatchnoYN { get; set; }
        public string Int_BatchnoYN { get; set; }
        public string RT_BatchnoYN { get; set; }
        public string olddataYN { get; set; }
        public string other_brYN { get; set; }
        public DateTime interest_date { get; set; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }


        #region Non AD Branch

        public string non_ad_YN { get; set; }
        public string trn_Assign_Branch { get; set; }
        #endregion

        #region Tolerence
        public string toleranceYN { get; set; }
        #endregion


        /*Loan Limit Validation for LTR*/
        public decimal balance { get; set; }

        /*Duration Validation*/
        public DateTime exp_date { get; set; }

        /*Relationship Manager & Rel Monitoring Manger PopUp*/
        public string rm_id { get; set; }
        public string rm_name { get; set; }
        public string present_adds { get; set; }
        public string present_dist { get; set; }
        public string father_name { get; set; }
        public string mother_name { get; set; }
        public string present_phone { get; set; }
        public string present_email { get; set; }
        public string purpose { get; set; }



        /*Loan Investment Security PopUp*/
        public decimal recordno { get; set; }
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


        public string batchno { get; set; }


        /*Update LTR Opening Form*/
        public string OpeningYN { get; set; }
        public string RetirementYN { get; set; }
        public string ChargeYN { get; set; }


        /*Interest Rate Calculation*/
        public decimal interst_rate { get; set; }


        /*PAD No Validation*/
        public DateTime server_date { get; set; }
        public string sg_no { get; set; }
        public string lc_no { get; set; }
        public string abp_no { get; set; }
        public string btb_lc_no { get; set; }
        public int rec_count { get; set; }
        public decimal amt_fc { get; set; }

        public string accountno_out { get; set; }
        public string sg_no_out { get; set; }
        public string curr_code_usd { get; set; }
        public string lc_no_out { get; set; }
        public string status_out { get; set; }
        public string abp_no_out { get; set; }
        public string acno_count { get; set; }
        public string pad_abp_no { get; set; }




        /*Log Edit for LTR*/
        public int Log_Status { get; set; }
        public string Log_MSG { get; set; }

        /*Loan Account Authority*/
        public int Transaction_Status { get; set; }
        public string Transaction_Msg { get; set; }


        /*Other Loan Opening Form*/
        public string accountno2 { get; set; }
        public string accountno1 { get; set; }
        public string oldaccountno { get; set; }
        public string controlNo { get; set; }




        //sp_ins_ac_DP_limit
        public DateTime tdate { get; set; }
        public string flag_new { get; set; }
        public string cuslimit_id { get; set; }
        public string flag_new_ACLimit { get; set; }
        public string description { get; set; }


        public string Other_br_AC_YN { set; get; }

    }
}
