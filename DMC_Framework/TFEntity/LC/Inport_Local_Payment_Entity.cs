using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Inport_Local_Payment_Entity
    {

public int  User_code	{set;get;}
public DateTime Opend_Date	{set;get;}
public string serial_No	{set;get;}
public string Branch_code	{set;get;}
public string lc_type_code	{set;get;}
public string LC_No	{set;get;}
public DateTime forwarding_date	{set;get;}
public string customer	{set;get;}
public string beneficiary	{set;get;}
public decimal FC_Rate	{set;get;}
public string curr_code	{set;get;}
public decimal Amount_Fc	{set;get;}
public decimal Amount	{set;get;}
public string Documents{set;get;}
public string Goods_description	{set;get;}
public DateTime arrival_date	{set;get;}
public string name_of_vessel	{set;get;}
public string challan_No	{set;get;}
public DateTime challan_Date	{set;get;}
public int Tenor	{set;get;}
 public string Remarks	{set;get;}
public string status	{set;get;}
public DateTime change_status_dt	{set;get;}
public string payment_mode	{set;get;}
public DateTime delivery_date	{set;get;}
public string CH_Batchno	{set;get;}
public string CH_BatchnoYN	{set;get;}
public string SD_Batchno	{set;get;}
public string SD_BatchnoYN	{set;get;}
public string EX_Batchno	{set;get;}
public string EX_BatchnoYN	{set;get;}
public string PM_Batchno	{set;get;}
public string PM_BatchnoYN	{set;get;}
public string LC_completedYN	{set;get;}
public string Forwarding_bank_addr	{set;get;}
public string Ref_of_forwarding_bank	{set;get;}
public string Payment_link_acno{set;get;}
public string margin_generatedYN	{set;get;}
public decimal margin_amount { set; get; }
public string toleranceYN{set;get;}
public string nostro_ac{set;get;}
public string DocumentNo { set; get; }


public string myear { set; get; }
public int florabankId { set; get; }
public DateTime mServerDate { set; get; }	
    }
}
