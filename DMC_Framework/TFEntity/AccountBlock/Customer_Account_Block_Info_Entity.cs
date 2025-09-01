using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.AccountBlock
{
   public class Customer_Account_Block_Info_Entity
    {
       public decimal traceno { get; set; }
       public int user_code { get; set; }
       public string accountno { get; set; }
       public string Branch_code { get; set; }
       public decimal block_amt { get; set; }
       public string description { get; set; }
       public int releaseuser_id { get; set; }
       public string release_yn { get; set; }
       public DateTime release_dt { get; set; }
       public DateTime TDATE { get; set; }
       public string approveYN { get; set; }
       public int approve_user_code { get; set; }
       public string approveYN_release { get; set; }
       public int approve_rel_user_code { get; set; }
       public string APPID { get; set; }
       public int florabank_id { get; set; }
       public DateTime ServerDate { get; set; }
    }
}
