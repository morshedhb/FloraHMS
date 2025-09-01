using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class fe_bill_forwarding_mtbl_mdbl_Entity
    {
        public string bill_no_acno { get; set; }
        public string Master_lc_no { get; set; }
        public DateTime tdate { get; set; }
        public string amount_fc { get; set; }
        public decimal fe_rate { get; set; }
        public string tenor { get; set; }
        public DateTime lc_issueDT { get; set; }
        public DateTime due_date { get; set; }
        public string applicant_name { get; set; }
        public string applicant_add { get; set; }
        public string beneficiary_name { get; set; }
        public string beneficiary_add { get; set; }
        public string bank_name { get; set; }
        public string bank_address { get; set; }
        public DateTime date_of_maturity { get; set; }
        public int DrfOri { get; set; }
        public int DrfCopy { get; set; }
        public int InvOri { get; set; }
        public int InvCopy { get; set; }
        public int BillOri { get; set; }
        public int BillCopy { get; set; }
        public int AWBOri { get; set; }
        public int AWBCopy { get; set; }
        public int TruckOri { get; set; }
        public int TruckCopy { get; set; }
        public int CooOri { get; set; }
        public int CooCopy { get; set; }
        public int InsOri { get; set; }
        public int InsCopy { get; set; }
        public int HealthOri { get; set; }
        public int HealthCopy { get; set; }
        public int PhyOri { get; set; }
        public int PhyCopy { get; set; }
        public int FumOri { get; set; }
        public int FumCopy { get; set; }
        public int BeneOri { get; set; }
        public int BeneCopy { get; set; }
        public int OtherOri1 { get; set; }
        public int OtherCopy1 { get; set; }
        public int OtherOri2 { get; set; }
        public int OtherCopy2 { get; set; }
        public int OtherOri3 { get; set; }
        public int OtherCopy3 { get; set; }
        public int OtherOri4 { get; set; }
        public int OtherCopy4 { get; set; }
        public int OtherOri5 { get; set; }
        public int OtherCopy5 { get; set; }
        public int OtherOri6 { get; set; }
        public int OtherCopy6 { get; set; }
    }
}
