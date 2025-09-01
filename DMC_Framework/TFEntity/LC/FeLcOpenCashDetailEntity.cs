using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class FeLcOpenCashDetailEntity
    {
        public string lc_no { get; set; }
        public int User_code { get; set; }
        public DateTime tdate { get; set; }
        public string Curr_code { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount_FC { get; set; }
        public decimal Amount_TK { get; set; }
        public decimal Margin { get; set; }
        public decimal Amount_of_Margin { get; set; }
        public decimal total_commission_percent { get; set; }
        public decimal total_commission { get; set; }
        public decimal Actual_Commission_Percent { get; set; }
        public decimal Commission { get; set; }
        public decimal VAT_Percent { get; set; }
        public decimal vat { get; set; }
        public decimal Source_Tax_Percent { get; set; }
        public decimal source_tax { get; set; }
        public string Branch_code { get; set; }
        public string batchnoliability { get; set; }
        public string marginbatchno { get; set; }
        public string CH_Batchno { get; set; }
        public string CH_BatchnoYN { get; set; }
        public string CCH_Batchno { get; set; }
        public string CCH_BatchnoYN { get; set; }
        public decimal other_branch_comm_per { get; set; }
        public decimal other_br_comm_amt { get; set; }
        public string cr_amt_tolerance_O39A { get; set; }
        public string olddataYN { get; set; }
        public decimal cross_rate { get; set; }
        public decimal tolerance_fc { get; set; }
        public decimal tolerance_amt { get; set; }
        public string margin_generatedYN { get; set; }
        public string charge_generatedYN { get; set; }
        public string payment_curr_code { get; set; }
        public string LC_AvailableBy { get; set; }
        public string Invoice_No { get; set; }
        public DateTime Invoice_Date { get; set; }
        public string LC_AvailableWith { get; set; }
        public string PSI_Name { get; set; }
        public string Charge_By { get; set; }
        public string instruction_bank { get; set; }
        public string lclimit_usedYN { get; set; }
        public string sanction_no { get; set; }
        public decimal confirmation_per { get; set; }
        public decimal confirmation_amt { get; set; }
        public string BR_wise_RefNo { get; set; }
        public string ad_code { get; set; }
        public DateTime Server_Date { get; set; }
        public string PSI_Code { get; set; }


       /*SWIFT*/

        public string Available_by_sft_option { get; set; }
        public string Available_by_sft_party { get; set; }
        public string Available_by_sft_name_Add { get; set; }
        public string Available_by_sft_Code { get; set; }
        public string Charge_sft_text { get; set; }


public decimal tt_od{get;set;}
public decimal bc{get;set;}
public decimal tt_clean{get;set;}
public decimal tt_document{get;set;}
public decimal od_sight{get;set;}
public decimal od_transfer	{get;set;}
public decimal usance_30days{get;set;}
public decimal usance_60days{get;set;}
public decimal usance_90days{get;set;}
public decimal usance_120days{get;set;}
public decimal usance_180days{get;set;}
public decimal usance_45days{get;set;}
public decimal usance_270days{get;set;}
public decimal usance_360days{get;set;}
public decimal usance_145days{get;set;}
public decimal usance_150days{get;set;}
public decimal usance_160days{get;set;}




       /*LC Open Cash Calculation CurrencyCode*/
        public decimal rate_tk { get; set; }

       /*LC Open Cash Calculation Commission*/
        public decimal CommissionRate { get; set; }



        /*Get Lc Parameters*/
        public decimal Margin_percent { get; set; }
        public decimal Tot_Commission_Percent_first_qtr { get; set; }
        public decimal Actual_commission_percent { get; set; }
        
        
        public decimal confirmation_percent { get; set; }
        public decimal other_branch_comm { get; set; }

       //Added by Bristi 20-nov-2018
        public decimal Confirmation_Vat_Percent { get; set; }
        public decimal Confirmation_Vat_Amt { get; set; }//

        //Added by Bristi 17-dec-2018
        public string MixModePayment { get; set; }//

       //Added by Bristi 26Jan2019
        public decimal CreditChargeAmount { get; set; }//

       //Added by Bristi 18Apr2019

        public decimal margin_flat_rate { get; set; }//
    }
}
