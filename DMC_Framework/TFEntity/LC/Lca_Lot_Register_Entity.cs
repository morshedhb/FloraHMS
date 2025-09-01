using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Lca_Lot_Register_Entity
    {
        public DateTime tdate	{set;get;}
        public string branch_code{set;get;}
        public string category	{set;get;}
        public string pre_fixed	{set;get;}
        public string lca_no {set;get;}
        public int s_series{set;get;}
        public int terms{set;get;}
        public int e_series{set;get;}
        public int Ent_user	{set;get;}
        public int status{set;get;}
        public string authorizeYN	{set;get;}
        public int authorize_user{set;get;}
        public DateTime authorize_date { set; get; }
    }
}
