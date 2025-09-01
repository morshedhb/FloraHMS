using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.IB
{
  public  class Fe_LC_Open_item_detail_IB_Entity
    {
     public string slno	{set;get;}
     public string commodity_code	{set;get;}
     public string lc_no{set;get;}
     public string HS_code	{set;get;}
     public string operation_type{set;get;}
     public DateTime tdate{set;get;}
     public string measuring_unit{set;get;}
     public decimal quantity{set;get;}
     public decimal amount{set;get;}
     public string decription	{set;get;}
     public int user_code{set;get;}
     public string branch_code{set;get;}
     public decimal unit_price{set;get;}
     public string org_country { set; get; }

     public string AdCode { set; get; }
     public string Branch_code { set; get; }
    }
}
