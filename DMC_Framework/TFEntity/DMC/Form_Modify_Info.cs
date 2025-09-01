using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class Form_Modify_Info
	{
		public string FormID { get; set; }
		public string RID { get; set; }
		public string enableYN { get; set; }
		public string DefaultValues { get; set; }
		public int status { get; set; }
		public DateTime tsys_date { get; set; }
		public string Modify_Module { get; set; }
		public string Ref_Field_YN { get; set; }
		public string validation_sp_name { get; set; }
	}
}
