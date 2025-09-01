using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Voucher
{
    public class parameter_GL_integration_entity
    {
        public int user_code { get; set; }
        public string lc_type_code { get; set; }
        public string Accountno { get; set; }
        public string operation_Type { get; set; }
        public string dr_cr { get; set; }
        public string charge_code { get; set; }
        public decimal amount_local { get; set; }
        public string module { get; set; }
        public string trn_code { get; set; }
        public int RID { get; set; }
        public string BranchCode { get; set; }
        public string AccountChangeYN { get; set; }
        public string amt_formule { get; set; }
        public string BranchChangeYN { get; set; }
        public string Amount_ChangeYN { get; set; }
        public string Reg_Col_Name { get; set; }
        public string Reg_Col_Name_amt { get; set; }

    }
}
