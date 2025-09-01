using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.SystemParameter
{
   public class Para_Cus_rate_Discount_Entity
    {

        public string  Discount_Code	{set;get;}
        public string  Customer	{set;get;}
        public string Curr_Code	{set;get;}
        public decimal Rate_Discount	{set;get;}
        public DateTime tDate	{set;get;}
        public DateTime Effective_Date	{set;get;}
        public DateTime Expire_Date	{set;get;}
        public int Status { set; get; }

        public int Entry_User	{ set; get; }
        public string authorizeYN	{ set; get; }
        public int authorize_user	{ set; get; }
        public DateTime authorize_date { set; get; }

      

    }
}
