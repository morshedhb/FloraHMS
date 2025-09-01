using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class LC_Authorization_Commercial_Importes_Entity
    {
       public int user_code { get; set; }
       public string branch_code { get; set; }
       public string category { get; set; }
       public string lca_no { get; set; }
       public string shipping_period { get; set; }
       public string customer { get; set; }
       public string irc_no { get; set; }
       public string year_of_renewal { get; set; }
       public decimal share_tk { get; set; }
       public string curr_code { get; set; }
       public decimal lc_applied_fc { get; set; }
       public decimal rate { get; set; }
       public decimal lc_applied_tk { get; set; }
       public string sector { get; set; }
       public string adhoc_regular { get; set; }
       public string raw_spare { get; set; }
       public decimal entitlement { get; set; }
       public string source_of_finance { get; set; }
       public string public_notice_no { get; set; }
       public DateTime public_notice_dt { get; set; }
       public string prov_import_policy { get; set; }
       public string basis_licensing { get; set; }
       public string utilize_prev_lca { get; set; }
       public DateTime utilize_prev_lca_dt { get; set; }
       public string percentage { get; set; }
       public DateTime tdate { get; set; }
       public DateTime applicant_date { get; set; }
       public string source_name { get; set; }
       public string designated_bank_no { get; set; }
       public string country { get; set; }
       public string designated_bank { get; set; }
       public DateTime designated_bank_dt { get; set; }
       public string lc_no { get; set; }
       public string remarks { get; set; }
       public string bd_bank_reg_no { get; set; }
       public decimal bb_reg_fc { get; set; }
       public decimal bb_reg_rate { get; set; }
       public decimal bb_reg_tk { get; set; }
       public DateTime bb_date { get; set; }
       public string amendment_type { get; set; }


       public DateTime mServerDate { get; set; }
       public int florabankId { get; set; }
   }
}
