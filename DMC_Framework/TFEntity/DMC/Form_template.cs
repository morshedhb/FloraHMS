using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class Form_template
	{
		public string template_id { get; set; }
		public string FormID { get; set; }
		public string ui_text { get; set; }
		public string remarks { get; set; }
		public int status { get; set; }
		public DateTime tsysdate { get; set; }
		public int tab_id { get; set; }
	}
}
