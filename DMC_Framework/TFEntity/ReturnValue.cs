using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace TFEntity
{
    [Serializable]
    public class ReturnValue
    {
        //for retrun messesge like SP
        public string rCode { get; set; }
        public string rMsg { get; set; }


        // for return value like SP output
        public string rKey { get; set; }
        public string rValue { get; set; }


        // for return datatable
        public bool rIsTable { get; set; }
        public DataTable rTable { get; set; }


        public Dictionary<string, string> rValueList { get; set; }

        public ReturnValue(string rKey1, string rValue1)
        {
            this.rKey = rKey1;
            this.rValue = rValue1;
        }

        public ReturnValue()
        {

        }

    }
}
