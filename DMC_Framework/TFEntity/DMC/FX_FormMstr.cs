using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_FormMstr
	{
		public string RID { get; set; }
		public string ClientID { get; set; }
		public string FormID { get; set; }
		public string DeveloperID { get; set; }
		public string Module { get; set; }
		public string FormName { get; set; }
		public DateTime sysdate { get; set; }
		public int Status { get; set; }
		public string AppType { get; set; }
		public int sortOrder { get; set; }
		public string TblName { get; set; }
		public string ChangeTableStructureYN { get; set; }
		public int NumberOfColumns { get; set; }
		public string Voucher_Tab_Show_YN { get; set; }
		public string Logic_Class { get; set; }
		public string DLL_Path { get; set; }
		public string Load_Func_Name { get; set; }
		public string Validation_Func_Name { get; set; }
		public string Save_Func_Name { get; set; }
		public string Update_Func_Name { get; set; }
		public string Del_Func_Name { get; set; }
		public string Find_Func_Name { get; set; }
		public string Lost_Focus_Func_Name { get; set; }
		public string Command_Func_Name { get; set; }
		public string Save_Btn_VisibleYN { get; set; }
		public string Update_Btn_VisibleYN { get; set; }
		public string Delete_Btn_VisibleYN { get; set; }
		public string Voucher_Class { get; set; }
		public string Voucher_DLL_Path { get; set; }
		public string AuthorizeYN { get; set; }
		public string lc_type_code { get; set; }
		public string charge_voucher_opType { get; set; }
		public string margin_voucher_opType { get; set; }
		public string Copy_Btn_VisibleYN { get; set; }
		public string reportYN { get; set; }
		public int user_code { get; set; }
		public string app_db_name { get; set; }

	}
}
