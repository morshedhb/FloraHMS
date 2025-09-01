using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class FX_Form_HelpText
	{
		public string help_id { get; set; }
		public string formid { get; set; }
		public string rid { get; set; }
		public string help_type { get; set; }
		public string help_topic { get; set; }
		public string help_detail_text { get; set; }
		public int status { get; set; }
		public DateTime tsysdate { get; set; }

	}
}
