using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace TFEntity.DMC
{
	[Serializable]

	public class FormTrigger
    {
        public string RID { get; set; }
        public string FormID { get; set; }
        public int FieldIndex { get; set; }
        public string Trigger_ID { get; set; }
        public string Trigger_Type { get; set; }
        public string TargetFieldsIndexs { get; set; }
        public string AutoFill_Source { get; set; }
        public int Status { get; set; }


        //extra
        public DataTable AutoFill_Source_DT { get; set; }


    }
}
