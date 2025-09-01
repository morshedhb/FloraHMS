using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class FX_Form_AutoFill_Parameters
	{
		public string RID { get; set; }
		public int Parameter_Index { get; set; }
		public string Value_Type { get; set; }
		public string Value_Keyword { get; set; }
		public DateTime tSysDate { get; set; }
		public string DeveloperID { get; set; }
	}
}
