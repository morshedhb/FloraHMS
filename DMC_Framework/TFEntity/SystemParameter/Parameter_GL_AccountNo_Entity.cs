using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.SystemParameter
{
    public class Parameter_GL_AccountNo_Entity
    {
        public int user_code { set; get; }
        public string lc_type_code { set; get; }
        public string Accountno { set; get; }
        public string operation_Type { set; get; }
        public string dr_cr { set; get; }
        public string charge_code { set; get; }
        public decimal amount_local { set; get; }
        public string module { set; get; }
        public string trn_code { set; get; }
        public int RID { set; get; }
        public string BranchCode { set; get; }
        public string AccountChangeYN { set; get; }
        public string BranchChangeYN { set; get; }
        public string amt_formule { set; get; }
        public string Amount_ChangeYN { set; get; }


        public int d_user_code { set; get; }
        public string d_lc_type_code { set; get; }
        public string d_Accountno { set; get; }
        public string d_operation_Type { set; get; }
        public string d_dr_cr { set; get; }
        public string d_charge_code { set; get; }
        public decimal d_amount_local { set; get; }
        public string d_module { set; get; }
    }
}
