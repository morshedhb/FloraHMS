using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.PartialSaving
{
    public class PartialSave_Entity
    {
        public int User_Code { get; set; }
        public string customer { get; set; }
        public string Module { get; set; }
        public string atype_code { get; set; }
        public DateTime tDate { get; set; }
        public string ColumnName { get; set; }
        public string ColValue { get; set; }
    }
}
