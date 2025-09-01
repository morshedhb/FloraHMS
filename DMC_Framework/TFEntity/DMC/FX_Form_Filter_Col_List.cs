using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class FX_Form_Filter_Col_List
	{
		public Int64 RID { get; set; }
		public string FormID { get; set; }
		public string col_name { get; set; }
		public string table_name { get; set; }
		public string HeadText { get; set; }
		public string col_datatype { get; set; }
		public int status { get; set; }
		public DateTime tsys_date { get; set; }

	}
}
