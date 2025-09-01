using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class LcAuthorizationRegister_entity_FormIssue
    {
       public string mcustomer{set;get;}
       public DateTime mtdate{set;get;}
       public string mseries{set;get;}
       public decimal mstart_se { set; get; }
       public decimal mterm { set; get; }
       public decimal mend_se { set; get; }
       public string mcategory{set;get;}
       public string pub_bank_id{set;get;}
       public int muser_code { set; get; }
    }
}
