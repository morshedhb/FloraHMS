using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class TMFormFormIssue_Entity
    {
          /*****************fe_tm_info********************/
        public string tm_no{set;get;}
        public string tm_for{set;get;}
        public string currency_code	{set;get;}
        public decimal rate{set;get;}
        public string country_code{set;get;}
        public string purpose_code{set;get;}
        public string beneeficiary_details	{set;get;}
        public string applicant_name{set;get;}
        public string applicant_address	{set;get;}
        public decimal effected_remittance{set;get;}
        public string fx_manual_para{set;get;}
        public string bb_approval_no{set;get;}
        public DateTime approval_date{set;get;}
        public decimal category_code{set;get;}
        public DateTime tm_date{set;get;}
        public decimal company_type_id	{set;get;}
        public decimal mop_cash{set;get;}
        public decimal mop_tc	{set;get;}
        public decimal mop_card{set;get;}
        public decimal mop_fdd{set;get;}
        public decimal mop_mt{set;get;}
        public decimal mop_other{set;get;}
        public decimal sfc_bank	{set;get;}
        public decimal sfc_fc_ac{set;get;}
        public decimal sfc_erq	{set;get;}
        public decimal sfc_other{set;get;}
        public decimal amount_in_bdt{set;get;}
        public string contact_no{set;get;}
        public int entry_user	{set;get;}
        public DateTime entry_date{set;get;}
        public int update_user	{set;get;}
        public DateTime update_date	{set;get;}
        public string branch_code{set;get;}
        public string ad_code	{set;get;}


        /*****************fe_tm_info_details********************/
       //public string tm_no	{set;get;}
       public string passport_no	{set;get;}
       public string  citizen_name	{set;get;}
       public string address	{set;get;}
       public DateTime passport_date{set;get;}
       public string passport_issue_place{set;get;}
       public DateTime passport_renewal_date{set;get;}

       //Added by Bristi order by Asama apu 29feb2019
       
       public string imp_no { get; set; }
       public string sector { get; set; }//
    }
}
