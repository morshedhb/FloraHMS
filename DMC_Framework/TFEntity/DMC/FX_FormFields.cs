using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]
	public class FX_FormFields
	{
		public string RID { get; set; }
		public string FormID { get; set; }
		public int FieldIndex { get; set; }
		public string DeveloperID { get; set; }
		public string FieldCaption { get; set; }
		public string FieldCaption_Islamic { get; set; }
		public string FieldDataType { get; set; }
		public int FieldDataTypeLength { get; set; }
		public int LengthAfterDecimal { get; set; }
		public string enableYN { get; set; }
		public string SessionValueToken { get; set; }
		public string CheckValueYN { get; set; }
		public string ColName { get; set; }
		public string VisibleYN { get; set; }
		public string DefaultValues { get; set; }
		public string UniqueYN { get; set; }
		public string NullYN { get; set; }
		public string FindYN { get; set; }
		public string AutoCompleteTable { get; set; }
		public string AutoCompleteColumn { get; set; }
		public string AutoCompleteMultiSelectYN { get; set; }
		public string AutoCompleteEnableFilterYN { get; set; }
		public string EncryptYN { get; set; }
		public string ShowReportYN { get; set; }
		public string Ref_Field_YN { get; set; }
		public decimal SortOrder { get; set; }
		public int TabID { get; set; }
		public string AutoCompleteQuery { get; set; }
		public string Change_Event_YN { get; set; }
		public string Update_Col_YN { get; set; }
		public string TBL_NAME { get; set; }
		public string Find_Query { get; set; }
		public DateTime tSysDate { get; set; }
		public string Left_Right { get; set; }
		public string Control_Type { get; set; }
		public string btn_excelYN { get; set; }
		public string tbl_col_name { get; set; }

	}
}
