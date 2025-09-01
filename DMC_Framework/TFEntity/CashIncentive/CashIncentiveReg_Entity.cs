using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.CashIncentive
{
    public class CashIncentiveReg_Entity
    {
        public DateTime tdate { get; set; }
        public int user_code { get; set; }
        public string incentive_code { get; set; }
        public string branch_code { get; set; }
        public string customer { get; set; }
        public DateTime apply_date { get; set; }
        public decimal apply_amt { get; set; }
        public decimal audit_amt { get; set; }
        public decimal un_audit_amt { get; set; }
        public decimal Amount { get; set; }
        public string finance_year { get; set; }
        public string remarks { get; set; }
        public string authorizeYN { get; set; }
        public decimal authorize_user { get; set; }
        public DateTime authorize_date { get; set; }
    }
}
