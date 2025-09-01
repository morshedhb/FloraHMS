using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FormTabs_Entity
	{
		public string RID { get; set; }
		public int TabID { get; set; }
		public string TabName { get; set; }
		public int Status { get; set; }
		public DateTime tSysDate { get; set; }
		public string tab_col_no { get; set; }
		public string Visible_YN { get; set; } = "Y";

	}
}
