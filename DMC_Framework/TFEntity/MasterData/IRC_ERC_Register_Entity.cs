using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.MasterData
{
    public class IRC_ERC_Register_Entity
    {
        public int florabank_ID { get; set; }
        public string irc_no { get; set; }
        public string customer { get; set; }
        public string sector { get; set; }
        public decimal irc_limit { get; set; }
        public DateTime issue_date { get; set; }
        public string issue_place { get; set; }
        public DateTime expiry_dt { get; set; }
        public string on_selected_branch { get; set; }
        public string branch_code { get; set; }
        public int user_code { get; set; }
        public string LimitYN { get; set; }
        public string erc_no { get; set; }
        public DateTime erc_issue_dt { get; set; }
        public DateTime erc_expiry_dt { get; set; }
        public string sl_no { get; set; }
        public decimal bin_no { get; set; }
    }
}
