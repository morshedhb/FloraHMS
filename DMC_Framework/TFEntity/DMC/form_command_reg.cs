using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class form_command_reg
	{
		public string cmd_id { get; set; }
		public string cmd_text { get; set; }
		public string app_type { get; set; }
		public string op_type { get; set; }
		public string cmd_operation { get; set; }
		public string remarks { get; set; }
		public int status { get; set; }
		public DateTime tsys_date { get; set; }
		public string cmd_operation_2 { get; set; }
	}
}
