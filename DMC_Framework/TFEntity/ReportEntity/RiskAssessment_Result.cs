using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class RiskAssessment_Result
    {
        public string customer { get; set; }
        public decimal HighRisk { get; set; }
        public decimal MediumRisk { get; set; }
        public decimal LowRisk { get; set; }
        public decimal ActualRisk { get; set; }
        public string RiskLevel { get; set; }
    }
}
