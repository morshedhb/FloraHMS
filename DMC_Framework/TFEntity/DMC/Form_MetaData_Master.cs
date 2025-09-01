using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class Form_MetaData_Master
	{
		public string Meta_Key { get; set; }
		public string Meta_Details { get; set; }
		public string Meta_Group { get; set; }
		public int Status { get; set; }
		public DateTime tsys_date { get; set; }

	}
}
