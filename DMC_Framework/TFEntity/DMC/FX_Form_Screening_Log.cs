using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_Form_Screening_Log
	{
		public Int64 log_id { get; set; }
		public string account_no { get; set; }
		public string lc_type_code { get; set; }
		public string module { get; set; }
		public string Last_Entry_YN { get; set; }
		public string Field_RID { get; set; }
		public Int64 screening_ref_id { get; set; }
		public int user_code { get; set; }
		public DateTime tsysdate { get; set; }
		public string op_type { get; set; }

	}
}
