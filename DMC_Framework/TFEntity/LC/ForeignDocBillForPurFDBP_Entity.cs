using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class ForeignDocBillForPurFDBP_Entity
    {
        #region fe_lc_open_bill_loan

        public string bill_no_acno { get; set; }
        public string lc_type_code { get; set; }
        public string reference_bill_no { get; set; }
        public string Master_lc_no { get; set; }
        public string master_lc_importer_name { get; set; }
        public string name_add_open_bank { get; set; }
        public decimal value_percentage { get; set; }
        public decimal fe_rate { get; set; }
        public decimal amount_fc { get; set; }
        public decimal amount_local { get; set; }
        public string bill_exchange { get; set; }
        public string bill_lading_awb { get; set; }
        public string invoice { get; set; }
        public string other { get; set; }
        public string Branch_code { get; set; }
        public int tenor { get; set; }
        public DateTime due_date { get; set; }
        public decimal realised_amt { get; set; }
        public DateTime realised_date { get; set; }
        public string name_collecting_bank { get; set; }
        public string reim_bank_code { get; set; }
        public string name_reimburse_bank { get; set; }
        public string remarks { get; set; }
        public string O_Batchno { get; set; }
        public string SD_Batchno { get; set; }
        public string EX_Batchno { get; set; }
        public string RT_Batchno { get; set; }
        public string CH_Batchno { get; set; }
        public string O_BatchnoYN { get; set; }
        public string SD_BatchnoYN { get; set; }
        public string EX_BatchnoYN { get; set; }
        public string RT_BatchnoYN { get; set; }
        public string CH_BatchnoYN { get; set; }
        public string curr_code_usd { get; set; }
        public string retire_link_acno { get; set; }
        public string CompletedYN { get; set; }
        public decimal Retention_Quota_fc { get; set; }
        public decimal Realised_Rate { get; set; }
        public decimal OD_Sight_Rate { get; set; }
        public decimal pay_order_amt { get; set; }
        public decimal FDR_Per { get; set; }
        public decimal FDR_Amt { get; set; }
        public string trn_Assign_Branch { set; get; }
        public string non_ad_YN { set; get; }

        public DateTime interest_apply_dt { set; get; }

        #endregion


        #region Cus_ac_1_ins
        public int user_code { get; set; }
        public int edituser_code { get; set; }
        public string module { get; set; }
        public string accountno { get; set; }
        public string oldaccountno { get; set; }
        public string acname { get; set; }
        public string pre_add { get; set; }
        public string atype_code { get; set; }
        public decimal interest_rate { get; set; }
        public int classcode { get; set; }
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
        public DateTime CHANGE_STATUS_DT { get; set; }
        public string classified { get; set; }
        public DateTime classified_dt { get; set; }
        public string Excise_dutyYN { get; set; }
        public decimal margin { get; set; }
        public string customer { get; set; }
        public string forexYN { get; set; }
        public decimal limit { get; set; }
        public decimal dp { get; set; }
        public DateTime due_date1 { get; set; }
        public int instal_period { get; set; }
        public decimal panel_interest_rate { get; set; }
        public string apprYN { get; set; }
        public DateTime open_sys_date { get; set; }
        public string ent_time { get; set; }
       

        #endregion

        #region Cus_ac_2_ins

        public string accountno1 { get; set; }
        public string sector { get; set; }
        public string borrower_no { get; set; }
        public string auto_classifyYN { get; set; }
        public string goods_disc { get; set; }
        public string ins_co { get; set; }
        public string sanction_no { get; set; }
        public DateTime sanction_dt { get; set; }
        public string cl_no { get; set; }
        public decimal Elegble_Security { get; set; }
        public string Economic { get; set; }
        public string security { get; set; }
        public string sbs3_bill_code { get; set; }
        public decimal Primary_Security { get; set; }
        public int rm_code { get; set; }
        public int monitor_rm_code { get; set; }
        #endregion


        public int florabankId { get; set; }
        public DateTime mServerDate { get; set; }
        public DateTime Open_sys_Date { get; set; }
        public string AccountFormat { get; set; }


        #region sp_ins_ac_DP_limit

        public DateTime tdate { get; set; }
        public string atypeCode { get; set; }
        public decimal dp_Limit { get; set; }
        #endregion


        #region sp_ins_loan_account_limit
       public string cuslimit_id { get; set; }
        public string description { get; set; }
        #endregion


        public string ControlNo { get; set; }

        /* Added by hira date:5.12.2019 order by zaman vai*/
        public DateTime ABP_Date { set; get; }

        public DateTime ABP_Maturity_Date { set; get; }
    }
}
