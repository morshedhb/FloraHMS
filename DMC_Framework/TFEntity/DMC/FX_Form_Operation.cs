using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_Form_Operation
	{
		public string FormID { get; set; }
		public string FormOperation { get; set; }
		public string sp_name { get; set; }
		public DateTime tSysDate { get; set; }

	}
}
