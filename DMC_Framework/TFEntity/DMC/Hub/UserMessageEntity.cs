using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC.Hub
{
    public class UserMessageEntity
    {
        public int from_user_code { get; set; }
        public int to_user_code { get; set; }
        public string from_user_name { get; set; }
        public string to_user_name { get; set; }
        public string msg_text { get; set; }
        public DateTime msg_DateTime { get; set; } = DateTime.Now;

    }
}
