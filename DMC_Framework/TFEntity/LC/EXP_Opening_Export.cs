using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class EXP_Opening_Export
    {

        public string Exp_No { set; get; }
        public string Branch_code { set; get; }
        public int user_code { set; get; }
        public string ad_code { set; get; }
        public DateTime dt_certificate_open { set; get; }
        public string customer { set; get; }
        public string hscode { set; get; }
        public string Commodity { set; get; }
        public string measure_code { set; get; }
        public string volume { set; get; }
        public string curr_code { set; get; }
        public decimal Exp_Amount { set; get; }
        public DateTime terms_date { set; get; }
        public string Master_LC_No { set; get; }
        public string master_lc_importer_name { set; get; }
        public string master_lc_importer_add { set; get; }
        public string vessel_name { set; get; }
        public string bill_lading { set; get; }
        public DateTime bill_lading_date { set; get; }
        public string shipment_from { set; get; }
        public DateTime shipment_date { set; get; }
        public string destination_to { set; get; }
        public string ccie_registration { set; get; }
        public DateTime ccie_registration_date { set; get; }
        public DateTime duplicate_sent_on { set; get; }
        public DateTime triplicate_sent_on { set; get; }
        public DateTime prc_issue_on { set; get; }
        public string Bill_No { set; get; }
        public DateTime negotiation_date { set; get; }
        public DateTime Realization_date { set; get; }
        public decimal Amount_realized_FC { set; get; }
        public decimal Fc_Rate { set; get; }
        public decimal Amount { set; get; }
        public decimal Amount_paid { set; get; }
        public string sector { set; get; }
        public string Remarks { set; get; }
        public string status { set; get; }
        public DateTime change_status_dt { set; get; }
        public string CompletedYN { set; get; }
        public decimal shortage_amt { set; get; }
        public string Foreign_LC_Type { set; get; }
        public string Area_Code { set; get; }
        public string EXP_RegNO { set; get; }
        public decimal Freight { set; get; }
        public decimal Insurance { set; get; }
        public decimal CMT_Amount { set; get; }
        public string Carrier { set; get; }
        public string Type_code { set; get; }
        public decimal Issue_Officer { set; get; }
        public decimal Verrify_Officer { set; get; }
        public decimal Certify_Officer { set; get; }
        public string Ref_no { set; get; }
        public DateTime Ref_date { set; get; }
        public string Custom_Code { set; get; }
        public string Bill_of_Export_No { set; get; }
        public DateTime Bill_of_Export_DT { set; get; }
        public string gen_exp_no { set; get; }
        public string country_code_no { set; get; }
        public string curr_code_no { set; get; }
        public decimal FOB_Amount { set; get; }
        public decimal Other_Charge { set; get; }
        public DateTime proceeds_date { set; get; }
        public decimal comission_per { set; get; }
        public decimal comission_amt { set; get; }
        public DateTime bb_permission_date { set; get; }
        public string bb_ref_no { set; get; }
        public string trans_doc_no { set; get; }
        public DateTime trans_doc_dt { set; get; }
        public string invoice_no { set; get; }
        public DateTime invoice_dt { set; get; }
        public string incoterm_code { set; get; }
        public string DocRefNo { set; get; }
        public decimal exchange_rate { set; get; }
        //**********************************
        public string loading_on_board_O44A { set; get; }

        public decimal exp_fc_rate {set;get;}
        public decimal exp_amount_tk { set; get; }

        public string mlc_type { set; get; }
        public string Sector { set; get; }
        //public string area_code { set; get; }



        #region Non AD Branch

        public string non_ad_YN { get; set; }
        public string trn_Assign_Branch { get; set; }
        #endregion

    }
}
