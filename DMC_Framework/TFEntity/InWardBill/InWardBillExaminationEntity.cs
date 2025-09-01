using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.InWardBill
{
    public class InWardBillExaminationEntity
    {

        public String Doc_no { get; set; }
        public DateTime Tdate { get; set; }

        public String Exam_Result { get; set; }

        public String Description { get; set; }

        public String Doc_Status { get; set; }

        public int User_code { get; set; }
        public int florabank_id { get; set; }
        public DateTime ServerDate { get; set; }

        public string bill_of_entry_no { get; set; }
    }
}
