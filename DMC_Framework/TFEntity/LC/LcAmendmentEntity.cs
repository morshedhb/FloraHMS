using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class LcAmendmentEntity
    {
        public decimal slno { get; set; }
        public string lc_no { get; set; }
        public string lc_type_code { get; set; }
        public string OperationType { get; set; }
        public int User_code { get; set; }
        public string sender_ref_M20 { get; set; }
        public DateTime amendment_date_O30 { get; set; }
        public string Curr_code { get; set; }
        public decimal Rate { get; set; }
        public decimal Increase_amount_O32B { get; set; }
        public decimal decrease_amount_O33B { get; set; }
        public decimal new_Amt_after_amend_O34B { get; set; }
        public decimal Amount { get; set; }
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
        public string receiver_ref_M21 { get; set; }
        public string pre_advice_issue_bank_O23 { get; set; }
        public string issue_bank_option_type_O52A { get; set; }
        public string issue_bank_party_identity_O52A { get; set; }
        public string issue_bank_bic_O52A { get; set; }
        public string issue_bank_name_address_O52A { get; set; }
        public DateTime issuing_date_O31C { get; set; }
        public int amendment_number_O26E { get; set; }
        public string beneficiary_acNo_M59 { get; set; }
        public string Beneficiary_M59 { get; set; }
        public DateTime new_expiry_date_O31E { get; set; }
        public DateTime previous_expiry_date { get; set; }
        public string cr_amt_tolerance_O39A { get; set; }
        public string max_CR_amt_O39B { get; set; }
        public string additional_amt_covered_O39C { get; set; }
        public string loading_on_board_O44A { get; set; }
        public string transportation_to_O44B { get; set; }
        public DateTime latest_shipment_date_O44C { get; set; }
        public string shipment_period_O44D { get; set; }
        public string narrative_O79 { get; set; }
        public string sender_receiver_inf_O72 { get; set; }
        public string loading_or_departure_O44E { get; set; }
        public string discharge_or_destination_O44F { get; set; }
        public int nagotiated_days { get; set; }
        public decimal other_branch_comm_per { get; set; }
        public decimal other_br_comm_amt { get; set; }
        public decimal amend_tolerance_fc { get; set; }
        public decimal amend_tolerance_amt { get; set; }
        public string margin_generatedYN { get; set; }
        public string charge_generatedYN { get; set; }
        public string Addendum_No { get; set; }
        public int Tenor { get; set; }
        public decimal confirmation_per { get; set; }
        public decimal confirmation_amt { get; set; }

        //Added by hira date:26.06.2018
        public DateTime edit_date { set; get; }
        public int edit_user { set; get; }
    }
}
