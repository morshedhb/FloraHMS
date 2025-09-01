using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class RiskAssessment_Details
    {
        public string customer { get; set; }
        public string RiskComponent { get; set; }
        public int SLNO { get; set; }
        public string Riskparameter { get; set; }
        public string ScoringCriteria { get; set; }
        public int ObtainedScore { get; set; }
        public int MaxScore { get; set; }
        public int ComRiskLevel { get; set; }
        public string RiskGroup { get; set; }
        public string ass_remarks { get; set; }
        public string auth_remarks { get; set; }
        public int risk_para_id { get; set; }
    }
}
