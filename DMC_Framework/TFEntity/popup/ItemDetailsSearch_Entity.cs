using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.popup
{
   public class ItemDetailsSearch_Entity
    {
        /*Item Details*/
        public string slno { get; set; }
        public decimal quantity { get; set; }
        public string HS_code { get; set; }
        public string operation_type { get; set; }
        public string measuring_unit { get; set; }
        public decimal amount { get; set; }
        public string decription { get; set; }
        public decimal unit_price { get; set; }
        public string org_country { get; set; }
        public string lc_no { get; set; }
        public string Branch_code { get; set; }
        public string AdCode { set; get; }
        public string commodity_code { get; set; }
        public DateTime tdate { set; get; }
        public int user_code { set; get; }
        public string module { get; set; }
        public string AccountNo { get; set; }
    }

}
