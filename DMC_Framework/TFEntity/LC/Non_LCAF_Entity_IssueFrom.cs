using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Non_LCAF_Entity_IssueFrom
    {
        public int slno {set;get;}
        public string area_code	{set;get;}
        public decimal bin_no{set;get;}
        public string irc_no{set;get;}
        public string customer{set;get;}
        public string curr_code_no{set;get;}
        public decimal lca_no{set;get;}
        public decimal lca_value{set;get;}
        public DateTime lca_dt{set;get;}
        public string lcaf_type{set;get;}
        public string import_type{set;get;}
        public DateTime lca_expire_dt{set;get;}
        public string import_comm_type{set;get;}
        public string lc_no	{set;get;}
        public string lc_category{set;get;}
        public string branch_code{ set; get; }
        //**************************
        public string type_of_lc { set; get; }
        public string curr_bb_code { set; get; }
        public string sector { set; get; }

    }
}
