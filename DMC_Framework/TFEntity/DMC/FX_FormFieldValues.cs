using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_FormFieldValues
	{
		public string RID { get; set; }
		public string FormID { get; set; }
		public string ValueSource { get; set; }
		public string Value_Type { get; set; }
		public DateTime tSysDate { get; set; }

	}
}
