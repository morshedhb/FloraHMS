using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.Common
{
    public class ItemDetailsEntity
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
        /*Added by hira date:2.2.2020 order by zaman vai*/
        public string module { set; get; }
        public string AccountNo { set; get; }

        public string commodity_code { get; set; }
        public string lc_no { get; set; }
        public DateTime tdate { get; set; }
        public int user_code { get; set; }
        public string Branch_code { get; set; }
        public string AdCode { get; set; }
    }
}
