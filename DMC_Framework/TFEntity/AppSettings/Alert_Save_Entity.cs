using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.DMC;

namespace TFEntity.AppSettings
{
	public class Alert_Save_Entity
	{
		/// <summary>
		/// para_id come from FX_Common_parameter Table 
		/// group_code come from Param_tran_alert_type table (Florabank_online database)
		/// </summary>
		public string para_id { get; set; }
		public string ref_no { get; set; }
		public string group_code { get; set; }
		public string customer { get; set; }
		public string atype_code { get; set; }

		public string app_id { get; set; }
		public string form_id { get; set; }





	}
}
