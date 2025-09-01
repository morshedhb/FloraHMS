using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_form_workflow_master
	{
		public string wf_id { get; set; }
		public string wf_name { get; set; }
		public string wf_description { get; set; }
		public DateTime tsys_date { get; set; }
		public int user_code { get; set; }
		public int status { get; set; }
		public string job_sector { get; set; }

	}
}
