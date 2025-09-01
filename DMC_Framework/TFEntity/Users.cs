using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity
{
    [Serializable]
    public class Users
    {
        public int user_code { get; set; }
        //public string userpass { get; set; }
        public string username { get; set; }
        public int user_level { get; set; }
        //public decimal debitpower { get; set; }
        //public decimal access_ov_limit { get; set; }
        public string branch_code { get; set; }
        //public DateTime tdate { get; set; }
        //public decimal Cash_DR_passing_power { get; set; }
        //public decimal Cash_CR_passing_power { get; set; }
        //public string enabledYN { get; set; }
        //public DateTime Modifying_date { get; set; }
        //public string SamePswdYN { get; set; }
        //public string Machine_id { get; set; }
        //public string PCrestrictYN { get; set; }
        //public decimal op_start_time { get; set; }
        //public decimal op_end_time { get; set; }
        //public decimal limit_appr_power { get; set; }
        //public DateTime op_start_date { get; set; }
        //public DateTime op_end_date { get; set; }
        //public string Central_LockYN { get; set; }
        //public int PasswordHistoryNo { get; set; }
        //public int UnSuccessfulAttemps { get; set; }
        //public string userpass_net { get; set; }
        //public string hobr { get; set; }
        //public string ad_code { get; set; }
        public string IsCenter { get; set; }
        public string isAdBranch { get; set; }
        public string IslamicUserYN { get; set; }


        public string vCode { get; set; }
        public string vMsg { get; set; }


    }
}
