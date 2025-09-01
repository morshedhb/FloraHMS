using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
  public class Master_LC_Entry_Entity
  {

      #region fe_lc_open_master
      public int florabank_id { get; set; }
      public DateTime ServerDate { get; set; }
      public string Deposit_accountno { get; set; }
      public int user_code { get; set; }
      public string Master_lc_no { get; set; }
      public string Issuing_bank_party_identifier_O51A { get; set; }
      public string Issuing_bank_option_type_O51A { get; set; }
      public string issuing_bank_address { get; set; }
      public string master_lc_importer_name { get; set; }
      public string master_lc_importer_add { get; set; }
      public string Beneficiary { get; set; }
      public string goods { get; set; }
      public DateTime tdate { get; set; }
      public string place_of_expiry_M31D { get; set; }
      public string Pershipment { get; set; }
      public string Transhipment { get; set; }
      public string transportation_to_O44B { get; set; }
      public string loading_on_board_O44A { get; set; }
      public string Remarks { get; set; }
      public string doc_required_O46A { get; set; }
      public string Branch_code { get; set; }
      public string control_no { get; set; }
      public string Foreign_Local { get; set; }
      public string Terms_of_Insurance { get; set; }
      public string Contract_Replace { get; set; }
      public string status { get; set; }
      public DateTime change_status_dt { get; set; }
      public int tenor { get; set; }
      public string commodity_code { get; set; }
      public string original_Mstr_lcno { get; set; }
      public DateTime sanction_dt { get; set; }
      public string sanction_no { get; set; }
      public string country_code_no { get; set; }
      public string curr_code_no { get; set; }
      public string MLC_Type { get; set; }
      public string Area_Code { get; set; }
      public DateTime proceeds_date { get; set; }
      public string ERC_No { get; set; }
      public decimal bin_no { get; set; }
      public DateTime bb_permission_date { get; set; }
      public string bb_ref_no { get; set; }
      public decimal SC_Replace_Value { get; set; }
      public string Sales_Contract_NO { set; get; }

      #endregion

      #region fe_lc_open_master_detail

      public DateTime shipment_dt { get; set; }
      public int negotiation_days { get; set; }
      public DateTime Expiry_dt { get; set; }
      public decimal entitlement { get; set; }
      public string curr_code { get; set; }
      public decimal fc_rate { get; set; }
      public decimal lcvalue_fc { get; set; }
      public decimal Unit_Price { get; set; }
      public decimal freight { get; set; }
      public decimal L_Com { get; set; }
      public decimal F_Com { get; set; }
      public decimal Net_FOB_Value { get; set; }
      public decimal Eligible_Amount { get; set; }
      public string Operation_Type { get; set; }
      public string cr_amt_tolerance_O39A { get; set; }
      public decimal amount_tk { get; set; }
      public decimal actual_lcvalue_fc { get; set; }
      public decimal Other_Charge { get; set; }
      public decimal loan_entitlement { get; set; }
      public decimal commission_per { get; set; }
      public decimal commission_amt { get; set; }


      public decimal with_Tolarence_FC { get; set; }
      public decimal with_Tolarence_TK { get; set; }
      #endregion

      #region lc_Penalty_Clause

      public int SL_NO { get; set; }
      public string master_lc_no { get; set; }
      public string operation_type { get; set; }
      public int delay_days { get; set; }
      public int discount_percent { get; set; }
      public string remarks { get; set; }
     
    

      #endregion

      //Added by hira date:26.06.2018
      public DateTime edit_date { set; get; }
      public int edit_user { set; get; }

      //Added by Bristi 29sep2018
      public decimal Buying_House_Com { get; set; }
      public string Buying_House_ComYN { get; set; }
      //

      //Added by Bristi 14Feb2019
      public DateTime actual_issue_dt { get; set; }
      //

      public string Goods_Scetor { set; get; }

      public string advice_br_code { set; get; }
  }
}
