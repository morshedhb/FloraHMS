using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class RiskAssessment_mstr
    {
        public string customer { get; set; }
        public string customer_name { get; set; }
        public string customer_address { get; set; }
        public string IRC_No { get; set; }
        public string ERC_No { get; set; }
        public string BEPZA_No { get; set; }
        public string BIN_No { get; set; }
        public string TIN_No { get; set; }
        public string AssessmentPeriod { get; set; }
        public DateTime AssessmentDate { get; set; } = new DateTime();
        public DateTime Tdate { get; set; }
    }
}
