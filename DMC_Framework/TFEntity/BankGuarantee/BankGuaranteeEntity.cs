using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.BankGuarantee
{
    public class BankGuaranteeEntity
    {

        public int florabankId { get; set; }
        public string Branch_code { get; set; }
        public string BG_no { get; set; }
        public DateTime Issue_date { get; set; }
        public string Customer { get; set; }
        public string Deposit_accountno { get; set; }
        public string Guarantee_issued_favouring { get; set; }
        public string local_foreign { get; set; }
        public string curr_code { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount_fc { get; set; }
        public decimal Amount_Tk { get; set; }
        public decimal margin_Percentage { get; set; }
        public decimal amount_of_margin { get; set; }
        public decimal comm_percentage { get; set; }
        public decimal amount_of_commission { get; set; }
        public decimal VAT_Percent { get; set; }
        public decimal amount_of_vat { get; set; }
        public DateTime expiry_date { get; set; }
        public int user_code { get; set; }
        public string status { get; set; }
        public DateTime cange_status_date { get; set; }
        public string Remarks { get; set; }
        public string document { get; set; }
        public decimal amt_Service { get; set; }
        public decimal vat_Service_per { get; set; }
        public decimal vat_Service_amt { get; set; }
        public string continueingYN { get; set; }
        public DateTime realised_dt { get; set; }
        public string FDR_ACno { get; set; }
        public decimal FDR_Amt { get; set; }
        public string BG_Against { get; set; }
        public decimal BG_Against_Cash_Amt { get; set; }
        public decimal Quarter_No { get; set; }
        public string BG_Type { get; set; }
        public string Main_BG_Type { get; set; }
        public string otherBG_YN { get; set; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }

        public string FDR_Amt_Values { set; get; }
        public string Beni_Name_Address { set; get; }

        public string LimitCustomer { get; set; }
        public string LimitCustomerLimitID { get; set; }
        public string LimitCusName { get; set; }
        public string LimitCusAddress { get; set; }
        public string ApplicantLimitId { get; set; }
        public int QuarterDays { get; set; }


        /*********************************/
        public decimal traceno { set; get; }
        // public string Branch_code{set;get;}
        public string customer { set; get; }
        // public int  user_code	{set;get;}
        public string Module { set; get; }
        public string Sub_Module_Code { set; get; }
        public string Operation_Type { set; get; }
        public string accountno { set; get; }
        public string Reference_No { set; get; }
        public DateTime Tdate { set; get; }
        public DateTime refdate { set; get; }
        public string trn_code { set; get; }
        public string dr_cr { set; get; }
        public decimal amount_tk { set; get; }
        // public string curr_code	{set;get;}
        // public decimal Amount_fc { set; get; }
        public decimal fcrate { set; get; }
        public string pass_yn { set; get; }
        public string remark { set; get; }
        public string batchno { set; get; }
        public int pass_user_id { set; get; }
        public string bank_code { set; get; }
        public string cibt_trn_code { set; get; }
        public string advice_no { set; get; }
        public string dd_no { set; get; }
        public string orgin_respon { set; get; }
        public DateTime orgin_date { set; get; }
        public string fc_bank_code { set; get; }
        public string zone_code { set; get; }
        public string Charge_Code { set; get; }
        public string bCheque_no { set; get; }
        public DateTime cheque_date { set; get; }
        public decimal Adjust_traceno { set; get; }
        public DateTime Instrument_dt { set; get; }
        public string bill_no { set; get; }
        public int edit_user_code { set; get; }
        public string GLAccountName { set; get; }
        public string rectified_batchno { set; get; }
        public string trn_branch_code { set; get; }
        public string autotrn_yn { set; get; }
        public string onlineYN { set; get; }
        public string base_curr { set; get; }
        public DateTime mServerDate { get; set; }
        public int rm_id { get; set; }
        public string per_dist { get; set; }
        public string father_name { get; set; }
        public string mother_name { get; set; }
        public string per_addr { get; set; }


        /*Bristi*/

        public string sub_head_name { get; set; }
        public string sub_head_addr { get; set; }


        /*********Link FDR POPUP***************/

        public string BG_No { set; get; }
        public string FDR_acno { set; get; }
        public decimal FDR_Amount { set; get; }
        public DateTime tdate { set; get; }
        public string Remark { set; get; }



        /************Link FDR POPUP*****************/

        // public decimal traceno	{set;get;}
        public string dpAccountno { set; get; }
        //public int user_code	{set;get;}
        //public DateTime  tdate	{set;get;}
        // public int Edit_user_code	{set;get;}
        public DateTime edit_date { set; get; }
        public string branch_code { set; get; }
        public string LnAccountno { set; get; }
        public decimal Principal_amt { set; get; }
        public decimal Ln_per { set; get; }
        public decimal limit { set; get; }
        public decimal Excess_rate { set; get; }
        public string Ac_Status { set; get; }
        public DateTime Status_dt { set; get; }
        public DateTime Ln_dt { set; get; }
        public string LncloseYN { set; get; }
        public string remarks { set; get; }
        public int autho_user_code { set; get; }
        public string autho_yn { set; get; }
        public DateTime autho_date { set; get; }
        public int lien_wd_autho_user_code { set; get; }
        public string lien_wd_autho_yn { set; get; }
        public DateTime lien_wd_autho_date { set; get; }
        public string loan_other_bankYN { set; get; }
        public string other_bank_name { set; get; }
        public string other_bank_details { set; get; }

        public string credit_card_no { set; get; }
        public DateTime card_expiry_date { set; get; }

        public string LetterOfCreditNo { set; get; }
        public string BankGuarantyNo { set; get; }


        /******************Renew Popup**********************/


        public int No_of_Renew { set; get; }
        public DateTime Renew_Date { set; get; }
        public DateTime New_Expiry_DT { set; get; }
        public decimal No_of_Quarter { set; get; }
        public string Branch_Code { set; get; }
        public int User_Code { set; get; }
        public int Edit_User_Code { set; get; }






        /************End************/


        public string PrincipalAmt_Values { set; get; }
        public string ln_per_Values { set; get; }
        public string limit_Values { set; get; }
        public string excess_rate_Values { set; get; }
        public string FdRremarks_Values { set; get; }
        public string loan_other_bankYN_Values { set; get; }
        public string other_bank_name_Values { set; get; }
        public string other_bank_details_Values { set; get; }




        #region Swift Added by Bristi 9May2018
        public string Applicable_Rules_code { get; set; }
        public string Applicable_Rules { get; set; }
        public string Details_of_Guarantee { get; set; }
        public string Sender_Receiver_Info { get; set; }
        public string Further_Identification_code { get; set; }
        #endregion


        #region Swift Renwe Added by Bristi 10May2018
        public string Sender_Receiver_Info_Rnw { get; set; }
        public string Further_Identification_code_Rnw { get; set; }
        #endregion



        //Added by hira date:26.06.2018
       // public DateTime edit_date { set; get; }
        public int edit_user { set; get; }

        //added by hira date:7.02.2018
        public string Beneficiary_Bank { set; get; }

        public string DurationType { set; get; }
        public int Duration { set; get; }
    }
}
