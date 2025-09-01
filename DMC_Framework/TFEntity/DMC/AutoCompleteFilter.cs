using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    public class AutoCompleteFilter
    {
        public string OBJECT_NAME { get; set; }
        public string ARGUMENT_NAME { get; set; }
        public string DATA_TYPE { get; set; }
        public int POSITION { get; set; }
        public string IN_OUT { get; set; }
        public int DATA_LEN { get; set; }

        //Extra 
        public string FieldValue { get; set; } = "";

    }
}
