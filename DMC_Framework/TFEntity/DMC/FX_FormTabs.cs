using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_FormTabs
	{
		public string RID { get; set; }
		public int TabID { get; set; }
		public string TabName { get; set; }
		public int Status { get; set; }
		public DateTime tSysDate { get; set; }
		public string tab_col_no { get; set; }

	}
}
