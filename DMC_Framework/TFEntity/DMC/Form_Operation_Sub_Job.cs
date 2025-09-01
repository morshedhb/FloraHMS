using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class Form_Operation_Sub_Job
	{
		public Int64 op_id { get; set; }
		public string FormID { get; set; }
		public string RID { get; set; }
		public string FormOperation { get; set; }
		public string job_id { get; set; }
		public int sort_order { get; set; }
		public string logic_type { get; set; }
		public string sp_name { get; set; }
		public string DLL_Path { get; set; }
		public string Logic_Class { get; set; }
		public string Function_Name { get; set; }
		public DateTime tSysDate { get; set; }
	}
}
