using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class DocReceivLodge_ENtity
    {
        public string doc_type { get; set; }
        public string lc_no { get; set; }
        public string serial_no { get; set; }
        public DateTime issue_dt { get; set; }
        public string curr_code { get; set; }
        public decimal amount_fc { get; set; }
        public int duration_mm { get; set; }
        public DateTime maturity_dt { get; set; }
        public string lodgment_YN { get; set; }
        public string remarks { get; set; }
        public string ad_code { get; set; }
        public string branch_code { get; set; }
        public int user_code { get; set; }
        public int florabank_ID { get; set; }
        public DateTime serverDate { get; set; }
    }
}
