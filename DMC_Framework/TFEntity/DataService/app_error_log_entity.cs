using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DataService
{
    public class app_error_log_entity
    {
        public string error_id { get; set; }
        public DateTime tsysdate { get; set; }
        public string query_text { get; set; }
        public string error_msg { get; set; }
        public string remarks { get; set; }

    }
}
