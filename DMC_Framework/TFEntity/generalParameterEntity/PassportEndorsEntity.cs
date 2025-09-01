using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.generalParameterEntity
{
    public class PassportEndorsEntity
    {
     public string   customer{set;get;}
     public string  accountno{set;get;}
     public DateTime tdate	{set;get;}
     public string pp_no{set;get;}
     public DateTime pp_issue_date{set;get;}
     public DateTime pp_expiry_date	{set;get;}
     public DateTime endors_startdate{set;get;}
     public DateTime endors_enddate{set;get;}
     public string curr_code{set;get;}
     public decimal amount_fc{set;get;}
     public decimal amount_tk{set;get;}
     public int user_code{set;get;}
     public string branch_code{set;get;}
     public string PassYN{set;get;}
     public int passUser{set;get;}
     public DateTime passDate{set;get;}
     public DateTime editUser{set;get;}
     public DateTime editDate{set;get;}
     public DateTime tsys_date { set; get; }
     public decimal fc_rate { set; get; }
    }
}
