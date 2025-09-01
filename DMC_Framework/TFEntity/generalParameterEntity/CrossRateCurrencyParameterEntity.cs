using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.generalParameterEntity
{
   public class CrossRateCurrencyParameterEntity
    {
     public string  curr_code	{set;get;}
     public string per_curr_code{set;get;}
     public decimal selling_rate{set;get;}
     public decimal buying_rate { set; get; }
    }
}
