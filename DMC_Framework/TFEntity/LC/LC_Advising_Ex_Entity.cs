using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class LC_Advising_Ex_Entity
    {
       public int florabankId { get; set; }
       public DateTime mServerDate { get; set; }
       public string year { get; set; }
       public string Ad_Code { get; set; }
      public string advice_no { get; set; }
      public string advice_to { get; set; }
      public string master_lc_no { get; set; }
      public string issuing_bank_name_addr { get; set; }
      public DateTime advising_date { get; set; }
      public string benificiary_type { get; set; }
      public string benificiary { get; set; }
      public string benificiary_code { get; set; }
      public string account_no { get; set; }
      public string curr_code { get; set; }
      public decimal amount_fc { get; set; }
      public decimal fc_rate { get; set; }
      public decimal amount_tk { get; set; }
      public int tenor { get; set; }
      public DateTime expire_date { get; set; }
      public DateTime date_of_bill_received { get; set; }
      public decimal amount_of_bill { get; set; }
      public string branch_code { get; set; }
      public string CH_Batchno { get; set; }
      public string CH_BatchnoYN { get; set; }
      public int User_Code { get; set; }
      public string instrument_type { get; set; }
      public string sequence_total { get; set; }
      public string documentary { get; set; }
      public string fb_reference_no { get; set; }
      public string Applicable_rule { get; set; }
      public string place_of_expiry { get; set; }
      public string applicant_bank_code { get; set; }
      public string issuing_bank_code { get; set; }
      public string confirming_bank_code { get; set; }
      public string advising_bank_code_1st { get; set; }
      public string advising_bank_code_2nd { get; set; }
      public string transfer_bank_code { get; set; }
      public string applicant { get; set; }
      public string tolerance { get; set; }
      public decimal max_credit_amt { get; set; }
      public string available_with { get; set; }
      public string available_by { get; set; }
      public string tenor_detail { get; set; }
      public string drawee { get; set; }
      public string mixed_pay_detail { get; set; }
      public string deferred_pay_detail { get; set; }
      public string parshipment { get; set; }
      public string transhipment { get; set; }
      public string place_of_taking { get; set; }
      public string port_of_loading { get; set; }
      public string port_of_discharge { get; set; }
      public string place_of_destination { get; set; }
      public DateTime shipment_date { get; set; }
      public string shipment_period { get; set; }
      public string des_of_goods { get; set; }
      public string doc_required { get; set; }
      public string Additional_condition { get; set; }
      public string charges { get; set; }
      public int presentation_period { get; set; }
      public string confirmation { get; set; }
      public string ins_to_negotiating_bank { get; set; }
      public string mode_of_shipment { get; set; }
      public string installmentYN { get; set; }
      public string incoterm { get; set; }
      public string advance_payment { get; set; }
      public string tracking_advice_no { get; set; }
      public string remark { get; set; }
      public string AuthenticateYN { get; set; }
      public DateTime lc_issueDT { get; set; }


        #region Swift

      public string Sender_Ref_M20 { get; set; }
      public string Ref_pre_advice_O23 { get; set; }
      public string Applicant_bank_option_type_O51A { get; set; }
      public string Applicant_bank_party_identifier_O51A { get; set; }
      public string Applicant_BIC_code_O51A { get; set; }
      public string Additional_Amnt_Covered_O39C { get; set; }
      public string Draft_at_O42C { get; set; }
      public string Confirmation_Instruction_M49 { get; set; }
      public string Reim_Bank_option_type_O53a { get; set; }
      public string Reim_Bank_code_O53a { get; set; }
      public string Reim_Bank_BIC_O53a { get; set; }
      public string Reim_Account_O53a { get; set; }
      public string Reim_bank_name_address_O53a { get; set; }
      public string Avd_bank_option_type_O57A { get; set; }
      public string Adv_bank_party_identity_O57A { get; set; }
      public string Avd_bank_bic_O57A { get; set; }
      public string Adv_bank_location_O57A { get; set; }
      public string Adv_bank_name_address_O57A { get; set; }
      public string Sender_receiver_Inf_O72 { get; set; }
      public string Drawee_Type_O42a { get; set; }
      public string Drawee_Identifier_O42a { get; set; }
      public string Drawee_Name_Address_O42a { get; set; }
      public string Drawee_BIC_O42a { get; set; }
      public string Non_Banker_Issuer_50B { get; set; }




      public string Avail_by_sft_option { get; set; }
      public string Avail_by_sft_party { get; set; }
      public string Avail_by_sft_name_Add { get; set; }
      public string confir_inst_M49 { get; set; }
      public string Doc_Credit_Code_40B { get; set; }
      public string Issuing_bank_option_type_O52A { get; set; }
      public string Issuing_bank_party_ident_O52A { get; set; }
      public string Issuing_BIC_code_O52A { get; set; }
      public string Narrative_40E { get; set; }





      public string Appl_Bank_Name_Addrs_O51A { get; set; }
      public string Applicant_Name_Addrs_M50A { get; set; }
      public string Reim_Bank_Name_O53a { get; set; }
        #endregion

      public string Narration { get; set; }
      public decimal Buying_House_Com { get; set; }
      public string Buying_House_ComYN { get; set; }

      public string trn_Assign_Branch { set; get; }
      public string non_ad_YN { set; get; }
    }
}
