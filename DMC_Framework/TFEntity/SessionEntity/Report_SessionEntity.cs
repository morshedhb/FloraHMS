using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace TFEntity.SessionEntity
{
    public class Report_SessionEntity
    {
        public string plc_type { get; set; }
        public string lc_type { get; set; }
        public string otherBranch { get; set; }
        public DataTable DataSourceDt { get; set; }
        public string reportName { get; set; }



        public List<dynamic> reportSourceList { get; set; }
        public Dictionary<string, dynamic> parameterList { get; set; }
        public string reportClassName { get; set; }

        public string reportSourceType { get; set; }

    }
}
