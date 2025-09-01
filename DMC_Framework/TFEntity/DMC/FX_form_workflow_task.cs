using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_form_workflow_task
	{
		public string task_id { get; set; }
		public string wf_id { get; set; }
		public string task_name { get; set; }
		public decimal task_order { get; set; }
		public string task_menu_id { get; set; }
		public int status { get; set; }
		public int user_code { get; set; }
		public DateTime tsys_date { get; set; }

	}
}
