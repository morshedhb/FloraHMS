using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class LCOpenABPEntity
    {
        public int   florabank_id { set; get; }
        public DateTime ServerDate { set; get; }
        public string AccountNo_Format { set; get; }
        public string adCode { set; get; }
        public string year { set; get; }
        public int User_code { get; set; }
        public DateTime Opend_Date { get; set; }
        public string ABP_No { get; set; }
        public string Branch_code { get; set; }
        public string lc_type_code { get; set; }
        public string BTB_LC_No { get; set; }
        public DateTime forwarding_date { get; set; }
        public string customer { get; set; }
        public string beneficiary { get; set; }
        public string int_cal_YN { get; set; }
        public decimal int_rate_fc { get; set; }
        public decimal Amount_Fc { get; set; }
        public string curr_code { get; set; }
        public decimal BC_selling_Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal ABP_comm_percent { get; set; }
        public decimal ABP_comm_amt { get; set; }
        public decimal margin_percent { get; set; }
        public decimal amount_of_margin { get; set; }
        public string Documents { get; set; }
        public string Goods_description { get; set; }
        public DateTime arrival_date { get; set; }
        public string name_of_vessel { get; set; }
        public string Bill_Of_Lading_No { get; set; }
        public DateTime Bill_Of_Lading_Date { get; set; }
        public DateTime negotiation_date { get; set; }
        public int Tenor { get; set; }
        public DateTime Maturity_Date { get; set; }
        public string interest_cal_start_dt { get; set; }
        public string Remarks { get; set; }
        public string liabilitybatch { get; set; }
        public string status { get; set; }
        public DateTime change_status_dt { get; set; }
        public string payment_mode { get; set; }
        public DateTime delivery_date { get; set; }
        public decimal interest_amt_fc { get; set; }
        public string revliabilitybatchno { get; set; }
        public string CH_Batchno { get; set; }
        public string CH_BatchnoYN { get; set; }
        public string SD_Batchno { get; set; }
        public string SD_BatchnoYN { get; set; }
        public string EX_Batchno { get; set; }
        public string EX_BatchnoYN { get; set; }
        public string PM_Batchno { get; set; }
        public string PM_BatchnoYN { get; set; }
        public string LC_completedYN { get; set; }
        public string Forwarding_bank_addr { get; set; }
        public string Ref_of_forwarding_bank { get; set; }
        public string retire_link_acno { get; set; }
        public string margin_generatedYN { get; set; }
        public string toleranceYN { get; set; }
        public DateTime shipment_dt { get; set; }
        public string other_brYN { get; set; }
        public string DocRefNo { get; set; }
        public string imp_no { get; set; }
        public decimal comm_percent { get; set; }
        public decimal comm_amt { get; set; }
        public string nostro_ac { get; set; }
        public decimal TT_OD_Rate { get; set; }
        public decimal misc_earning_fc { get; set; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }

        public string master_lc_no { set; get; }
        public string ControlNo { set; get; }

        public string sub_head_name { get; set; }
        public string sub_head_addr { get; set; }


        public string accountno { get; set; }
        public DateTime opend { get; set; }
        public Decimal Bal_tk { get; set; }
        public Decimal bal_fc { get; set; }


        public string Non_Cus_ID { get; set; }


        public string acname { get; set; }
        public string pre_add { get; set; }

        public string trn_Assign_Branch { set; get; }
        public string non_ad_YN { set; get; }


        /*******************************/

        public string rm_id { get; set; }
        public string rm_name { get; set; }
        public string present_adds { get; set; }
        public string present_dist { get; set; }
        public string father_name { get; set; }
        public string mother_name { get; set; }

        //Added by hira date:26.06.2018
        public DateTime edit_date { set; get; }
        public int edit_user { set; get; }

        //Added by Bristi date:30.Jun.2018
        public string airway_bill_no { get; set; }

        //added by hira date:9.08.2018
        public string payee_country { get; set; }
        public string ref_no { get; set; }



        //Added UPAS by Bristi 22nov2018
        public string Discounting_Bank { get; set; }
        public string creditor_country_code { get; set; }
        public string UPAS_Type { get; set; }
        public decimal All_in_Cost { get; set; }
        public decimal Interest_Rate { get; set; }
        public decimal Interest_Amt { get; set; }
        public string Instrument_Class { get; set; }
        public decimal Any_Other_Fee { get; set; }//

        //Added by Bristi for PI Nostro Account by Bristi 01Dec2018
        public string PI_bank_code { get; set; }
        public string PI_nostro_ac { get; set; }
        public string beneficiary_bank{get;set;}
        public string beneficiary_corre { get; set; }
        public string Corresponded_ac { get; set; }//


        //Added by Bristi 28Jan2019
        public decimal Goods_Value { get; set; }
        public decimal Freight_Charge { get; set; }
        public decimal Other_Charge { get; set; }
        public decimal Bank_Charge { get; set; }
        public decimal Insurance_Charge { get; set; }
        //

        public decimal post_import_finance { get; set; }
        public string date_cal_mode { set; get; }

        // added By Shafaet 5 Feb 2020
        public string country_code { get; set; }
        public string Category_code { get; set; } // added By Shafaet 175 Feb 2020
    }
}
