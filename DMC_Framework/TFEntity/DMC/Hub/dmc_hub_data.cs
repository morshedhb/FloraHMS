using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC.Hub
{
    public class dmc_hub_data
    {
        public string rowid { get; set; }
        public string module { get; set; }
        public string atype_code { get; set; }
        public string info_group { get; set; }
        public string col_name { get; set; }
        public string col_value { get; set; }
        public DateTime tsysdate { get; set; }
        public int status { get; set; }
        public string from_user_code { get; set; }
        public string to_user_code { get; set; }
    }
}
