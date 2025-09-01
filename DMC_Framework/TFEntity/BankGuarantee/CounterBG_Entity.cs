using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.BankGuarantee
{
   public class CounterBG_Entity
    {

       public string CG_No	{set;get;}
       public string actual_CG_No{set;get;}
       public string CG_type	{set;get;}
       public DateTime tdate	{set;get;}
       public DateTime issue_date	{set;get;}
       public string issuing_bank_code	{set;get;}
       public string borrower_name	{set;get;}
       public decimal fc_rate	{set;get;}
       public string  curr_code	{set;get;}
       public decimal amount_fc	{set;get;}
       public DateTime expiry_date	{set;get;}
       public int rating_grade_CG	{set;get;}
       public string rating_company_name{set;get;}
       public  int bb_rating_grade_CG{set;get;}
       public string issued_bank_BG_No	{set;get;}
       public decimal issued_bank_BG_amount	{set;get;}
       public string branch_code	{set;get;}
       public int user_code	{set;get;}
       public string status	{set;get;}
       public string passYN	{set;get;}
       public int auth_user	{set;get;}
       public DateTime auth_date	{set;get;}
       public int edit_user	{set;get;}
       public DateTime edit_date	{set;get;}
       public DateTime sys_date { set; get; }

    }
}
