using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class FX_Form_Btn_Remap
	{
		public string btn_remap_id { get; set; }
		public string Form_Id { get; set; }
		public string Form_RID { get; set; }
		public string btn_value { get; set; }
		public int user_code { get; set; }
		public DateTime tSys_date { get; set; }
		public int Status { get; set; }

	}
}
