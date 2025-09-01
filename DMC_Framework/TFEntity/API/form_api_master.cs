using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.API
{
    [Serializable]
    public class form_api_master
    {
        public string api_id { get; set; }
        public string api_key { get; set; }
        public string user_code { get; set; }
        public string user_pass { get; set; }
        public int status { get; set; }
        public DateTime tsys_date { get; set; }
        public int api_sys_user_code { get; set; }
        public string app_id { get; set; }
    }
}
