using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class Form_Local_Lang
    {
        public string lang_id { get; set; }
        public string FormID { get; set; }
        public string RID { get; set; }
        public string Meta_Key { get; set; }
        public string btn_name { get; set; }
        public string default_lang_value { get; set; }
        public string lang_value { get; set; }
        public string remarks { get; set; }
        public DateTime tsys_date { get; set; }
        public int status { get; set; }


    }
}
