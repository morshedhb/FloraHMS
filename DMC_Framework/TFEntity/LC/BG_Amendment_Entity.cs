using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class BG_Amendment_Entity
    {
        public string SL_No	{set;get;}
        public string BG_no	{set;get;}
        public int AmendmentNo	{set;get;}
        public DateTime tDate	{set;get;}
        public DateTime SysDate	{set;get;}
        public string OperationType	{set;get;}
        public decimal Rate	{set;get;}
        public decimal IncreaseAmountFC	{set;get;}
        public decimal IncreaseAmountTK	{set;get;}
        public decimal DecreaseAmountFC	{set;get;}
        public decimal DecreaseAmountTK	{set;get;}
        public decimal MarginPercent{set;get;}
        public decimal MarginAmount	{set;get;}
        public int user_code	{set;get;}
        public string branch_code{set;get;}
        public int edit_user{set;get;}
        public DateTime edit_date	{set;get;}
        public DateTime edit_sysdate{set;get;}
        public string pass_YN{set;get;}
        public int pass_user{set;get;}
        public DateTime pass_date	{set;get;}
        public DateTime pass_sysdate { set; get; }

    }
}
