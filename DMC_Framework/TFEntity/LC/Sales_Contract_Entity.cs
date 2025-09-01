using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Sales_Contract_Entity
    {
       public string sales_cont_no { get; set; }
       public string control_no { get; set; }
       public DateTime tdate { get; set; }
       public string Operation_Type { get; set; }
       public string customer { get; set; }
       public string seller_name { get; set; }
       public string seller_bank_detail { get; set; }
       public string Beneficiary { get; set; }
       public string buyer_name { get; set; }
       public string buyer_bank_detail { get; set; }
       public DateTime shipment_dt { get; set; }
       public DateTime expiry_dt { get; set; }
       public string commodity_code { get; set; }
       public string goods_description { get; set; }
       public string mode_of_payment { get; set; }
       public string port_of_shipment { get; set; }
       public string port_of_loading { get; set; }
       public string consignee { get; set; }
       public string notify_part { get; set; }
       public string tolerance { get; set; }
       public string transhipment { get; set; }
       public string pershipment { get; set; }
       public string curr_code { get; set; }
       public decimal fc_rate { get; set; }
       public decimal entitlement { get; set; }
       public decimal loan_entitlement { get; set; }
       public decimal amount_fc { get; set; }
       public decimal amount_tk { get; set; }
       public decimal Unit_Price { get; set; }
       public decimal freight { get; set; }
       public decimal L_Com { get; set; }
       public decimal F_Com { get; set; }
       public decimal Other_Charge { get; set; }
       public decimal Net_FOB_Value { get; set; }
       public decimal Eligible_Amount { get; set; }
       public decimal actual_value_fc { get; set; }
       public string remarks { get; set; }
       public int florabank_id { get; set; }
       public DateTime ServerDate { get; set; }
       public int user_code { get; set; }
       public string branch_code { get; set; }
       public string status { get; set; }
       public string country_code { set; get; }

       public string erc_no { set; get; }
       public decimal bin_no { set; get; }


       public decimal with_Tolarence_FC { get; set; }
       public decimal with_Tolarence_TK { get; set; }
    }
}
