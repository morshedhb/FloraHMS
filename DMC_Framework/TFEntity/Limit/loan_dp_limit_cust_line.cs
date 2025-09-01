using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Limit
{
    public class loan_dp_limit_cust_line
    {
        public string limit_id { get; set; }
        public string main_limit_id { get; set; }
        public string cuslimit_id { get; set; }
        public string product_groupcode { get; set; }
        public string customer { get; set; }
        public string fund_type { get; set; }
        public string atype_code { get; set; }
        public string ref_atype_code { get; set; }
        public string main_atype_code { get; set; }
        public string curr_code { get; set; }
        public string revolvingYN { get; set; }
        public decimal customer_limit { get; set; }
        public string duration_type { get; set; }
        public int duration { get; set; }
        public int user_code { get; set; }
        public string branch_code { get; set; }
        public string passYN { get; set; }
        public int pass_user_id { get; set; }
        public DateTime tdate { get; set; }
        public DateTime expiry_date { get; set; }
        public DateTime auth_date { get; set; }
        public string sanc_letter_no { get; set; }
        public DateTime Sanc_letter_dt { get; set; }
        public int edituser_code { get; set; }
        public DateTime edit_date { get; set; }
        public string renewalYN { get; set; }
        public DateTime Renewal_dt { get; set; }
        public string remark { get; set; }
        public int sequence_no { get; set; }
        public DateTime tsysdate { get; set; }
        public string sanctioning_authority { get; set; }
        public int extra_expiry_days { get; set; }
        public string Status { get; set; }
        public string ref_limit_id { get; set; }
        public string Document_Status { get; set; }
        public string Documents_Required { get; set; }
        public DateTime Completion_Date { get; set; }
        public string CompositLimitId { get; set; }
        public int NoOfInstallment { get; set; }
        public decimal interst_rate { get; set; }


        public decimal limit_balance { get; set; }
        public string comments { get; set; }
        public List<limit_balance_detail> balance_detail { get; set; }
    }
}
