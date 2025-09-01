using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace TFEntity.SessionEntity
{
    public class DynamicForm_SessionEntity
    {
        public string FormID { get; set; }
        public string FormName { get; set; }
        public string FormHeader { get; set; }

        public DataTable parameterDT { get; set; }
        public DataTable AutoFillDT { get; set; }

        public string Edit_RID { get; set; }


        public string AutoComplete_Selected_ParameterIndex { get; set; }
        public string AutoCompleteTable { get; set; }
        public string AutoCompleteColumn { get; set; }
        public string AutoCompleteMultiSelectYN { get; set; }
        public string AutoCompleteEnableFilterYN { get; set; }

        //07-06-20
        public string Ref_Field_Value { get; set; }
    }
}
