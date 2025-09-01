using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Non_LC_Payment_Entity
    {
       public string nlc_no { get; set; }
       public string nlc_type { get; set; }
       public decimal lcaf_id { get; set; }
       public string authorization_no { get; set; }
       public DateTime nlc_date { get; set; }
       public string customer { get; set; }
       public string customer_name_add { get; set; }
       public DateTime nlc_expiry_date { get; set; }
       public string nlc_expiry_place { get; set; }
       public decimal nlc_amount { get; set; }
       public string partial_yn { get; set; }
       public string transhipment_yn { get; set; }
       public DateTime last_ship_date { get; set; }
       public string incoterm_code { get; set; }
       public string import_country { get; set; }
       public string dest_country { get; set; }
       public string bank_refno { get; set; }
       public int user_code { get; set; }
       public string branch_code { get; set; }
       public string lc_category { get; set; }

       public DateTime mServerDate { get; set; }
       public int florabankId { get; set; }
       public string AdCode { get; set; }
       public string year { get; set; }

       //Added by Bristi 28Jan2019
       public string Payment_Mode { get; set; }
       public decimal Goods_Value { get; set; }
       public decimal Freight_Charge { get; set; }
       public decimal Other_Charge { get; set; }
       public decimal Bank_Charge { get; set; }
       public decimal Insurance_Charge { get; set; }
       public string curr_code { get; set; }
       public decimal fc_rate { get; set; }
       public decimal nlc_amount_fc { get; set; }
       //

       public string status { get; set; }

       /*Added by hira date:11.02.2020 order by asma apu*/

        public string category_code { get; set; }
        public string payee_country { get; set; }
        public string mode_of_shipment { get; set; }

      /*end*/

    }
}
