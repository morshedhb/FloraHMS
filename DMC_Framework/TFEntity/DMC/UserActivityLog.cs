using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    public class UserActivityLog
    {
        public int user_code { get; set; }
        public DateTime tdate { get; set; }
        public DateTime tsys_date { get; set; }
        public string branch_code { get; set; }
        public string form_name { get; set; }
        public string user_activity_detail { get; set; }
    }
}
