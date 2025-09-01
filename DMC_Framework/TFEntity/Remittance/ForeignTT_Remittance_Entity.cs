using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.Remittance
{
   public class ForeignTT_Remittance_Entity
    {
      // RowId	bigint	Unchecked
public DateTime tdate	{set;get;}
public string accountno	{set;get;}
public string branch_code	{set;get;}
public string ad_code	{set;get;}
public string atype_code{set;get;}
public string tt_type{set;get;}
public string Senders_reference	{set;get;}
public string Time_Ind	{set;get;}
public string Time_Ind_13C{set;get;}
public string Time_Ind_13C_1{set;get;}
public string Time_Ind_13C_2{set;get;}
public string Bank_Oper_Code{set;get;}
public string Instruction_Code{set;get;}
public string Instruction_Code_23E	{set;get;}
public string Transa_type_code{set;get;}
public DateTime Value_Date_32A	{set;get;}
public string Currency_32A{set;get;}
public decimal Amount_32A{set;get;}
public string currency_33b{set;get;}
public decimal Inst_Amount_33b	{set;get;}
public decimal Exchange_Rate{set;get;}
public string Ord_Customer{set;get;}
public string Account_50a{set;get;}
public string Ident_code_50a{set;get;}
public string party_Ident_50a{set;get;}
public string Name_Address_50a{set;get;}
public string Sending_Institution{set;get;}
public string Sending_Insti_51A	{set;get;}
public string Sending_Insti_51A_1{set;get;}
public string Ordering_Inst	{set;get;}
public string party_Iden_52A{set;get;}
public string Ident_code_52A{set;get;}
public string Name_Address_52A{set;get;}
public string Senders_Correspondent{set;get;}
public string party_Ident_53a{set;get;}
public string ident_code_53a{set;get;}
public string Name_Address_53a	{set;get;}
public string Rceivers_Correspondent{set;get;}
public string Party_Ident_54a{set;get;}
public string Ident_Code_54a{set;get;}
public string Name_Address_54a{set;get;}
public string Third_Reim_Inst{set;get;}
public string Party_Ident_55a{set;get;}
public string Ident_Code_55a{set;get;}
public string Name_Address_55a{set;get;}
public string Intermediary_Inst	{set;get;}
public string Party_Ident_56a{set;get;}
public string Ident_Code_56a{set;get;}
public string Name_Address_56a{set;get;}
public string Account_With_Inst{set;get;}
public string Party_Ident_57a{set;get;}
public string Ident_Code_57a{set;get;}
public string Name_Address_57a{set;get;}
public string Beneficiary_Customer{set;get;}
public string Party_Ident_59a{set;get;}
public string Ident_Code_59a{set;get;}
public string Name_Address_59a	{set;get;}
public string Remittance_Inf{set;get;}
public string Details_Of_Charges{set;get;}
public string Details_Of_Char_71A{set;get;}
public string Senders_Charges{set;get;}
public string Senders_Char_71F	{set;get;}
public decimal Senders_Cha_Amount_71F{set;get;}
public string Receivers_Charges{set;get;}
public string Receivers_Cha_71G{set;get;}
public string Receivers_Cha_71G_1{set;get;}
public string Sender_to_rec_Inf{set;get;}
public string Regulatory_Reporting{set;get;}
public decimal entry_user{set;get;}
public DateTime entry_date{set;get;}
public decimal edit_user{set;get;}
public DateTime edit_date{set;get;}
public string Auth_YN{set;get;}
public DateTime Auth_date{set;get;}
public decimal Auth_user_code { set; get; }

public string Customer{ set; get; }
public string Cus_Account{ set; get; }
public decimal Rate_32A { set; get; }
public string location_53a{ set; get; }
public string location_54a{ set; get; }
public string location_55a{ set; get; }
public string location_57a { set; get; }
public string Party_Account_59a { set; get; }

       //Score
public decimal Ord_CusName_50a_Score { set; get; }
public decimal Ord_CusAdd_50a_Score { set; get; }
public decimal Reciv_CorrName_54a_Score { set; get; }
public decimal Reciv_CorrAdd_54a_Score { set; get; }
public decimal Beni_CusName_59a_Score { set; get; }
public decimal Beni_CusAdd_59a_Score { set; get; }
public decimal SenderToRecInf_72_Score { set; get; }

public decimal Score_Ref_Id_50a { set; get; }
public decimal Score_Ref_Id_54a { set; get; }
public decimal Score_Ref_Id_59a { set; get; }
public decimal Score_Ref_Id_72 { set; get; }


public decimal SenderToRecInfAdd_72_Score { set; get; }

public decimal Score_Total_50a { set; get; }
public decimal Score_Total_54a { set; get; }
public decimal Score_Total_59a { set; get; }
public decimal Score_Total_72 { set; get; }


    }
}
