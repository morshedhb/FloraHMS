using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class OtherIncome_Entity
    {
    public string   Ref_No{set;get;}
    public string DR_AccountNo	{set;get;}
    public DateTime Tdate	{set;get;}
    public decimal Amount_tk	{set;get;}
    public string CR_AccountNo	{set;get;}
    public int User_Code	{set;get;}
    public string Branch_Code	{set;get;}
    public string Remark	{set;get;}
    public decimal FC_Rate{set;get;}
    public decimal Amount_FC{set;get;}
    public string Curr_Code	{set;get;}
    public string nostro_ac { get; set; }
    public string payment_mode { get; set; }
		
    }
}
