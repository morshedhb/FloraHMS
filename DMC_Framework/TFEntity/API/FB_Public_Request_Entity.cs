using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.API
{
    public class FB_Public_Request_Entity
    {
        public string api_key { get; set; }
        public string user_id { get; set; }
        public string secret_code { get; set; }
        //public string operation_name { get; set; }
        public string content { get; set; }
        public string branch_code { get; set; }
        public bool CenterADUseYN { get; set; } //only for FX module



        public string res_code { get; set; }
        public string res_msg { get; set; }
        public string res_content { get; set; }

    }
}
