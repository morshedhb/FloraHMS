using System;
using System.Collections.Generic;
using System.Text;

namespace TFEntity.DMC
{
	[Serializable]

	public class FormPrimaryFields
    {
        public string RID { get; set; }
        public string FormID { get; set; }
        public int FieldIndex { get; set; }
        public string PK_Col_Name { get; set; }
        public string Col_Data_Type { get; set; }
        public int Parameter_Index { get; set; }




    }
}
