using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
  public  class Sales_Contract_Amendment_Entity
    {
            public int florabank_id { get; set; }
            public DateTime ServerDate { get; set; }
            public string  Serial_No	{ get; set; }
            public string Deposit_accountno{ get; set; }
            public int user_code	{ get; set; }
            public string sales_cont_no { get; set; }
            public string Issuing_bank_party_identifier_O51A	{ get; set; }
            public string Issuing_bank_option_type_O51A	{ get; set; }
            public string issuing_bank_address	{ get; set; }
            public string sales_importer_name { get; set; }
            public string sales_importer_add { get; set; }
            public string Beneficiary	{ get; set; }
            public string goods	{ get; set; }
            public DateTime tdate	{ get; set; }
            public string place_of_expiry_M31D	{ get; set; }
            public string Pershipment	{ get; set; }
            public string Transhipment	{ get; set; }
            public string transportation_to_O44B{ get; set; }
            public string loading_on_board_O44A{ get; set; }
            public string Remarks{ get; set; }
            public string doc_required_O46A{ get; set; }
            public string Branch_code{ get; set; }
            public string Foreign_Local{ get; set; }
            public string Terms_of_Insurance{ get; set; }
            public string Contract_Replace{ get; set; }
            public DateTime shipment_dt{ get; set; }
            public int negotiation_days	{ get; set; }
            public DateTime Expiry_dt{ get; set; }
            public decimal entitlement{ get; set; }
            public string curr_code{ get; set; }
            public decimal fc_rate{ get; set; }
            public decimal lcvalue_fc{ get; set; }
            public decimal F_Com{ get; set; }
            public decimal amt_after_amend{ get; set; }
            public decimal Eligible_Amount{ get; set; }
            public string Operation_Type{ get; set; }
            public decimal amount	{ get; set; }
            public string commodity_code{ get; set; }
            public decimal loan_entitlement{ get; set; }
            public DateTime edit_date{ get; set; }
            public int edit_user{ get; set; }
            public DateTime sys_date { get; set; }


            #region lc_Penalty_Clause

            public int SL_NO { get; set; }
            public string master_lc_no { get; set; }
            public string operation_type { get; set; }
            public int delay_days { get; set; }
            public int discount_percent { get; set; }
            public string remarks { get; set; }

            public string Master_lc_no { set; get; }

            #endregion

    }
}
