using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC.ReportBuilder
{
	[Serializable]
	public class RPT_Master
	{
		public string ReportID { get; set; } = "";
		public string ReportName { get; set; } = "";
		public string ReportTitle { get; set; } = "";
		public string ReportDescription { get; set; } = "";
		public string FooterTitle { get; set; } = "";
		public List<string> TableNameList { get; set; } = new List<string>();
		public string QueryText { get; set; } = "";


	}
}
