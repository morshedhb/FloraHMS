using System;
using System.Collections.Generic;
using System.Text;
using TFEntity.Admin;

namespace TFEntity
{
    public class InputParameter_Entity
    {
        public string pName { get; set; }
        public string pValue { get; set; }
        public string pType { get; set; }// value will be : int,string,datatable,list....

        public List<TwoColumnTableType_Entity> twoColList { get; set; }
    }
}
