using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_FormPrimaryFields
	{
		public string RID { get; set; }
		public string FormID { get; set; }
		public int FieldIndex { get; set; }
		public string PK_Col_Name { get; set; }
		public string Col_Data_Type { get; set; }
		public int Parameter_Index { get; set; }
		public DateTime tSysDate { get; set; }

	}
}
