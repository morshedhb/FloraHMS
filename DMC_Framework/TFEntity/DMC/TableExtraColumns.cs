using System;
using System.Collections.Generic;
using System.Text;

namespace TFEntity.DMC
{
    public class TableExtraColumns
    {
        public string TableName { get; set; }
        public string ColumnName { get; set; }
        public string Value { get; set; }
        public string SingleQuotationYN { get; set; } = "Y";
    }
}
