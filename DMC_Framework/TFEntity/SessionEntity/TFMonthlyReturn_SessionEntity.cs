using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace TFEntity.SessionEntity
{
    public class TFMonthlyReturn_SessionEntity
    {
        public string RID { get; set; }
        public string ReportName { get; set; }
        public string ReportHeader { get; set; }

        public DataTable parameterDT { get; set; }



        // for XML
        public string XMLRootNodeName { get; set; }
        public string XMLRecordSetName { get; set; }



        public string ExportExcelYN { get; set; }
        public string ExportPdfYN { get; set; }
    }
}
