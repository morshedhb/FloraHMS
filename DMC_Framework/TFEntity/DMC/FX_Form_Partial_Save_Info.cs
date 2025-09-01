using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_Form_Partial_Save_Info
	{
		public Int64 Partial_Save_ID { get; set; }
		public string temp_file_name { get; set; }
		public int user_code { get; set; }
		public string form_id { get; set; }
		public string rid { get; set; }
		public string f_value { get; set; }

	}
}
