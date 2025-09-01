using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.IB
{
  public  class Lc_open_IB_Entity
    {
        //--fe_lc_open_cash
        public string lc_no { get; set; }
        public string customer { get; set; }
        public string Deposit_accountno { get; set; }
        public string user_code { get; set; }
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
        public string Reim_Account { get; set; }
        public string Reim_Bank_code { get; set; }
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
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }
        public string Area_Code { get; set; }
        public string EXP_RegNo { get; set; }
        public decimal Credit_Limit { get; set; }
        public decimal Utilize_Limit { get; set; }
        public string Approval_Auth { get; set; }
        public string BOI_Reg { get; set; }
        public string BWareHouse { get; set; }
        public string ad_code { get; set; }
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
        public string Applicant_Name_Add { get; set; }
        public string Reim_Bank_BIC { get; set; }
        public string PassYN { get; set; }
        public int Auth_User { get; set; }
        public DateTime Auth_Date { get; set; }
        public decimal beneficiary_bin_no { get; set; }
        public string trn_Assign_Branch { get; set; }
        public string Special_Instruction { get; set; }
        public string Credit_Report_YN { get; set; }


        //----fe_lc_open_Cash_detail

        //  public string   lc_no	{ get; set; }
        //public int User_code	{ get; set; }
        //public DateTime tdate	{ get; set; }
        public string Curr_code { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount_FC { get; set; }
        public decimal Amount_TK { get; set; }
        public decimal Margin { get; set; }
        public decimal Amount_of_Margin { get; set; }
        public decimal total_commission_percent { get; set; }
        public decimal total_commission { get; set; }
        public decimal Actual_Commission_Percent { get; set; }
        public decimal Commission { get; set; }
        public decimal VAT_Percent { get; set; }
        public decimal vat { get; set; }
        public decimal Source_Tax_Percent { get; set; }
        public decimal source_tax { get; set; }
        //public string Branch_code	{ get; set; }
        public string batchnoliability { get; set; }
        public string marginbatchno { get; set; }
        public string CH_Batchno { get; set; }
        public string CH_BatchnoYN { get; set; }
        public string CCH_Batchno { get; set; }
        public string CCH_BatchnoYN { get; set; }
        public decimal other_branch_comm_per { get; set; }
        public decimal other_br_comm_amt { get; set; }
        public string cr_amt_tolerance_O39A { get; set; }
        public string olddataYN { get; set; }
        public decimal cross_rate { get; set; }
        public decimal tolerance_fc { get; set; }
        public decimal tolerance_amt { get; set; }
        public string margin_generatedYN { get; set; }
        public string charge_generatedYN { get; set; }
        public string payment_curr_code { get; set; }
        public string LC_AvailableBy { get; set; }
        public string Invoice_No { get; set; }
        public DateTime Invoice_Date { get; set; }
        public string LC_AvailableWith { get; set; }
        public string PSI_Name { get; set; }
        public string Charge_By { get; set; }
        public string instruction_bank { get; set; }
        public string lclimit_usedYN { get; set; }
        public string sanction_no { get; set; }
        public decimal confirmation_per { get; set; }
        public decimal confirmation_amt { get; set; }
        public string BR_wise_RefNo { get; set; }
        public string PSI_Code { get; set; }
        public string Available_by_sft_option { get; set; }
        public string Available_by_sft_party { get; set; }
        public string Available_by_sft_name_Add { get; set; }
        public string Available_by_sft_Code { get; set; }
        public string Charge_sft_text { get; set; }

        public DateTime Server_Date { get; set; }


        public string userDecissionYN { get; set; }
        public string userWorningMsg { get; set; }

        public string sub_head_name { set; get; }
        public string sub_head_addr { set; get; }

        ////Added by Bristi 20-nov-2018
        //public decimal Confirmation_Vat_Percent { get; set; }
        //public decimal Confirmation_Vat_Amt { get; set; }//

        ////Added by Bristi 17-dec-2018
        //public string MixModePayment { get; set; }//

        ////Added by Bristi 26Jan2019
        //public decimal CreditChargeAmount { get; set; }//

        ////Added by Bristi 01July2018

        //public string Discounting_Bank { get; set; }
        //public string creditor_country_code { get; set; }
        //public string UPAS_Type { get; set; }
        //public decimal All_in_Cost { get; set; }
        //public decimal Interest_Rate { get; set; }
        //public decimal Interest_Amt { get; set; }
        //public string Instrument_Class { get; set; }
        //public decimal Any_Other_Fee { get; set; }

        ////Added by Bristi 17Jan2019
        //public string BB_Commodity_Code { get; set; }

        //public string NonAD_BranchCode { get; set; }

    }
}
