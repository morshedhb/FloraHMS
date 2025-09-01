using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.SystemParameter
{
   public class Parameter_CusComsnSetting_Entity
    {
        public string lc_type_code { set; get; }
        public string customer { set; get; }
        public decimal Tot_Commission_Percent_First_qtr { set; get; }
        public decimal Tot_Commission_Percent_Second_qtr { set; get; }
        public decimal Tot_Commission_Percent_Third_qtr { set; get; }
        public decimal Tot_Commission_Percent_Forth_qtr { set; get; }
        public decimal Actual_commission_percent { set; get; }
        public decimal Source_Tax_Percent { set; get; }
        public decimal VAT_Percent { set; get; }
        public decimal Margin_percent { set; get; }
        public decimal exchange_gain_percent { set; get; }
        public decimal Collection_charge_percent { set; get; }
        public decimal other_branch_comm { set; get; }
        public decimal margin_flat_rate { set; get; }
        public decimal Disc_charge_percent { set; get; }
        public decimal confirmation_percent { set; get; }
        public decimal PO_Vat_percent { set; get; }
        public decimal PO_source_Tax_percent { set; get; }
        public string module { set; get; }
        public decimal Vat_Service_per { set; get; }
    }
}
