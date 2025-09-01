using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_Form_Reports
	{
		public string report_id { get; set; }
		public string report_name { get; set; }
		public string report_description { get; set; }
		public string query_text { get; set; }
		public int status { get; set; }
		public DateTime tsys_date { get; set; }
		public string app_id { get; set; }
		public string module { get; set; }
		public string db_name { get; set; }
		public string db_server { get; set; }

	}
}
