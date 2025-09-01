using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class FX_Form_LocalValues
	{
		public Int64 sl_no { get; set; }
		public string ref_no { get; set; }
		public string formid { get; set; }
		public string rid { get; set; }
		public string f_value { get; set; }
		public DateTime tsysdate { get; set; }
	}
}
