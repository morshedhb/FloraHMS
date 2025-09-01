using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class FeLcOpenCashEntity
    {

        public string lc_no { get; set; }
        public string customer { get; set; }
        public string Deposit_accountno { get; set; }
        public int user_code { get; set; }
        public string lc_type { get; set; }
        public string applicant_bank_code { get; set; }
        public string applicant_bank_party_identifier_O51A { get; set; }
        public string applicant_bank_option_type_O51A { get; set; }
        public string Beneficiary { get; set; }
        public string beneficiary_acNo_M59 { get; set; }
        public int Tenor { get; set; }
        public string goods_O45A { get; set; }
        public DateTime tdate { get; set; }
        public DateTime shipment_date { get; set; }
        public int nagotiated_days { get; set; }
        public DateTime Expire_date { get; set; }
        public DateTime actual_expiry_date { get; set; }
        public string place_of_expiry_M31D { get; set; }
        public string CountryOrigin_Code { get; set; }
        public string Pershipment { get; set; }
        public string Transhipment { get; set; }
        public string transportation_to_O44B { get; set; }
        public string loading_on_board_O44A { get; set; }
        public string LCA_NO { get; set; }
        public string IRC_No { get; set; }
        public string sector { get; set; }
        public string Reim_Account { get; set; }
        public string Reim_Bank_code { get; set; }
        public string Reim_Bank_BIC { get; set; }
        public string Reim_Bank_option_type_O53A { get; set; }
        public string reim_bank_name_address_O53 { get; set; }
        public string Remarks { get; set; }
        public string doc_required_O46A { get; set; }
        public string additional_condition_O47A { get; set; }
        public string status { get; set; }
        public string LC_Sector { get; set; }
        public string Source_of_Fund { get; set; }
        public string Branch_code { get; set; }
        public string imp_no { get; set; }
        public string Advising_bank_name_addr { get; set; }
        public string avd_bank_option_type_O57A { get; set; }
        public string adv_bank_party_identity_O57A { get; set; }
        public string Adv_bank_bic_O57A { get; set; }
        public string adv_bank_name_address_O57A { get; set; }
        public string adv_bank_location_O57A { get; set; }
        public string control_no { get; set; }
        public DateTime change_status_dt { get; set; }
        public string other_brYN { get; set; }
        public int Insurance_ID { get; set; }
        public string steamer_air_truck { get; set; }
        public string b_reg_no { get; set; }
        public string cfr_other { get; set; }
        public string CH_Confirmation { get; set; }
        public string applicant_bank { get; set; }
        public string lc_mode { get; set; }
        public string lc_payment_mode { get; set; }
        public string cover_note_no { get; set; }
        public string confirmation_instruction_M49 { get; set; }
        public string commodity_code { get; set; }
        public string port_of_loading_044E { get; set; }
        public string port_of_discharge_044F { get; set; }
        public string CountryOrigin { get; set; }
        public string Tenor_detail { get; set; }
        public string Govt_YN { get; set; }
        public decimal bin_no { get; set; }
        public string des_country_code { get; set; }
        public string org_country_code { get; set; }
        public string place_of_expiry_code { get; set; }
        public string incoterm_code { get; set; }
        public string import_type { get; set; }
        public string import_comm_type { get; set; }
        public string type_of_lc { get; set; }
        public string bank_refno { get; set; }
        public decimal lcaf_no { get; set; }
        public string sub_head_name { get; set; }
        public string sub_head_addr { get; set; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }
        public decimal customer_limit { get; set; }
        public decimal curr_balance { get; set; }
        public string Area_Code { get; set; }
        public string EXP_RegNo { get; set; }
        public decimal Credit_Limit { get; set; }
        public decimal Utilize_Limit { get; set; }
        public string Approval_Auth { get; set; }
        public string BOI_Reg { get; set; }
        public string BWareHouse { get; set; }

        public decimal bal_fc { get; set; }
        public decimal bal_tk { get; set; }


        public string trn_Assign_Branch { get; set; }

        public decimal beneficiary_bin_no { get; set; }

        public string Credit_Report_YN { get; set; }

        public string userDecissionYN { get; set; }
        public string userWorningMsg { get; set; }

        public decimal Misc_Charge { get; set; }
        public string Goods_Type { get; set; }
        public string Goods_Sector { get; set; }


        public string Special_Instruction { get; set; }

        /*Benificiary Find Customer Account*/
        public string Non_Cus_ID { get; set; }
        public string Non_Cus_Name { get; set; }
        public string Address { get; set; }
        public string Phone_No { get; set; }
        public string Email { get; set; }
        public string Contract_Person { get; set; }


        /*Insurence Company*/

        public string address { get; set; }
        public string Company { get; set; }
        public string Phone { get; set; }
        public string Fax_No { get; set; }


        /*Issuing Bank Branch List*/

        public string Bank_name { get; set; }
        public string bank_code { get; set; }
        public string zone_code { get; set; }

        /*Advise Bank Location*/
        public string BANK_NAME { get; set; }
        public string Bank_code { get; set; }
        public string Bank_Address { get; set; }
        public string COUNTRY { get; set; }

        /*IRC No*/
        public string irc_no { get; set; }


        /*Item Details*/
        public string slno { get; set; }
        public decimal quantity { get; set; }
        public string HS_code { get; set; }
        public string operation_type { get; set; }
        public string measuring_unit { get; set; }
        public decimal amount { get; set; }
        public string decription { get; set; }
        public decimal unit_price { get; set; }
        public string org_country { get; set; }
        /*Added by hira date:2.2.2020 order by zaman vai*/
        public string module { set; get; }
        public string AccountNo { set; get; }


        /*Liability Voucher*/
        public string bill_no { get; set; }

        public string Sub_Module_Code { get; set; }

        public string Module_Type { get; set; }

        public string Operation_Type { get; set; }

        public string gl_dr_accountno { get; set; }

        public string gl_cr_accountno { get; set; }

        public decimal fcrate { get; set; }
        public decimal amount_tk { get; set; }
        public string curr_code { get; set; }
        public decimal amount_fc { get; set; }
        public decimal margin { get; set; }
        public DateTime refdate { get; set; }

        public string trn_code { get; set; }

        public string Module { get; set; }

        public string textremarks { get; set; }

        public string lc_type_other_br { set; get; }
        public decimal other_branch_comm { set; get; }


        /******************multi_Trn**********************/

        public decimal traceno { set; get; }
        //public string Branch_code	{set;get;}
        //public string customer{set;get;}
        // public int  user_code	{set;get;}
        //public string Module	{set;get;}
        // public string Sub_Module_Code	{set;get;}
        //public string Operation_Type{set;get;}
        public string accountno { set; get; }
        public string Reference_No { set; get; }
        public DateTime Tdate { set; get; }
        //public DateTime refdate	{set;get;}
        //public string trn_code	{set;get;}
        public string dr_cr { set; get; }
        // public decimal amount_tk	{set;get;}
        //public string curr_code	{set;get;}
        public decimal Amount_fc { set; get; }
        //public decimal fcrate	{set;get;}	
        public string pass_yn { set; get; }
        public string remark { set; get; }
        public string batchno { set; get; }
        public int pass_user_id { set; get; }
        // public string bank_code	{set;get;}	
        public string cibt_trn_code { set; get; }
        public string advice_no { set; get; }
        public string dd_no { set; get; }
        public string orgin_respon { set; get; }
        public DateTime orgin_date { set; get; }
        public string fc_bank_code { set; get; }
        //public string zone_code	{set;get;}
        public string Charge_Code { set; get; }
        public string bCheque_no { set; get; }
        public DateTime cheque_date { set; get; }
        public decimal Adjust_traceno { set; get; }
        public DateTime Instrument_dt { set; get; }
        // public string bill_no	{set;get;}
        public int edit_user_code { set; get; }
        public string GLAccountName { set; get; }
        public string rectified_batchno { set; get; }
        public string trn_branch_code { set; get; }
        public string autotrn_yn { set; get; }
        public string onlineYN { set; get; }
        public string base_curr { set; get; }

        /***********item details*************/
        public string AdCode { set; get; }



        #region Swift
        public string O23 { get; set; }
        public string O39C { get; set; }
        public string O42C { get; set; }
        public string O42A_D { get; set; }
        public string O42A_1 { get; set; }
        public string O42A_2 { get; set; }
        public string O42D_1 { get; set; }
        public string O42D_2 { get; set; }
        public string O42M { get; set; }
        public string O42P { get; set; }
        public DateTime O44C { get; set; }
        public string O44D { get; set; }
        public string O48 { get; set; }
        public string O72 { get; set; }

        public string O39B { get; set; }

        public string applicable_rule { get; set; }

        public string narrative_m40e { get; set; }
        #endregion


        #region Draft LC
        public string isDraft { get; set; }

        #endregion

        //Added by hira date :23.06.2018
        public DateTime edit_date { get; set; }
        public int edit_user { set; get; }



        //Added by Bristi 01July2018

        public string Discounting_Bank { get; set; }
        public string creditor_country_code { get; set; }
        public string UPAS_Type { get; set; }
        public decimal All_in_Cost { get; set; }
        public decimal Interest_Rate { get; set; }
        public decimal Interest_Amt { get; set; }
        public string Instrument_Class { get; set; }
        public decimal Any_Other_Fee { get; set; }

        //Added by Bristi 17Jan2019
        public string BB_Commodity_Code { get; set; }

        public string NonAD_BranchCode { get; set; }
        // Added By Shafaet 8 Feb 2020
        public string payment_category { get; set; }
        public string economic_sector { get; set; }
    }
}
