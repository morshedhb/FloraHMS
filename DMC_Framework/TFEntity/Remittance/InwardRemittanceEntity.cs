using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.Remittance
{
    public class InwardRemittanceEntity
    {
        public string IRM_No { get; set; }
        public DateTime tdate { get; set; }
        public string control_No { get; set; }
        public string exp_no { get; set; }
        public string customer { get; set; }
        public string ordering_Cus { get; set; }
        public string sender_ref { get; set; }
        public string remitting_bank { get; set; }
        public string paying_bank { get; set; }
        public string accountno { get; set; }
        public string curr_code { get; set; }
        public decimal rate { get; set; }
        public decimal amount { get; set; }
        public string description { get; set; }
        public string remarks { get; set; }
        public string payment_mode { get; set; }
        public int user_code { get; set; }
        public string branch_code { get; set; }
        public string BB_onl_ARVno { get; set; }
        public string BB_onl_Re_ARVno { get; set; }
        public decimal pay_order_amt { get; set; }
        public decimal FDR_Per { get; set; }
        public decimal FDR_Amt { get; set; }
        public DateTime BB_onl_ARV_Date { get; set; }
        public string payment_type { get; set; }
        public string master_lc { get; set; }

        public int florabankId { get; set; }
        public DateTime ServerDate { get; set; }
        public string ad_code { get; set; }


        public string purpose { get; set; }
        public string ERC_No { get; set; }

        public string HS_Code { get; set; }
        public string unit_code { get; set; }
        public decimal quantity { get; set; }


        //Added by Bristi 26Aug2019 order by Asma apu
        public string trn_Assign_Branch { set; get; }
        public string non_ad_YN { set; get; }//

        /*Added by hira date:10.02.2020*/
        public decimal unit_price { get; set; }
        public string country_code { get; set; }
        public decimal qty_amount { get; set; }

    }
}
