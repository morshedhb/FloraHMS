using System;
using System.Collections.Generic;
using System.Text;

namespace TFEntity
{
    public class MultipleQueryForTransection
    {
        public string queryText { get; set; }
        public Dictionary<string, string> parameters { get; set; }
        public bool isSP { get; set; }
        //public Dictionary<object, object> returnValue { get; set; }
        public List<ReturnValue> rValue { get; set; }
    }
}
