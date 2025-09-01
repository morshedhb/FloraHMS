using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class form_enquiry_tbl_reg
    {
        public string enquiry_table_id { get; set; }
        public string data_source_name { get; set; }
        public string db_object_name { get; set; }
        public string db_object_type { get; set; }
        public string db_name { get; set; }
        public string remarks { get; set; }
        public int status { get; set; }
        public DateTime tsys_date { get; set; }
    }
}
