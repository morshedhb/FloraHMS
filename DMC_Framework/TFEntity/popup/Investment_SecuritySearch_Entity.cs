using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.popup
{
   public class Investment_SecuritySearch_Entity
    {
        /*Loan Investment Security PopUp*/
       public string accountno { get; set; }
        public decimal recordno { get; set; }
        public string Security_code { get; set; }
        public string Security_category_code { get; set; }
        public string Ref_No { get; set; }
        public DateTime Ref_date { get; set; }
        public decimal Security_value { get; set; }
        public string Item { get; set; }
        public int qty { get; set; }
        public decimal Force_sale_value { get; set; }
        public string Location { get; set; }
        public string shipment_validity { get; set; }
        public string position_of_goods { get; set; }
        public string status_of_security { get; set; }
        public string action_taken_of_security { get; set; }
        public string ins_company { get; set; }
        public decimal ins_value { get; set; }
        public DateTime ins_expiry_dt { get; set; }
        public DateTime last_verify_date { get; set; }
        public int last_verify_id { get; set; }
        public string other_description { get; set; }
        public string branch_code { get; set; }


        public string batchno { get; set; }

    }
}
