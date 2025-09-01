using System;
using System.Collections.Generic;
using System.Text;

namespace TFEntity.DMC
{
	[Serializable]

	public class Form_AutoFill_Parameters
    {

        public string RID { get; set; }//this is Actually RID of the field from FormFields Table
        public int Parameter_Index { get; set; }
        public string Value_Type { get; set; }//this should be SESSION/STATIC/FIELD,
        public string Value_Keyword { get; set; } // is Vaue_Type is FIELD then this value will be the RID of that field from FormFields Table

        //Extra Col
        public string Value { get; set; }

    }
}
