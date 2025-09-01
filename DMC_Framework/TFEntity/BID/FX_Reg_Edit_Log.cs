using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.BID
{
    public class FX_Reg_Edit_Log
    {
        public Int64 RID { get; set; }
        public string module { get; set; }
        public string ref_no { get; set; }
        public string head { get; set; }
        public string value { get; set; }
        public string oldValue { get; set; }
        public DateTime tdate { get; set; }
        public string remarks { get; set; }
        public int userCode { get; set; }
        public DateTime sys_date { get; set; }
        public string passYN { get; set; }
        public int passUser { get; set; }
        public DateTime passSysDate { get; set; }
        public string Table_Name { get; set; }
        public string Table_Ref_Col_Name { get; set; }
        public string batch_no { get; set; }
        public string app_id { get; set; }


    }
}
