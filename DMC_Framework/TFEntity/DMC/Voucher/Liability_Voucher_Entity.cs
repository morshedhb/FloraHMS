using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace TFEntity.DMC.Voucher
{
    public class Liability_Voucher_Entity
    {

//sql = "sp_ins_vou_import_export_trn";

        public string bill_no { get; set; }
        public string Branch_code { get; set; }
        public string customer { get; set; }
        public int user_code { get; set; }
        public string Sub_Module_Code { get; set; }
        public string Module_Type { get; set; }
        public string Operation_Type { get; set; }
        public string gl_dr_accountno { get; set; }
        public string gl_cr_accountno { get; set; }
        public string Lc_No { get; set; }
        public DateTime Tdate { get; set; }
        public DateTime refdate { get; set; }
        public string trn_code { get; set; }
        public decimal amount_tk { get; set; }
        public string curr_code { get; set; }
        public decimal Amount_fc { get; set; }
        public decimal fcrate { get; set; }
        public string Module { get; set; }
        public string textremarks { get; set; }


        //Extra
        public string Operation_Name { get; set; }
        public string BatchNo { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string gl_dr_accountno_Name { get; set; }
        public string gl_cr_accountno_Name { get; set; }

        public string vCode { get; set; } = "";
        public string vMsg { get; set; } = "";


    }
}
