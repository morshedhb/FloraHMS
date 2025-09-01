using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class ForeignDocBillsForComFDBC_Entity
    {
       public string bill_no_acno { get; set; }
       public string lc_type_code { get; set; }
       public DateTime opend_dt { get; set; }
       public string Master_lc_no { get; set; }
       public string master_lc_importer_name { get; set; }
       public string name_add_open_bank { get; set; }
       public string customer { get; set; }
       public string curr_code { get; set; }
       public decimal fe_rate { get; set; }
       public decimal amount_fc { get; set; }
       public decimal amount_local { get; set; }
       public string bill_exchange { get; set; }
       public string bill_lading_awb { get; set; }
       public string invoice { get; set; }
       public string other { get; set; }
       public string Branch_code { get; set; }
       public int user_code { get; set; }
       public int tenor { get; set; }
       public DateTime due_date { get; set; }
       public decimal realised_amt { get; set; }
       public DateTime realised_date { get; set; }
       public string name_collecting_bank { get; set; }
       public string reim_bank_code { get; set; }
       public string name_reimburse_bank { get; set; }
       public string remarks { get; set; }
       public string payment_mode { get; set; }
       public string L_Batchno { get; set; }
       public string RL_Batchno { get; set; }
       public string SD_Batchno { get; set; }
       public string EX_Batchno { get; set; }
       public string PM_Batchno { get; set; }
       public string CH_Batchno { get; set; }
       public string SD_BatchnoYN { get; set; }
       public string EX_BatchnoYN { get; set; }
       public string PM_BatchnoYN { get; set; }
       public string CH_BatchnoYN { get; set; }
       public string status { get; set; }
       public DateTime change_status_dt { get; set; }
       public string retire_link_acno { get; set; }
       public string CompletedYN { get; set; }
       public string advice_no { get; set; }
       public string DocRefNo { get; set; }
       public string Bill_Status { get; set; }
       public DateTime date_of_acceptance { get; set; }
       public DateTime date_of_maturity { get; set; }
       public string nostro_ac { get; set; }
       public string bank_code { get; set; }
       public string IRM_No { get; set; }
       public decimal IRM_amount { get; set; }
       public decimal Actual_amount { get; set; }
       public decimal Actual_amt_Local { get; set; }
       public decimal realised_rate { get; set; }
       public decimal Retention_Quota_fc { get; set; }
       public string toleranceYN { get; set; }
       public decimal OD_Sight_Rate { get; set; }
       public decimal pay_order_amt { get; set; }
       public decimal FDR_Per { get; set; }
       public decimal FDR_Amt { get; set; }

       public DateTime mServerDate { get; set; }
       public int florabankId { get; set; }
       public string pbill_type { get; set; }
       public string ad_code { get; set; }
       public string controlNO { get; set; }

       //Added by hira date:27.06.2018
       public DateTime edit_date { set; get; }
       public int edit_user { set; get; }


        //Added by Bristi 29sep2018
       public decimal rm_code { get; set; }
       public decimal monitor_rm_code { get; set; }


       public string Tenor_info { get; set; }//Added by Bristi 18-nov-2018


       public string trn_Assign_Branch { get; set; }//Added by Bristi order by asma apu 20may2019
       public string non_ad_YN { get; set; }//Added by Bristi order by asma apu 20may2019

       public string country_code { get; set; } // added by Shafaet 6 Feb 2020
   }
}
