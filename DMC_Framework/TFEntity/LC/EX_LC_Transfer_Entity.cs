using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
    public class EX_LC_Transfer_Entity
    {
        public  string    sl_no	{set;get;}
        public DateTime tdate	{set;get;}
        public string  master_lc_no	{set;get;}
        public string curr_code	{set;get;}
        public decimal lc_amount_fc	{set;get;}
        public string customer	{set;get;}
        public string accountno	{set;get;}
        public string issuing_bank_address	{set;get;}
        public decimal Bc_selling_rate	{set;get;}
        public decimal transfer_val_fc	{set;get;}
        public string transfer_party	{set;get;}
        public int user_code	{set;get;}
        public string branch_code	{set;get;}
        public string remarks	{set;get;}
        public string CH_BatchNo	{set;get;}
        public string CH_BatchNoYN	{set;get;}
        public string status	{set;get;}
        public string OperationType	{set;get;}
        public string ag_sl_no	{set;get;}
        public string advice_no	{set;get;}
        public decimal commission	{set;get;}
        public string transfer_no	{set;get;}
        public string customer_type	{set;get;}
        public string transfer_cus	{set;get;}
        public string trn_master_lc	{set;get;}

        public DateTime shipment_date { set; get; }
        public DateTime expire_date { set; get; }


        #region Swift Added by Bristi 14May2018
        public string Doc_Credit_NO { get; set; }
        #endregion

        public string trn_Assign_Branch { set; get; }
        public string non_ad_YN { set; get; }
    }
}
