using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.BankGuarantee
{
   public class CounterBankGuarantee_Entity
    {
 public string  AD_Code{set;get;}	
 public string CBG_Type	{set;get;}
 public string CBG_No	{set;get;}
 public string Place_of_Issue	{set;get;}
 public DateTime Date_of_Issue	{set;get;}
 public DateTime Effective_Date	{set;get;}
 public string Place_of_Expiry	{set;get;}
 public DateTime Date_of_Expiry	{set;get;}
 public decimal Buffer_Period	{set;get;}
 public string Customer	{set;get;}
 public string Account_no	{set;get;}
 public string Importer_Name	{set;get;}
 public string Importer_addr	{set;get;}
 public string Applicant_Name	{set;get;}
 public string Applicant_Addr	{set;get;}
 public string Applicant_Phone	{set;get;}
 public string Applicant_FAX	{set;get;}
 public string Applicant_Swift	{set;get;}
 public string Applicant_Country	{set;get;}
 public string Bank_Name	{set;get;}
 public string Branch_name	{set;get;}
 public string Correspondent_Bank_Addr	{set;get;}
 public string Correspondent_Bank_Phone	{set;get;}
 public string Correspondent_Bank_FAX	{set;get;}
 public string Correspondent_Bank_Swift	{set;get;}
 public string Correspondent_Bank_Limit	{set;get;}
 public string Beneficiay_Name	{set;get;}
 public string Beneficiay_Addr	{set;get;}
 public string Conntract_Person	{set;get;}
 public string Beneficiay_Phone	{set;get;}
 public string Beneficiay_FAX	{set;get;}
 public string Beneficiay_email	{set;get;}
 public string Guarentee_Subject	{set;get;}
 public string Description_of_Trans{set;get;}
 public string Invoice	{set;get;}
 public string Wording_of_Guarentee	{set;get;}
 public decimal CG_Amount_TK	{set;get;}
 public decimal Margin_of_per	{set;get;}
 public decimal Margin_Amount	{set;get;}
 public decimal Commission_of_per	{set;get;}
 public decimal Commission_Amount	{set;get;}
 public decimal VAT_of_per	{set;get;}
 public decimal VAT_Amount	{set;get;}
 public string Branch_code	{set;get;}
 public int user_code { set; get; }
 public string status { set; get; }

       // Counter BG Details

      // CBG_No	varchar(16)	Unchecked
public string  curr_code{set;get;}
public decimal rate	{set;get;}
public decimal amount_fc{set;get;}
public decimal amount_tk{set;get;}
public decimal LCY_amount { set; get; }

public decimal Total_Amount { set; get; }


//Added by hira date:26.06.2018
 public DateTime edit_date { set; get; }
public int edit_user { set; get; }


public string Issu_Country_Code { set; get; }
public string Issu_Country_Name { set; get; }
public string Issu_Bank_Code { set; get; }
public string Issu_Bank_Name { set; get; }


    }
}
