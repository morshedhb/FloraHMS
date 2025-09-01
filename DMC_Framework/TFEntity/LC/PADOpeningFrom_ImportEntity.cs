using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class PADOpeningFrom_Im_Entity
    {
        public int florabank_id { set; get; }
        public string padAccountno { set; get; }
        public string rm_id { get; set; }
        public string rm_name { get; set; }
        public string present_adds { get; set; }
        public string present_dist { get; set; }
        public string father_name { get; set; }
        public string mother_name { get; set; }
        public string present_phone { get; set; }
        public string present_email { get; set; }

        public DateTime exp_date { get; set; }


        public decimal Goods_Value { get; set; }
        public decimal Freight_Charge { get; set; }
        public decimal Other_Charge { get; set; }



        public string Date { set; get; }
        public string HS_code { set; get; }
        public string operation_type { set; get; }
        public DateTime tdate { set; get; }
        public string measuring_unit { set; get; }
        public int unit_price { set; get; }
        public int quantity { set; get; }
        public decimal amount { set; get; }
        public int Amount { set; get; }
        public string decription { set; get; }
        public string org_country { set; get; }
        public string commodity_code { set; get; }
        public string slno { set; get; }



        public string Accountno { set; get; }
        public DateTime ref_date { set; get; }
        public string branch_code1 { set; get; }
        public string branch_code { set; get; }
        public string lc_no { set; get; }
        public string lc_type_code { set; get; }
        public DateTime Negotation_date { set; get; }
        public string Forwarding_bank_addr { set; get; }
        public string Ref_of_forwarding_bank { set; get; }
        public string Drawee_importer { set; get; }
        public string Drawer_exporter { set; get; }
        public decimal Amount_fc { set; get; }
        public string curr_code_usd { set; get; }
        public decimal BC_SELLING_Rate { set; get; }
        public decimal Amount_tk { set; get; }
        public decimal TT_OD_rate { set; get; }
        public string documents { set; get; }
        public string Qty_goods_des { set; get; }
        public string mode_of_carrier { set; get; }
        public string steamer { set; get; }
        public DateTime Date_of_BL { set; get; }
        public string BL_no { set; get; }
        public DateTime Steamers_arr_date { set; get; }
        public DateTime Date_paid { set; get; }
        public DateTime date_dup_doc_rec { set; get; }
        public DateTime date_sent_clear { set; get; }
        public string imp_form_no { set; get; }
        public string Narrative { set; get; }
        public string other_brYN { set; get; }
        public string O_Batchno { set; get; }
        public string Int_Batchno { set; get; }
        public string EX_Batchno { set; get; }
        public string RT_Batchno { set; get; }
        public string O_BatchnoYN { set; get; }
        public string Int_BatchnoYN { set; get; }
        public string EX_BatchnoYN { set; get; }
        public string RT_BatchnoYN { set; get; }
        public string olddataYN { set; get; }
        public string completedYN { set; get; }
        public string retire_link_acno { set; get; }
        public int duration_days { set; get; }
        public string imp_no { set; get; }
        public decimal margin_amount { set; get; }
        public string margin_generatedYN { set; get; }
        public string toleranceYN { set; get; }
        public string nostro_ac { set; get; }
        public string DocRefNo { set; get; }
        public decimal misc_earning_fc { set; get; }
        public string PI_bank_code { set; get; }
        public string PI_nostro_ac { set; get; }
        public DateTime interest_date { set; get; }
        public string beneficiary_bank { set; get; }
        public string beneficiary_corre { set; get; }
        public string Corresponded_ac { set; get; }
        public DateTime interest_apply_dt { set; get; }

        public int user_code { set; get; }
        public int edituser_code { set; get; }
        public string module { set; get; }
        public string accountno { set; get; }
        public string oldaccountno { set; get; }
        public string acname { set; get; }
        public string pre_add { set; get; }
        public string atype_code { set; get; }
        public decimal interest_rate { set; get; }
        public DateTime opend { set; get; }
        public int duration { set; get; }
        public string curr_code { set; get; }
        //public char branch_code {set;get;}	     	     
        public DateTime Expiry_dt { set; get; }
        public string Loan_Adv { set; get; }
        public string int_period_code { set; get; }
        public string int_type { set; get; }
        public string int_rate_fv { set; get; }
        public string Deposit_OD_allowYN { set; get; }
        public string int_YN { set; get; }
        public string status { set; get; }
        public DateTime status_date { set; get; }
        public DateTime change_status_dt { set; get; }
        public string classified { set; get; }
        public DateTime classified_dt { set; get; }
        public string Excise_dutyYN { set; get; }
        public decimal margin { set; get; }
        public string customer { set; get; }
        public string forexYN { set; get; }
        public decimal limit { set; get; }
        public decimal dp { set; get; }
        public DateTime due_date { set; get; }
        public int instal_period { set; get; }
        public int classcode { set; get; }
        public decimal panel_interest_rate { set; get; }
        public string appryn { set; get; }
        public int appr_user_code { set; get; }
        public DateTime open_sys_date { set; get; }
        public string ent_time { set; get; }
        public string appr_time { set; get; }
        public decimal instalment_pri { set; get; }
        public decimal instalment { set; get; }
        public int instalment_no { set; get; }
        public string grace_period { set; get; }
        public DateTime next_repayment_dt { set; get; }
        public string sector { set; get; }
        public string borrower_no { set; get; }
        public string auto_classifyYN { set; get; }
        public string goods_disc { set; get; }
        public string ins_co { set; get; }
        public string sanction_no { set; get; }
        public DateTime sanction_dt { set; get; }
        public string cl_no { set; get; }
        public decimal elegble_security { set; get; }
        public string economic { set; get; }
        public string security { set; get; }
        public decimal primary_security { set; get; }
        public string sbs3_bill_code { set; get; }
        public decimal rm_code { set; get; }
        public decimal monitor_rm_code { set; get; }
        public int florabank_ID { set; get; }
        public string LC_No { set; get; }
        public DateTime serverdate { set; get; }
        public string LCPAD { set; get; }
        public string Bal_tk { set; get; }
        public string bal_fc { set; get; }
        public string lcnumber { set; get; }
        public string padmood { set; get; }
        public string BANK_Address { set; get; }
        public string Nostr_AC_no { set; get; }

        public decimal bc { set; get; }
        public decimal tt_od { set; get; }

        public string customerCode { set; get; }
       // public string atype_code { set; get; }
       // public int florabank_ID { set; get; }
        public DateTime serverDate { set; get; }

        /*Interest Rate Calculation*/
        public decimal interst_rate { get; set; }

        public string mar_per { set; get; }

        public string adCode { set; get; }
        public string year { set; get; }

        public string trn_Assign_Branch { set; get; }

        public string non_ad_YN { set; get; }

        //Added by Bristi 27Jan2019
        public decimal Bank_Charge { get; set; }
        public decimal Insurance_Charge { get; set; }//

        // added By Shafaet 3 Feb 2020
        public string payee_country { get; set; }

        public string Category_code { get; set; } // added By Shafaet 17 Feb 2020
    }
}
