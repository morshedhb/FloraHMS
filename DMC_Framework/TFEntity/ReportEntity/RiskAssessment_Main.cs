using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.ReportEntity
{
    public class RiskAssessment_Main
    {
        public RiskAssessment_mstr riskMstr { get; set; } = new RiskAssessment_mstr(); 
        public List<RiskAssessmentTCD> RiskAssTCDS { get; set; } = new List<RiskAssessmentTCD>();// Trade Customer Demographic
        public List<RiskAssessmentGLTT> RiskAssGLTTs { get; set; } = new List<RiskAssessmentGLTT>(); //Geographic locations of trade transactions
        public List<RiskAssessmentPS> RiskAssPSs { get; set; } = new List<RiskAssessmentPS>(); //Product/Service
        public List<RiskAssessmentTTH> RiskAssTTHs { get; set; } = new List<RiskAssessmentTTH>(); //Transactions Trade/History
    }
}
