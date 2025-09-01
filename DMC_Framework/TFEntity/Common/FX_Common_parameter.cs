using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Common
{
	[Serializable]
	public class FX_Common_parameter
    {

        public string para_id { get; set; }
        public string para_value { get; set; }
        public string para_detail { get; set; }
        public int status { get; set; }
        public int RID { get; set; }
        public DateTime sysDate { get; set; }
        public string para_group { get; set; }
        public string Para_AppType { get; set; }

    }
}
