using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Rectification_Voucher_Entity
    {
            public decimal  traceno{set;get;}
            public decimal Rectification_Traceno{set;get;}
            public string Branch_code{set;get;}
            public string customer{set;get;}
            public int user_code{set;get;}
            public string Module	{set;get;}
            public string Sub_Module_Code{set;get;}
            public string Operation_Type{set;get;}
            public string accountno	{set;get;}
            public string Reference_No	{set;get;}
            public DateTime Tdate	{set;get;}
            public DateTime refdate	{set;get;}
            public string trn_code	{set;get;}
            public string dr_cr	{set;get;}
            public decimal amount_tk	{set;get;}
            public string curr_code{set;get;}
            public decimal Amount_fc{set;get;}
            public decimal fcrate{set;get;}
            public string pass_yn	{set;get;}
            public string remark{set;get;}
            public string batchno{set;get;}
            public int pass_user_id	{set;get;}
            public string bank_code	{set;get;}
            public string cibt_trn_code	{set;get;}
            public string advice_no	{set;get;}
            public string dd_no	{set;get;}
            public string orgin_respon{set;get;}
            public DateTime orgin_date	{set;get;}
            public string fc_bank_code{set;get;}
            public string zone_code	{set;get;}
            public string Charge_Code	{set;get;}
            public string Cheque_no	{set;get;}
            public DateTime cheque_date	{set;get;}
            public decimal Adjust_traceno{set;get;}
            public DateTime Instrument_dt{set;get;}
            public string bill_no{set;get;}
            public int edit_user_code{set;get;}
            public string GLAccountName	{set;get;}
            public string rectified_batchno{set;get;}
            public string trn_branch_code{set;get;}
            public string autotrn_yn{set;get;}
            public string onlineYN	{set;get;}
            public string base_curr	{set;get;}
            public string reconciledYN { set; get; }
            public string mBr_Code { set; get; }
    }
}
