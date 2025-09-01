using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.Remittance
{
    public class Inward_Remittance_Other_Entity
    {
        public string INR_No { get; set; }
        public DateTime tdate { get; set; }
        public string Customer { get; set; }
        public string Branch_Code { get; set; }
        public DateTime OpenDate { get; set; }
        public string Curr_Code { get; set; }
        public string BB_Curr_Code { get; set; }
        public decimal Amount_FC { get; set; }
        public decimal FC_Rate { get; set; }
        public decimal Amount_TK { get; set; }
        public string Remi_Type { get; set; }//Travel/Medical/Education/Other
        public string From_Country_BBCode { get; set; }
        public string Purpose_BBCode { get; set; }
        public string Purpose_Description { get; set; }
        public string Form_Type { get; set; }//ICT/NON ICT
        public string Remiting_Bank_Name { get; set; }
        public string Remiting_Bank_Address { get; set; }
        public string Sender_Name { get; set; }
        public string Sender_Address { get; set; }
        public int UserCode { get; set; }
        public DateTime sysDate { get; set; }
        public int EditUserCode { get; set; }
        public DateTime EditDate { get; set; }
        public string PassYN { get; set; }
        public int PassUser { get; set; }
        public DateTime PassDate { get; set; }
        public DateTime PassSysDate { get; set; }
        public int Status { get; set; }



        public int FlorabankID { get; set; }
        public string UserName { get; set; }
        public string EditUserName { get; set; }
        public string PassUserName { get; set; }
        public string CustomerName { get; set; }
        public string StatusName { get; set; }
    }
}
