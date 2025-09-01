using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Export_Control_Number_Entity
    {
        public DateTime  tdate	{set;get;}
        public string   control_no	{set;get;}
        public string branch_code	{set;get;}
        public string  customer	{set;get;}
        public decimal LC_Limit	{set;get;}
        public int user_code	{set;get;}
        public string Status { set; get; }
        public decimal TOT_BTB_AMT	{set;get;}
        public string Cross_currency_YN	{set;get;}
        public decimal Lc_limit_Local	{set;get;}
        public decimal Tot_btb_local	{set;get;}
        public string curr_code { set; get; }
        public DateTime mServerDate { set; get; }
        public int florabankId { set; get; }
        public string year { set; get; }
    }
}
