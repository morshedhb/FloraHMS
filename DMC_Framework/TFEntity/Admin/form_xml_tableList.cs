using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Admin
{
	[Serializable]
	public class form_xml_tableList
	{
		public string tbl_id { get; set; }
		public string tbl_name { get; set; }
		public string db_name { get; set; }
		public string tbl_type { get; set; }
		public int active_status { get; set; }

	}
}
