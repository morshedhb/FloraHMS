using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.popup
{
  public class Link_FDRSearch_Entity
    {
        /************Link FDR POPUP*****************/

        public decimal traceno	{set;get;}
        public string dpAccountno { set; get; }
        public int user_code	{set;get;}
        public DateTime  tdate	{set;get;}
        public int Edit_user_code	{set;get;}
        public DateTime edit_date { set; get; }
        public string branch_code { set; get; }
        public string LnAccountno { set; get; }
        public decimal Principal_amt { set; get; }
        public decimal Ln_per { set; get; }
        public decimal limit { set; get; }
        public decimal Excess_rate { set; get; }
        public string Ac_Status { set; get; }
        public DateTime Status_dt { set; get; }
        public DateTime Ln_dt { set; get; }
        public string LncloseYN { set; get; }
        public string remarks { set; get; }
        public int autho_user_code { set; get; }
        public string autho_yn { set; get; }
        public DateTime autho_date { set; get; }
        public int lien_wd_autho_user_code { set; get; }
        public string lien_wd_autho_yn { set; get; }
        public DateTime lien_wd_autho_date { set; get; }
        public string loan_other_bankYN { set; get; }
        public string other_bank_name { set; get; }
        public string other_bank_details { set; get; }
    }
}
