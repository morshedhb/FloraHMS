using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.Remittance
{
    public class OutwardRemittanceEntity
    {
        public string LCAF_No { get; set; }
        public DateTime tdate { get; set; }
        public string LC_No { get; set; }
        public string payment_ref { get; set; }
        public string curr_code { get; set; }
        public decimal rate { get; set; }
        public decimal amount { get; set; }
        public string accountno { get; set; }
        public string paying_bank { get; set; }
        public string receive_bank { get; set; }
        public string advice_no { get; set; }
        public string description { get; set; }
        public string remarks { get; set; }
        public string customer { get; set; }
        public int user_code { get; set; }
        public string branch_code { get; set; }
        public string beneficiary { get; set; }
        public string intermediary_ins { get; set; }
        public string LCAF_Type { get; set; }
        public string payment_mode { get; set; }
        public decimal tt_rate { get; set; }
        public string import_YN { get; set; }
        public string remitance_type { set; get; }
        public string purpose { set; get; }
        public string IRC_No { set; get; }


        //Added by Bristi 28Jan2019
        public decimal Goods_Value { get; set; }
        public decimal Freight_Charge { get; set; }
        public decimal Other_Charge { get; set; }
        public decimal Bank_Charge { get; set; }
        public decimal Insurance_Charge { get; set; }
        //

        //Added by Bristi order by Asama apu 29feb2019
        public string ad_code { get; set; }
        public string imp_no { get; set; }
        public string sector { get; set; }//


        //Added by Bristi 26Aug2019 order by Asma apu
        public string trn_Assign_Branch { set; get; }
        public string non_ad_YN { set; get; }//

        /*Added by hira date :11.02.2020*/

    
        public string payee_country { get; set; }
        public string payment_category_code { get; set; }
        public string category_code { get; set; }
        public string beneficiary_name { get; set; }
    }
}
