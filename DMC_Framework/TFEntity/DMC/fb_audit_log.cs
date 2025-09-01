using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	public class fb_audit_log
	{
		public string account_no { get; set; }
		public string menu_id { get; set; }
		public string form_id { get; set; }
		public int user_code { get; set; }
		public DateTime tdate { get; set; }
		public string operation_name { get; set; }
		public string app_id { get; set; }
		public string module { get; set; }
		public string atype_code { get; set; }
		public DateTime tsys_date { get; set; }
		public string branch_code { get; set; }
		public decimal version_no { get; set; }
		public string rid { get; set; }
		public string col_name { get; set; }
		public string old_value { get; set; }
		public string new_value { get; set; }
		public string remarks { get; set; }

	}
}
