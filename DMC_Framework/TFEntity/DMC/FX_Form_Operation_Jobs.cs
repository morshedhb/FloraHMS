using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_Form_Operation_Jobs
	{
		public string FormID { get; set; }
		public string FormOperation { get; set; }
		public string job_id { get; set; }
		public int sort_order { get; set; }
		public string sp_name { get; set; }
		public DateTime tSysDate { get; set; }
		public Int64 op_id { get; set; }
		public string job_des { get; set; }
		public string job_sector { get; set; }
	}
}
