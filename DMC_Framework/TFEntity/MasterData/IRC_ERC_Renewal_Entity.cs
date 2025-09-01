using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.MasterData
{
   public class IRC_ERC_Renewal_Entity
    {

        public string   irc_no	{set;get;}
        public string renewal_year	{set;get;}
        public decimal irc_charge_amt{set;get;}
        public string  challan_no{set;get;}
        public DateTime tdate{set;get;}
        public string  given_br_irc{set;get;}
        public DateTime expiry_dt{set;get;}
        public string  branch_code{set;get;}
        public int user_code{set;get;}
        public string sl_no_detail	{set;get;}
        public string erc_no	{set;get;}
        public DateTime erc_issue_dt	{set;get;}
        public DateTime erc_expiry_dt{set;get;}
        public string given_br_erc { set; get; }
    }
}
