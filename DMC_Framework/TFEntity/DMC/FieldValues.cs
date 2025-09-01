using System;
using System.Collections.Generic;
using System.Text;

namespace TFEntity.DMC
{
    [Serializable]
    public class FieldValues
    {
        public string RID { get; set; }
        public string FormID { get; set; }
        //public int FieldIndex { get; set; }
        public string ValueSource { get; set; }
        public string Value_Type { get; set; }

        //extra

        public string DataText { get; set; }
        public string DataValue { get; set; }

        public string for_loop { get; set; } = "";

    }
}
