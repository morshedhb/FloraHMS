using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
//using BR.Common.DataService;
using FBUtility;
using TFDataService;

namespace DB_Objects.SP.TRN
{
    /*

    This SP is incomplete......... last worked at 10-02-2022 for at the time of oracle conversion....


    */

    public class dwsp_TF_Transaction_Apply
    {
        public DataTable GetDt(FX_Data db, string branch_code, DateTime Server_Date, string batch_no, string LCTypeCode, string OperationType,
                                string LCReferenceNo, string BillAcNo, string Customer)
        {
            List<returnDt> rvDt_List = new List<returnDt>();
            List<Temporary_Transaction> Temporary_Transaction_List = new List<Temporary_Transaction>();

            try
            {
                DataTable dt = new DataTable();
                string sql = "";
                string databaseType = "DatabaseType".getSettingsValue();

                string tDate_Str = Server_Date.ToString("dd-MMM-yyyy");



                //start SP

                int bank_id = 0;


                sql = string.Format(@"select florabank_id from parameter_mstr");
                bank_id = db.getValue(sql).toInt32();



                //--- Add by Asma Akter Dt: 16Nov2021 Online Acknowledgement
                #region
                string HO_BranchCode = "";
                string HO_glCode = "";
                string HOBR = "";
                string Acknow_BrCode = "";
                string module_type = "";
                string AcknowledgeOptType = "";


                sql = $@"SELECT Pub_bank_id FROM parameter_online WHERE hobr='H'";
                HO_BranchCode = db.getValue(sql).toString();

                sql = $@"SELECT para_value FROM FX_Common_parameter 
                            WHERE para_group = 'Acknowledge_Trn' AND para_value='{OperationType}' AND status=1";
                AcknowledgeOptType = db.getValue(sql).toString();

                if (AcknowledgeOptType.isNullOrEmpty())
                {
                    AcknowledgeOptType = "NA";
                }

                sql = $@"SELECT * FROM Temporary_Transaction where batchno='{batch_no}' and Tdate = '{tDate_Str}' and trn_branch_code = '{branch_code}'";
                dt = db.getDt(sql);
                Temporary_Transaction_List = dt.ToConvetList<Temporary_Transaction>();
                if (Temporary_Transaction_List.Count <= 0)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"No Transaction records found to apply using batch({batch_no}) and TDate({tDate_Str}). Operation Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }



                //sql = $@"SELECT Branch_code FROM Temporary_Transaction 
                //         WHERE batchno='{batch_no}' and trn_branch_code='{branch_code}' and reference_no='{LCReferenceNo}' AND trn_branch_code<>Branch_code
                //         AND Branch_code='{HO_BranchCode}'";

                //Acknow_BrCode = db.getValue(sql).toString();

                Acknow_BrCode = Temporary_Transaction_List.FirstOrDefault(r => r.batchno == batch_no && r.trn_branch_code == branch_code
                                                                && r.Reference_No == LCReferenceNo && r.trn_branch_code != r.Branch_code).Branch_code;



                sql = $@"SELECT hobr FROM parameter_online WHERE Pub_bank_id= '{Acknow_BrCode}'";
                HOBR = db.getValue(sql).toString();

                if (AcknowledgeOptType == OperationType && HOBR == "H")
                {
                    //sql = $@"SELECT * FROM Temporary_Transaction 
                    //         WHERE batchno='{batch_no}' and trn_branch_code='{branch_code}' and reference_no='{LCReferenceNo}' 
                    //            AND trn_branch_code<>Branch_code";
                    //dt = db.getDt(sql);

                    if (Temporary_Transaction_List.Any(r => r.batchno == batch_no && r.trn_branch_code == branch_code && r.Reference_No == LCReferenceNo
                                                        && r.trn_branch_code != r.Branch_code))
                    {
                        //sql = $@"SELECT COUNT(1) FROM Temporary_Transaction
                        //WHERE batchno='{batch_no}' and trn_branch_code='{branch_code}' and reference_no='{LCReferenceNo}' AND dr_cr='DR'";
                        if (Temporary_Transaction_List.Count(r => r.batchno == batch_no && r.trn_branch_code == branch_code
                                         && r.Reference_No == LCReferenceNo && r.dr_cr == "DR") > 2)
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-3";
                            err.Transaction_Msg = $@"Multiple debit transaction are not allow. Transaction Failed to apply !!";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }
                        if (Temporary_Transaction_List.Count(r => r.batchno == batch_no && r.trn_branch_code == branch_code
                                         && r.Reference_No == LCReferenceNo && r.dr_cr == "CR") > 2)
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-3";
                            err.Transaction_Msg = $@"Multiple credit transaction are not allow. Transaction Failed to apply !!";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }
                    }
                }

                #endregion


                //  --- Add by Asma Akter dt: 05-12-2021 Markup part
                #region

                string pAtypeCode = "";
                string MarkupYN = "";
                string MarkupMandatory = "";
                string pModuel = "";
                string paraID_Discription = "";
                string pIslamicYN = "";
                int pIntCalCode = 0;

                sql = $@"SELECT module FROM wv_Funded_NonFunded_All WHERE ProductType='F' AND status='OPERATIVE' AND accountno='{BillAcNo}'";
                pModuel = db.getValue(sql).toString();

                if (pModuel == "PAD")
                {
                    pModuel = "PAD";
                }
                else if (pModuel == "LTR")
                {
                    pModuel = "LTR";
                }
                else if (pModuel == "Other Loans")
                {
                    pModuel = "SOD";
                }
                else if (pModuel.In("FDBP", "LDBP"))
                {
                    pModuel = "Purchase";
                }
                else if (pModuel == "EDF")
                {
                    pModuel = "EDF";
                }
                else if (pModuel == "PC")
                {
                    pModuel = "PC";
                }


                sql = $@"SELECT para_id FROM FX_Common_parameter WHERE para_group='Markup' AND Para_AppType='{pModuel}' ";
                paraID_Discription = db.getValue(sql).toString();

                sql = $@"	SELECT para_value FROM FX_Common_parameter WHERE para_id='{paraID_Discription}'";
                MarkupMandatory = db.getValue(sql).toString();

                sql = $@"SELECT b.atype_code from Temporary_Transaction a, cus_ac_1 b       
	                        where a.accountno=b.accountno AND a.batchno='{batch_no}' AND a.tdate='{tDate_Str}' AND a.accountno='{BillAcNo}'";
                pAtypeCode = db.getValue(sql).toString();

                if (databaseType == "SQL")
                {
                    sql = $@"SELECT LoanMarkupYN,islamicYN,Int_cal_code 
	                        FROM florabank_online.dbo.interest_rate WHERE islamicYN='Y' AND atype_code='{pAtypeCode}'";
                }
                else
                {
                    sql = $@"SELECT LoanMarkupYN,islamicYN,Int_cal_code 
	                        FROM florabank_online.interest_rate WHERE islamicYN='Y' AND atype_code='{pAtypeCode}'";
                }

                dt = db.getDt(sql);

                if (dt.hasRow())
                {
                    MarkupYN = dt.Rows[0]["LoanMarkupYN"].toString();
                    pIslamicYN = dt.Rows[0]["islamicYN"].toString();
                    pIntCalCode = dt.Rows[0]["Int_cal_code"].toInt32();
                }
                else
                {
                    MarkupYN = "N";
                    pIslamicYN = "N";
                }


                if (MarkupMandatory == "Y")
                {
                    if (MarkupYN == "Y" && OperationType == "O")
                    {
                        //SELECT TOP 1 1 FROM Temporary_Transaction WHERE batchno=@batch_no AND trn_code = '07' AND Reference_No = @LCReferenceNo
                        //AND Tdate = @Server_Date AND bill_no = @BillAcNo AND Module = 'LN' AND dr_cr='DR' AND Operation_Type='O'

                        if (Temporary_Transaction_List.Any(r => r.batchno == batch_no && r.trn_code == "07" && r.Reference_No == LCReferenceNo
                                     && r.Tdate == Server_Date && r.bill_no == BillAcNo && r.Module == "LN" && r.dr_cr == "DR" && r.Operation_Type == "O"))
                        {
                            // valid
                        }
                        else
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-3";
                            err.Transaction_Msg = $@"Markup value is not found. Markup is mandatory for disbursement. Transaction Failed to apply !!";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();


                        }
                    }
                }


                if (pModuel != "PAD")
                {
                    if (pIntCalCode.In(43, 44))
                    {
                        //SELECT TOP 1 1 FROM Temporary_Transaction WHERE batchno=@batch_no AND trn_code = '07' AND Reference_No = @LCReferenceNo
                        //AND Tdate = @Server_Date AND bill_no = @BillAcNo AND Module = 'LN' AND dr_cr='DR' AND Operation_Type='O'
                        if (Temporary_Transaction_List.Any(r => r.batchno == batch_no && r.trn_code == "07" && r.Reference_No == LCReferenceNo
                                    && r.Tdate == Server_Date && r.bill_no == BillAcNo && r.Module == "LN" && r.dr_cr == "DR" && r.Operation_Type == "O"))
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-3";
                            err.Transaction_Msg = $@"Markup value is not found. Markup is mandatory for disbursement.";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();
                        }
                    }
                }




                #endregion



                DateTime trnDate = DateTime.MinValue;
                trnDate = Temporary_Transaction_List.FirstOrDefault(r => r.batchno == batch_no && r.trn_branch_code == branch_code && r.Reference_No == LCReferenceNo).Tdate;

                if (trnDate != Server_Date)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Date mismatch, please cancel this transaction.";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();
                }

                string timeH = "", timeM = "", timeHM = "";
                int RecCount = 0;

                if (bank_id.In(2, 3))
                {
                    sql = string.Format(@"select count(*) from fe_lc_import_export_trn 
       where tdate='{0}' and sub_module_code in('30','35') and operation_type='O' and reference_no='{1}'
       and bill_no='{2}' and pass_yn='N'", Server_Date.ToString("dd-MMM-yyyy"), LCReferenceNo, BillAcNo);

                    RecCount = db.getValue(sql).toInt32();
                }

                if (RecCount > 0)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"ease authorize PAD opening voucher!!!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }

                string Tmpac_Module = "", ac_Module = "", accountDPLN = "";

                sql = string.Format(@"select a.Module TempModule,b.module AcModule,a.accountno accountNo from Temporary_Transaction a, cus_ac_1 b       
	where a.accountno=b.accountno AND a.Module<>b.module
	AND a.batchno='{0}' AND a.tdate='{1}' ", batch_no, Server_Date.ToString("dd-MMM-yyyy"));

                dt = db.getDt(sql);

                if (dt != null && dt.Rows.Count > 0)
                {
                    Tmpac_Module = dt.Rows[0]["TempModule"].toString().Trim();
                    ac_Module = dt.Rows[0]["AcModule"].toString().Trim();
                    accountDPLN = dt.Rows[0]["accountNo"].toString().Trim();
                }

                if (Tmpac_Module != ac_Module)
                {
                    return getRvDt("-3", string.Format(@"Module Mismatch of account no ({0})", accountDPLN), "");
                }


                string app_id = "", msg = "";

                if (bank_id.In(5, 6) && OperationType.In("O", "PMF", "OOBR") && LCTypeCode.In("30", "35", "50", "55"))
                {
                    if (databaseType == "ORACLE")
                    {
                        sql = "exec Florabank_online.sp_scheduletime_comp 'FX00000001',''";
                    }
                    else
                    {
                        sql = "Florabank_online.dbo.sp_scheduletime_comp 'FX00000001',''";
                    }

                    msg = db.getValue(sql).toString();

                    if (msg == "NO")
                    {
                        sql = string.Format(@"DEl INTO from Temporary_Transaction 
                                where batchno='{0}' and trn_branch_code='{1}' and tdate='{2}'", batch_no, branch_code, Server_Date.ToString("dd-MMM-yyyy"));
                        db.executeNonQuery(sql);

                        sql = string.Format(@"DEl INTO from fe_lc_batchno_tracking where batchno='{0}' and tdate='{1}'",
                            batch_no, Server_Date.ToString("dd-MMM-yyyy"));
                        db.executeNonQuery(sql);

                        return getRvDt("-3", string.Format(@"Transaction time is over !!!"), "");
                    }
                }

                //--Check Transaction Branch Open or Close

                //-- - Add by Asma Akter dt: 31 - 01 - 2022
                #region 

                string AllowTrn_CloseBr = "";
                sql = $@"SELECT dbo.ALLTRIM(para_value) FROM FX_Common_parameter WHERE para_id='CloseBranch_Trn_FromCentre_AllowYN'";
                AllowTrn_CloseBr = db.getValue(sql).toString();

                if (AllowTrn_CloseBr == "N")
                {
                    string dayend_BranchCode = "";
                    string trndayend_BranchCode = "";
                    string dayend_yn = "";
                    string trndayend_yn = "";
                    string TraceGL_BranchCode = "";
                    string dayend_BrCode_Own = "";
                    string dayend_yn_Own = "";
                    string msg_BrCode = "";
                    int TrnUserCode = 0;
                    string TrnUserBranchCode = "";
                    string TrnUserDayend_yn = "";


                    sql = $@"select dayend_yn from DAYEND_DATE where branch_code='{branch_code}' and dayend_dt='{tDate_Str}'";
                    dayend_yn_Own = db.getValue(sql).toString();

                    if (dayend_yn_Own == "YES")
                    {
                        msg_BrCode = branch_code;

                        //    DELETE from Temporary_Transaction where batchno = @batch_no and trn_branch_code = @branch_code and tdate = @Server_Date
                        sql = $@"DEL INTO Temporary_Transaction where batchno = '{batch_no}' and trn_branch_code = '{branch_code}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);

                        //DELETE from fe_lc_batchno_tracking where batchno = @batch_no and tdate = @Server_Date
                        sql = $@"DEL INTO fe_lc_batchno_tracking where batchno = '{batch_no}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);

                        return getRvDt("-3", $@"This {msg_BrCode} branch already closed.", "");
                    }

                    //select @dayend_BranchCode=branch_code,@trndayend_BranchCode=trn_branch_code,@TrnUserCode=user_code
                    //from Temporary_Transaction where batchno=@batch_no and branch_code<>trn_branch_code and tdate=@Server_Date  

                    var t_temp_trn = Temporary_Transaction_List.FirstOrDefault(r => r.batchno == batch_no && r.Branch_code != r.trn_branch_code && r.Tdate == Server_Date);

                    dayend_BranchCode = t_temp_trn.Branch_code;
                    trndayend_BranchCode = t_temp_trn.trn_branch_code;
                    TrnUserCode = t_temp_trn.user_code;


                    sql = $@"SELECT branch_code FROM user_login WHERE user_code={TrnUserCode}";
                    TrnUserBranchCode = db.getValue(sql).toString();

                    //Modify Asma Akter 220820  ---

                    sql = $@"SELECT dayend_yn from DAYEND_DATE where branch_code='{dayend_BranchCode}' and dayend_dt='{tDate_Str}'";
                    dayend_yn = db.getValue(sql).toString();

                    if (dayend_yn == "YES")
                    {
                        msg_BrCode = dayend_BranchCode;
                        sql = $@"DEL INTO Temporary_Transaction where batchno = '{batch_no}' and trn_branch_code = '{branch_code}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);
                        sql = $@"DEL INTO fe_lc_batchno_tracking where batchno = '{batch_no}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);

                        return getRvDt("-3", $@"This {msg_BrCode} branch already closed.", "");

                    }

                    sql = $@"SELECT dayend_yn from DAYEND_DATE where branch_code='{trndayend_BranchCode}' and dayend_dt='{tDate_Str}'";
                    trndayend_yn = db.getValue(sql).toString();
                    if (trndayend_yn == "YES")
                    {
                        msg_BrCode = trndayend_BranchCode;
                        sql = $@"DEL INTO Temporary_Transaction where batchno = '{batch_no}' and trn_branch_code = '{branch_code}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);
                        sql = $@"DEL INTO fe_lc_batchno_tracking where batchno = '{batch_no}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);

                        return getRvDt("-3", $@"This {msg_BrCode} branch already closed.", "");
                    }


                    sql = $@"SELECT dayend_yn from DAYEND_DATE where branch_code='{TrnUserBranchCode}' and dayend_dt='{tDate_Str}'";
                    TrnUserDayend_yn = db.getValue(sql).toString();
                    if (TrnUserDayend_yn == "YES")
                    {
                        msg_BrCode = TrnUserDayend_yn;
                        sql = $@"DEL INTO Temporary_Transaction where batchno = '{batch_no}' and trn_branch_code = '{branch_code}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);
                        sql = $@"DEL INTO fe_lc_batchno_tracking where batchno = '{batch_no}' and tdate = '{tDate_Str}'";
                        db.executeNonQuery(sql);

                        return getRvDt("-3", $@"This {msg_BrCode} branch already closed.", "");
                    }

                }



                #endregion



                string account_close = "", ststus_close = "";

                sql = string.Format(@"select a.accountno, b.status from Temporary_Transaction a, cus_ac_1 b       
	                                    where a.accountno=b.accountno and a.branch_code='{0}' and a.batchno='{1}' 
	                                    and a.dr_cr='DR' and a.module='LN' and status != 'OPERATIVE'", branch_code, batch_no);
                dt = db.getDt(sql);

                if (dt != null && dt.Rows.Count > 0)
                {
                    account_close = dt.Rows[0]["accountno"].toString().Trim();
                    ststus_close = dt.Rows[0]["status"].toString().Trim();

                    if (ststus_close != "OPERATIVE")
                    {
                        return getRvDt("-3", string.Format(@"This account no. {0} is already closed.", account_close), "");
                    }
                }


                //-- Added by Asma Akter on 25-Apr-2021 take margin amount

                decimal LC_MarginAmt = 0;
                decimal OldLC_MarginAmt = 0;
                decimal inc_MarginAmt = 0;
                decimal dec_MarginAmt = 0;

                // SELECT @LC_MarginAmt=ISNULL(amount_tk,0) FROM #temptrntrtietrn WHERE Reference_No=@LCReferenceNo and batchno=@batch_no and tdate=@Server_Date AND Charge_Code='001' AND Operation_Type='O'

                LC_MarginAmt = Temporary_Transaction_List.FirstOrDefault(r => r.Reference_No == LCReferenceNo && r.batchno == batch_no
                                                                            && r.Tdate == Server_Date && r.Charge_Code == "001"
                                                                            && r.Operation_Type == "O").amount_tk.toDecimal(2);

                // commented by zaman at 10-02-2022 sql = $@"SELECT amount_tk FROM fe_import_export_trn_yearly WHERE Reference_No='{LCReferenceNo}' AND Charge_Code='001' AND Operation_Type='O'";
                sql = $@"SELECT sum(amount_tk) FROM fe_import_export_trn_yearly WHERE Reference_No='{LCReferenceNo}' AND Charge_Code='001' AND Operation_Type='O'";
                OldLC_MarginAmt = db.getValue(sql).toDecimal(2);

                LC_MarginAmt = LC_MarginAmt + OldLC_MarginAmt;

                inc_MarginAmt = Temporary_Transaction_List.FirstOrDefault(r => r.Reference_No == LCReferenceNo && r.batchno == batch_no
                                                                            && r.Tdate == Server_Date && r.Charge_Code == "001"
                                                                            && r.Operation_Type == "IM").amount_tk.toDecimal(2);

                dec_MarginAmt = Temporary_Transaction_List.FirstOrDefault(r => r.Reference_No == LCReferenceNo && r.batchno == batch_no
                                                                            && r.Tdate == Server_Date && r.Charge_Code == "001"
                                                                            && r.Operation_Type == "DM").amount_tk.toDecimal(2);


                string ReferenceNo = "";

                if (LCTypeCode == "93")
                {
                    sql = string.Format(@"select * from fe_Inward_Remittance WHERE IRM_No='{0}' AND branch_code='{1}'",
                        BillAcNo, branch_code);
                    dt = db.getDt(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["payment_type"].toString().Trim() == "LC")
                        {
                            ReferenceNo = dt.Rows[0]["control_No"].toString().Trim();
                        }
                        else
                        {
                            ReferenceNo = dt.Rows[0]["IRM_No"].toString().Trim();
                        }
                    }

                    Temporary_Transaction_List.Where(r => r.batchno == batch_no && r.Tdate == Server_Date).ToList().ForEach(c => c.Reference_No = ReferenceNo);

                }



                string LocalCurrency = "";

                sql = string.Format(@"select curr_code from parameter_mstr");
                LocalCurrency = db.getValue(sql).toString().Trim();

                if (string.IsNullOrWhiteSpace(LocalCurrency))
                {
                    LocalCurrency = "TK";
                }


                foreach (Temporary_Transaction a in Temporary_Transaction_List)
                {
                    if (a.Module.In("DP", "LN") && a.dr_cr == "DR")
                    {
                        if (databaseType == "SQL")
                        {
                            sql = $@"select florabank_online.dbo.CusDrawableBal('{a.accountno}','{a.Module}')";
                        }
                        else
                        {
                            sql = $@"select florabank_online.CusDrawableBal('{a.accountno}','{a.Module}') from dual";
                        }

                        decimal drawableAmt = db.getValue(sql).toDecimal(4);
                        decimal dRate = 0;

                        if (a.curr_code == LocalCurrency)
                        {
                            //dRate = 1;
                            a.DrawableBalance = drawableAmt.toDecimal(2);
                        }
                        else
                        {
                            a.DrawableBalance = (drawableAmt * a.fcrate).toDecimal(4);
                        }

                        if (a.amount_tk > a.DrawableBalance)
                        {
                            return getRvDt("-3", $@"Transaction balance({a.amount_tk}) is grater than available balance({a.DrawableBalance}) of Account({a.accountno})", "");
                        }
                    }

                    if (a.Module.In("LN") && a.dr_cr == "CR")
                    {
                        if (databaseType == "SQL")
                        {
                            sql = $@"select florabank_online.dbo.loan_outstanding('{a.Module}','{a.accountno}','{tDate_Str}')";
                        }
                        else
                        {
                            sql = $@"select florabank_online.loan_outstanding('{a.Module}','{a.accountno}','{tDate_Str}')";
                        }

                        decimal balanceAmt = db.getValue(sql).toDecimal(4);
                        decimal dRate = 0;

                        if (a.curr_code == LocalCurrency)
                        {
                            //dRate = 1;
                            balanceAmt = balanceAmt.toDecimal(2);
                        }
                        else
                        {
                            balanceAmt = (balanceAmt * a.fcrate).toDecimal(4);
                        }

                        if ((a.amount_tk + balanceAmt) > 0)
                        {
                            return getRvDt("-3", $@"Transaction balance({a.amount_tk}) is grater than offset amount({balanceAmt}) of Loan Account({a.accountno})", "");
                        }

                    }

                }


                if (bank_id.In(2, 3, 4, 10))
                {
                    sql = string.Format(
                        @"select distinct a.traceno, a.accountno, a.GLAccountName, a.bank_code, a.cibt_trn_code, a.advice_no, a.orgin_respon, a.orgin_date, a.fc_bank_code 
  from Temporary_Transaction a inner join glhead b on  a.accountno=b.accountno and rtrim(ltrim(b.tgroup))='BRANCHES ACCOUNTS'      
  where (dbo.tf_len(ltrim(rtrim(a.bank_code)))=0 or a.bank_code is NULL or dbo.tf_len(ltrim(rtrim(a.cibt_trn_code)))=0 
  or a.cibt_trn_code is NULL or dbo.tf_len(ltrim(rtrim(a.orgin_respon)))=0) or a.orgin_respon is NULL 
  or a.advice_no is NULL or dbo.tf_len(ltrim(rtrim(a.advice_no)))=0 or a.orgin_date is NULL or (a.Charge_Code in('022') 
  and (a.fc_bank_code is NULL or dbo.tf_len(ltrim(rtrim(a.fc_bank_code)))=0))
AND a.trn_branch_code = '{0}' AND a.batchno = '{1}' AND a.Tdate = '{2}'",
                        branch_code, batch_no, Server_Date.ToString("dd-MMM-yyyy"), LocalCurrency);


                    dt = db.getDt(sql);

                    if (dt.hasRow())
                    {
                        string tempMsg =
                            string.Format(@"Branches Account Transaction without Inter Branch Transaction information is found ({0}) Account Name: {1}",
                                dt.Rows[0]["accountno"].toString().Trim(), dt.Rows[0]["GLAccountName"].toString().Trim());

                        return getRvDt("-4", tempMsg, "");
                    }


                    sql = string.Format(
                        @"select distinct a.traceno, a.accountno, a.GLAccountName, a.bank_code, a.cibt_trn_code, a.advice_no, a.orgin_respon, a.orgin_date, a.fc_bank_code 
  from Temporary_Transaction a      
  where (dbo.tf_len(ltrim(rtrim(bank_code)))>0 or dbo.tf_len(ltrim(rtrim(cibt_trn_code)))>0 or dbo.tf_len(ltrim(rtrim(orgin_respon)))>0) 
  AND ( advice_no is NULL or dbo.tf_len(ltrim(rtrim(advice_no)))=0 OR orgin_date is NULL or ( Charge_Code in('022') and (fc_bank_code is NULL or dbo.tf_len(ltrim(rtrim(fc_bank_code)))=0)) )
AND a.trn_branch_code = '{0}' AND a.batchno = '{1}' AND a.Tdate = '{2}'",
                        branch_code, batch_no, Server_Date.ToString("dd-MMM-yyyy"), LocalCurrency);

                    dt = db.getDt(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string tempMsg =
                            string.Format(@"Improper Inter Branch Transaction information found ({0}) Account Name: {1}",
                                dt.Rows[0]["accountno"].toString().Trim(), dt.Rows[0]["GLAccountName"].toString().Trim());

                        return getRvDt("-4", tempMsg, "");

                    }

                }



                string all_AcNos = string.Join(",", Temporary_Transaction_List.Select(x => string.Format("'{0}'", x.accountno)));
                List<tempgladjustment> tempgladjustment_List = new List<tempgladjustment>();

                sql = $@"select * from v_parameter_gl_adjusting where accountno IN ({all_AcNos})";
                dt = db.getDt(sql);

                if (dt.hasRow())
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        string adj_acno = dr["accountno"].toString();
                        string adj_drcr = dr["adjust_drcr"].toString();

                        var a_List = Temporary_Transaction_List.Where(r => r.accountno == adj_acno).ToList();
                        if (a_List.Count > 0)
                        {
                            tempgladjustment adj_t = new tempgladjustment();
                            adj_t.cusacclcno = (a_List[0].customer + a_List[0].accountno + a_List[0].Reference_No).toString();
                            adj_t.Branch_code = a_List[0].Branch_code;
                            adj_t.traceno = a_List[0].traceno;
                            adj_t.accountno = a_List[0].accountno;
                            adj_t.GLAccountName = a_List[0].GLAccountName;
                            adj_t.customer = a_List[0].customer;
                            adj_t.Reference_No = a_List[0].Reference_No;
                            var b = a_List.AsEnumerable().Where(y => y.dr_cr != adj_drcr).ToList();

                            adj_t.amount_tk = a_List.AsEnumerable().Where(y => y.dr_cr != adj_drcr)
                                                .Sum(x => x.amount_tk.toDecimal(2)).toDecimal(4);

                            //this Block is incomplete

                            //adj_t.amount_tk = a.dr_cr != drs[0]["adjust_drcr"].toString() ? a.amount_tk : 0;
                            //adj_t.adjust_amt = a.dr_cr == drs[0]["adjust_drcr"].toString() ? a.amount_tk : 0;
                            //adj_t.adjust_traceno = a.dr_cr == drs[0]["adjust_drcr"].toString() ? a.traceno : 0;
                        }
                    }




                    //foreach (Temporary_Transaction a in Temporary_Transaction_List)
                    //{
                    //    DataRow[] drs = dt.Select($@"accountno = '{a.accountno}'");
                    //    if(drs.Length > 0)
                    //    {
                    //        tempgladjustment adj_t = new tempgladjustment();

                    //        adj_t.cusacclcno = (a.customer + a.accountno + a.Reference_No).toString();
                    //        adj_t.Branch_code = a.Branch_code;
                    //        adj_t.traceno = a.traceno;
                    //        adj_t.accountno = a.accountno;
                    //        adj_t.GLAccountName = a.GLAccountName;
                    //        adj_t.customer = a.customer;
                    //        adj_t.Reference_No = a.Reference_No;
                    //        adj_t.amount_tk = a.dr_cr != drs[0]["adjust_drcr"].toString() ? a.amount_tk : 0;
                    //        adj_t.adjust_amt = a.dr_cr == drs[0]["adjust_drcr"].toString() ? a.amount_tk : 0;
                    //        adj_t.adjust_traceno = a.dr_cr == drs[0]["adjust_drcr"].toString() ? a.traceno : 0;


                    //    }
                    //}

                }




                /*

  select distinct (rtrim(a.customer)+rtrim(a.accountno)+rtrim(a.Reference_No)) cusacclcno, 
                a.Branch_code, 
                min(a.traceno) traceno, 
  a.accountno, 
                a.GLAccountName, a.customer, a.Reference_No, 
                sum(case when dr_cr<>adjust_drcr then a.amount_tk else 0 end) amount_tk, 

  sum(case when dr_cr=adjust_drcr then a.amount_tk else 0 end) adjust_amt, 
                max(case when dr_cr=adjust_drcr then a.traceno else 0 end) adjust_traceno, 
  sum(case when dr_cr<>adjust_drcr then a.Amount_fc else 0 end) Amount_fc, 
                sum(case when dr_cr=adjust_drcr then a.Amount_fc else 0 end) adjust_amt_fc, 
  a.curr_code, avg(a.fcrate) fcrate into #tempgladjustment      
  from #temptrntrtietrn a inner join v_parameter_gl_adjusting b on a.accountno = b.accountno      
  where a.Charge_Code not in('BL')       
  group by (rtrim(a.customer)+rtrim(a.accountno)+rtrim(a.Reference_No)), a.accountno, a.curr_code, a.customer, a.Reference_No, a.Branch_code, a.GLAccountName      



                */



            }
            catch (Exception ex)
            {
                throw ex;
            }




            return rvDt_List.ToDataTable();

        }

        private DataTable getRvDt(string Transaction_Status, string Transaction_Msg, string batchno)
        {
            List<returnDt> rvDt_List = new List<returnDt>();
            returnDt err = new returnDt();
            err.Transaction_Status = Transaction_Status;
            err.Transaction_Msg = Transaction_Msg;
            err.batchno = batchno;
            rvDt_List.Add(err);
            return rvDt_List.ToDataTable();

        }

        class returnDt
        {
            public string Transaction_Status { get; set; } = "";
            public string Transaction_Msg { get; set; } = "";
            public string batchno { get; set; } = "";

        }

        class Temporary_Transaction
        {
            public Int64 traceno { get; set; }
            public string Branch_code { get; set; }
            public string customer { get; set; }
            public int user_code { get; set; }
            public string Module { get; set; }
            public string Sub_Module_Code { get; set; }
            public string Operation_Type { get; set; }
            public string accountno { get; set; }
            public string Reference_No { get; set; }
            public DateTime Tdate { get; set; }
            public DateTime refdate { get; set; }
            public string trn_code { get; set; }
            public string dr_cr { get; set; }
            public decimal amount_tk { get; set; }
            public string curr_code { get; set; }
            public decimal Amount_fc { get; set; }
            public decimal fcrate { get; set; }
            public string pass_yn { get; set; }
            public string remark { get; set; }
            public string batchno { get; set; }
            public int pass_user_id { get; set; }
            public string bank_code { get; set; }
            public string cibt_trn_code { get; set; }
            public string advice_no { get; set; }
            public string dd_no { get; set; }
            public string orgin_respon { get; set; }
            public string orgin_date { get; set; }
            public string fc_bank_code { get; set; }
            public string zone_code { get; set; }
            public string Charge_Code { get; set; }
            public string Cheque_no { get; set; }
            public DateTime cheque_date { get; set; }
            public decimal Adjust_traceno { get; set; }
            public DateTime Instrument_dt { get; set; }
            public string bill_no { get; set; }
            public int edit_user_code { get; set; }
            public string GLAccountName { get; set; }
            public string rectified_batchno { get; set; }
            public string trn_branch_code { get; set; }
            public string autotrn_yn { get; set; }
            public string onlineYN { get; set; }
            public string base_curr { get; set; }
            public string reconciledYN { get; set; }
            public string Action_Type { get; set; }
            public decimal DrawableBalance { get; set; } = 0;



        }

        class tempgladjustment
        {
            public string cusacclcno { get; set; }
            public string Branch_code { get; set; }
            public Int64 traceno { get; set; }
            public string accountno { get; set; }
            public string GLAccountName { get; set; }
            public string customer { get; set; }
            public string Reference_No { get; set; }
            public decimal amount_tk { get; set; }
            public decimal adjust_amt { get; set; }
            public Int64 adjust_traceno { get; set; }
            public decimal Amount_fc { get; set; }
            public decimal adjust_amt_fc { get; set; }
            public string curr_code { get; set; }
            public decimal fcrate { get; set; }
        }


    }

}
