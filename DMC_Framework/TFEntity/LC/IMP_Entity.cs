using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class IMP_Entity
    {
        public string IMP_No { get; set; }
        public DateTime IMP_Date { get; set; }
        public string Customer_Code { get; set; }
        public string LCA_No { get; set; }
        public DateTime LCA_Date { get; set; }
        public decimal LCA_Value { get; set; }
        public string LCA_Reggistration_No { get; set; }
        public string Goods_Description { get; set; }
        public string HS_Code { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public decimal Invoice_Value { get; set; }
        public string Origin_Country { get; set; }
        public string Shipment_Port { get; set; }
        public DateTime Shipment_Date { get; set; }
        public string Vehicle_Name { get; set; }
        public string Destination_Country { get; set; }
        public string Indentor_Name_Add { get; set; }
        public string Indentor_Reg_No_CCI { get; set; }
        public string Indentor_Reg_No_BB { get; set; }
        public string Approved_Name { get; set; }
        public string Approved_No { get; set; }
        public DateTime Approved_Date { get; set; }
        public string Month_Name { get; set; }
        public string Receive_Country { get; set; }
        public string Goods_Origin_Country { get; set; }
        public string Commodity { get; set; }
        public string Comm_Unit { get; set; }
        public string Comm_Quantity { get; set; }
        public string Importation_Place { get; set; }
        public string LCAF_Type { get; set; }
        public string Curr_Code { get; set; }
        public decimal Amount { get; set; }
        public string branch_code { get; set; }
        public string lc_no { get; set; }
        public string advance_YN { get; set; }
        public string invoice_no { get; set; }
        public DateTime invoice_dt { get; set; }
        public decimal imp_amt { get; set; }
        public decimal freight_amt { get; set; }
        public decimal insurance_amt { get; set; }
        public decimal other_charge { get; set; }
        public DateTime payment_dt { get; set; }
        public string pay_category { get; set; }
        public string pay_source { get; set; }
        public string port_export { get; set; }
        public string vassel_name { get; set; }
        public string port_import { get; set; }
        public string trans_type { get; set; }
        public string trans_doc_no { get; set; }
        public DateTime trans_doc_dt { get; set; }
        public string GEN_IMP_No { get; set; }
        public string lc_category { get; set; }

        public string Ad_Code { get; set; }
        public DateTime year { get; set; }
        public DateTime ServerDate { get; set; }
        public int florabankId { get; set; }
        public string payment_country { set; get; }

        public decimal ACCEPT_SERIAL { get; set; }
        public decimal ACCEPT_YEAR { get; set; }
        public decimal ACCEPT_DTSL { get; set; }
    }
}
