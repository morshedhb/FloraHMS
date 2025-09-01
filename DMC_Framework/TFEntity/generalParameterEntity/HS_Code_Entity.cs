using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.generalParameterEntity
{
   public class HS_Code_Entity
    {
       public string SectionCode { get; set; }
       public string HSCODE { get; set; }
       public string HSCODE_10Digit { get;set;}
       public string DESCRIPTION { get; set; }
       public decimal CD { get; set; }
       public decimal SD { get; set; }
       public decimal VAT { get; set; }
       public decimal AIT { get; set; }
       public decimal RD { get; set; }
       public decimal ATV { get; set; }
       public decimal TTI { get; set; }
       public string UnitCode { get; set; }
       public string user_alert { get; set; }
       public int florabank_id { get; set; }
       public DateTime ServerDate { get; set; }

       public string status { get; set; }
       public string BlackListedYN { get; set; }

    }
}
