using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.AppSettings
{
    public class AlertTemplateEntity
    {
        public string templete_id { get; set; }
        public string msg_type { get; set; }
        public string msg_templete { get; set; }
        public string msg_language { get; set; }
        public int user_code { get; set; }
        public DateTime tsysdate { get; set; }
        public int last_upd_user_code { get; set; }
        public DateTime last_upd_date { get; set; }
        public string module { get; set; }
        public string atype_code { get; set; }
    }
}
