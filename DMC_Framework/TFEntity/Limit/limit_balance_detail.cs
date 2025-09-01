using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Limit
{
    public class limit_balance_detail
    {
        public string limit_id { get; set; }
        public string account_no { get; set; }
        public string module { get; set; }
        public string atype_code { get; set; }
        public decimal used_amount { get; set; }
        public string comments { get; set; }
    }
}
