using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.General
{
    [Serializable]
    public class GeneralInfo
    {
        public string ad_code { get; set; }
        public int florabank_ID { get; set; }
        public string branch_code { get; set; }
        public string branch_Name { get; set; }
        public string centre_code { get; set; }
        public string centre_YN { get; set; }
        public string centre_ad_codeYN { get; set; }
        public string centre_name { get; set; }
        public string branch_assign { get; set; }
        public string address { get; set; }
        public string swift_no { get; set; }

        public string AccountFormat { get; set; }
        public string Pub_Curr_Code { get; set; }



        //branch Info

        public string hobr { get; set; }
        public string Pub_bank_id
        {
            get
            {
                return this.branch_code;
            }
            set
            {
                this.branch_code = value;
            }

        }
        public string Pub_bank_name { get; set; }
        public string Pub_bank_addr { get; set; }
        //public string Pub_Fbank_phone { get; set; }
        //public string Pub_bank_fax { get; set; }
        //public string pub_zone_name { get; set; }
        //public string pub_zone_code { get; set; }
        public string pub_bank_branch { get; set; }
        //public string pub_bbbank_code { get; set; }
        //public string PUB_BANK_PALACE { get; set; }
        //public string INCH_DESIG { get; set; }
        //public string OnLineYN { get; set; }
        //public string validity_date { get; set; }
        //public string Online_Trn_AllowYN { get; set; }
        //public string localtrn_dt { get; set; }
        //public string Last_repl_date { get; set; }
        public string islamicBankYN { get; set; }
        //public string IndependantBrYN { get; set; }
        //public string DD_Issue_GL_Accountno { get; set; }
        //public string Country_code { get; set; }
        //public string br_cash_limit { get; set; }
        //public string LienceNo { get; set; }
        //public string processyn { get; set; }
        //public string OnLineDDIssueYN { get; set; }
        //public string sysdate_entryformat { get; set; }
        //public string sysdate_viewformat { get; set; }
        //public string syslcamt_viewformat { get; set; }
        //public string sysfcamt_viewformat { get; set; }
        //public string BNKCOMPANY_ID { get; set; }
        //public string capitalYN { get; set; }



    }



}
