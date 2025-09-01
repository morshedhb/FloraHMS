using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	public class NewLocalForm_Entity
	{
		public string FormID { get; set; }
		public string Module { get; set; }
		public string FormName { get; set; }
		public int Status { get; set; }
		public string AppType { get; set; }
		public int sortOrder { get; set; }
		public string TblName { get; set; }
		public int NumberOfColumns { get; set; }
		public string Save_Btn_VisibleYN { get; set; }
		public string Update_Btn_VisibleYN { get; set; }
		public string Delete_Btn_VisibleYN { get; set; }
		public string reportYN { get; set; } = "N";
		public string NewTable_YN { get; set; } = "Y";
		public string DB_Name { get; set; }


	}
}
