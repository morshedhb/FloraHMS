using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class form_innerForms
	{
		public string screen_id { get; set; }
		public string ParentFormID { get; set; }
		public string ChildFormID { get; set; }
		public string Btn_Caption { get; set; }
		public string Containing_Tab_Name { get; set; }
		public string InnerFormQueryString { get; set; }
		public string ShowYN { get; set; }
		public string app_id { get; set; }

	}
}
