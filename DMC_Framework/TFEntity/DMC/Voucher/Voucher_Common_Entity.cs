using System;
using System.Collections.Generic;
using System.Text;

namespace TFEntity.DMC.Voucher
{
    public class Voucher_Common_Entity
    {

        public string Branch_Code { get; set; }  //Session
        public DateTime Server_Date { get; set; }  //Session
        public int User_Code { get; set; }  //Session
        public string LC_Reference_No { get; set; }  //  
        public string LC_Type_Code { get; set; }   // Need for getting voucher setup
        public string module_type { get; set; }  // Need for getting voucher setup
        public string Bill_Ac_No { get; set; }    
        public decimal Amount_FC { get; set; }  
        public string Curr_Code { get; set; }     // Need for getting voucher setup
        public decimal FC_Rate { get; set; }  
        public string Operation_Type { get; set; }    // Need for getting voucher setup
        public string FCRate_Type { get; set; } 
        public string Customer { get; set; }   
        public string Bank_Code { get; set; }  
        public string VoucherInfo { get; set; } 
        public string CustomerRemark { get; set; }   
        public string AddMoreRemarkYN { get; set; }  
        public string Current_FCRate_AppliedYN { get; set; }  
        public string Account_Wise_CurrencyYN { get; set; }  

    }
}
