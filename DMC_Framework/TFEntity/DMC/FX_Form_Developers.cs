using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class FX_Form_Developers
	{
		public Int64 RID { get; set; }
		public string DeveloperID { get; set; }
		public string Developer_Name { get; set; }
		public int status { get; set; }

	}
}
