using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.FxTransactions
{
    public class OtherTransactionEntity
    {
    public string ReferenceNo {set;get;}
    public DateTime tDate	{set;get;}
    public string Branch_Code	{set;get;}
    public string LcType_Code	{set;get;}
    public string  Customer	{set;get;}
    public string AccountNo	{set;get;}
    public string  Curr_Code	{set;get;}
    public decimal FC_Rate	{set;get;}
    public decimal Amount_FC	{set;get;}
    public decimal Amount_TK	{set;get;}
    public string Remarks	{set;get;}
    public int User_Code	{set;get;}
    public DateTime tSysDate	{set;get;}
    public int  Edit_User	{set;get;}
    public DateTime Edit_Date	{set;get;}
    public DateTime eSysDate	{set;get;}
    public int Auth_User	{set;get;}
    public DateTime Auth_Date	{set;get;}
    public DateTime aSysDate	{set;get;}
    public string PassYN	{set;get;}
    public string Status { set; get; }
    }
}
