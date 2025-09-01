using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_FormTrigger
	{
		public string RID { get; set; }
		public string FormID { get; set; }
		public int FieldIndex { get; set; }
		public string Trigger_ID { get; set; }
		public string Trigger_Type { get; set; }
		public string TargetFieldsIndexs { get; set; }
		public string AutoFill_Source { get; set; }
		public int Status { get; set; }
		public string tSysDate { get; set; }
		public string DeveloperID { get; set; }

	}
}
