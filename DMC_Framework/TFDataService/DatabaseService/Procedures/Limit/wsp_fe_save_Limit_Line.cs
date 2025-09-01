using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;
using TFDataService.Common;
using TFEntity;

namespace TFDataService.DatabaseService.Procedures.Limit
{
    public class wsp_fe_save_Limit_Line
    {
        CommonDataService cd = new CommonDataService();

        string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];

        public List<ReturnValue> Execute_Output(Dictionary<string, object> param)
        {
            List<ReturnValue> rvList = new List<ReturnValue>();
            string vMsg = "";
            string vCode = "";

            DataTable dt = Execute(param);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataColumn dc in dt.Columns)
                {
                    ReturnValue rv = new ReturnValue();

                    if (dc.ColumnName.toLower() == "vmsg_code")
                    {
                        rv.rKey = "@Vmsg_code";
                        rv.rValue = dt.Rows[0]["vmsg_code"].toString();
                    }
                    if (dc.ColumnName.toLower() == "vmsg")
                    {
                        rv.rKey = "@VMSG";
                        rv.rValue = dt.Rows[0]["VMSG"].toString();
                    }

                    rvList.Add(rv);
                }
            }





            return rvList;
        }

        public DataTable Execute(Dictionary<string, object> param)
        {


            string AccountNo = param["@AccountNo"].toString();
            string limit_IDs = param["@limit_IDs"].toString();
            string Module = param["@Module"].toString();
            DateTime tdate = param["@tdate"].toDateTime();
            int userCode = param["@userCode"].toInt32();
            int florabankId = param["@florabankId"].toInt32();
            string customer = param["@customer"].toString();
            string atype_code = param["@atype_code"].toString();
            string Trn_branch_code = param["@Trn_branch_code"].toString();
            string Vmsg_code = param["@Vmsg_code"].toString();
            string VMSG = param["@VMSG"].toString();



            DataTable dt = new DataTable();

            List<rvDt> rvList = new List<rvDt>();
            rvDt rv = new rvDt();


            int dbTrnOpen = 0;
            var db = DBCon.GetCon("ConStr");
            var dbTrn = DBCon.GetCon("ConStr");
            try
            {
                var mth = new StackTrace().GetFrame(1).GetMethod();
                var cls = mth.ReflectedType.Name;

                if (cls.toString() == "ReportWebService")
                {
                    db = DBCon.GetReportCon("ConStr");
                    dbTrn = DBCon.GetReportCon("ConStr");
                }
                else
                {
                    db = DBCon.GetCon("ConStr");
                    dbTrn = DBCon.GetCon("ConStr");
                }



                string sql = "";


                string acnolimitid = "",
                    limit_id = "",
                    Description = "",
                    Op_Type = "",
                    LcNo = "",
                    AmendmentOperation = "",
                    BgNo = "",
                    isTransferOK = "",
                    LimitCustomer = "",
                    ApplicantLimitId = "",
                    ApplicantCIF = "",
                    Newlimit_IDs = "",
                    Transfer_Op_Type = "";

                decimal Limit = 0,
                    margin = 0,
                    Stock_Value = 0,
                    DP_Stock = 0,
                    Other_Value = 0,
                    DP_other = 0,
                    DP = 0,
                    LimitCustomerAvailableLimit = 0,
                    TotalLimitAmount = 0;

                int AmendmentNumber = 0;
                DateTime tsysdate = DateTime.MinValue;

                List<customer_limit_table> customer_limit = new List<customer_limit_table>();


                #region check account regarding customer Added by Zaman at 15-03-2021
                string MainCustomer = "";
                sql = string.Format(@"select customer FROM wv_Funded_NonFunded_Account WHERE accountno='{0}'", AccountNo);
                MainCustomer = db.ExecuteScalar(sql).toString();

                if (MainCustomer != customer)
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }

                    rvList = new List<rvDt>();
                    rv.Vmsg_code = "0";
                    rv.VMSG = string.Format( @"This Account({0}) not belongs to the customer ({1}). Customer mismatch.  Operation Failed !!", AccountNo, customer);
                    rvList.Add(rv);
                    return rvList.ToDataTable();
                }

                #endregion






                sql = string.Format(@"select count(*) from wv_Funded_NonFunded_Account WHERE accountno='{0}'", AccountNo);
                int a1 = db.ExecuteScalar(sql).toInt32();
                if (a1 <= 0)
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }

                    rvList = new List<rvDt>();
                    rv.Vmsg_code = "-2";
                    rv.VMSG = string.Format(@"Invalid Account number ({0})", AccountNo);
                    rvList.Add(rv);
                    return rvList.ToDataTable();
                }


                if (Module == "LCAMEND")
                {
                    if (DatabaseType == "ORACLE")
                    {
                        sql = string.Format(@"SELECT ID,Data FROM fn_Split('{0}','$') --WHERE ID = 1", AccountNo);
                    }
                    else
                    {
                        sql = string.Format(@"SELECT ID,Data FROM dbo.fn_Split('{0}','$') --WHERE ID = 1", AccountNo);
                    }

                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr["ID"].toString() == "1")
                            {
                                LcNo = dr["Data"].toString();
                            }

                            if (dr["ID"].toString() == "2")
                            {
                                AmendmentNumber = dr["Data"].toInt32();
                            }
                        }
                    }

                    sql = string.Format(
                        @"SELECT dbo.ALLTRIM(OperationType) FROM fe_lc_open_cash_amendment 
                                WHERE lc_no = '{0}' AND amendment_number_O26E = {1}", LcNo, AmendmentNumber);

                    AmendmentOperation = db.ExecuteScalar(sql).toString();


                }


                if (Module == "BGAMEND")
                {
                    if (DatabaseType == "ORACLE")
                    {
                        sql = string.Format(@"SELECT ID,Data FROM fn_Split('{0}','$') --WHERE ID = 1", AccountNo);
                    }
                    else
                    {
                        sql = string.Format(@"SELECT ID,Data FROM dbo.fn_Split('{0}','$') --WHERE ID = 1", AccountNo);
                    }

                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr["ID"].toString() == "1")
                            {
                                BgNo = dr["Data"].toString();
                            }

                            if (dr["ID"].toString() == "2")
                            {
                                AmendmentNumber = dr["Data"].toInt32();
                            }
                        }
                    }

                    sql = string.Format(
                        @"SELECT dbo.ALLTRIM(OperationType) FROM FX_BG_Amendment WHERE BG_no = '{0}' AND AmendmentNo = {1}", BgNo, AmendmentNumber);
                    AmendmentOperation = db.ExecuteScalar(sql).toString();
                }

                if (Module == "BG")
                {
                    BgNo = AccountNo;
                }



                sql = string.Format(@"SELECT LimitCustomer, ApplicantLimitId, Customer FROM FE_bank_guarantee_issue_reg WHERE BG_no = '{0}'", BgNo);
                dt = db.GetDataTable(sql);
                if (dt != null && dt.Rows.Count > 0)
                {
                    LimitCustomer = dt.Rows[0]["LimitCustomer"].toString().Trim();
                    ApplicantLimitId = dt.Rows[0]["ApplicantLimitId"].toString().Trim();
                    ApplicantCIF = dt.Rows[0]["Customer"].toString().Trim();
                }

                Description = "From TF";
                margin = 0;
                Stock_Value = 0;
                DP_Stock = 0;
                Other_Value = 0;
                DP_other = 0;
                tsysdate = DateTime.Now;


                decimal limitBalance = 0;
                DateTime expire_date = DateTime.MinValue;
                string passYN = "";

                List<limitidsDT> limitids = new List<limitidsDT>();


                if (DatabaseType == "ORACLE")
                {
                    sql = string.Format(@"SELECT Col1 LimitId,Col2 Amount,0 isPorcessed,'' Op_Type FROM fn_InnerSplitString('{0}','~','#')", limit_IDs);
                }
                else
                {
                    sql = string.Format(@"SELECT Col1 LimitId,Col2 Amount,0 isPorcessed,'' Op_Type FROM dbo.fn_InnerSplitString('{0}','~','#')", limit_IDs);
                }

                limitids = db.GetDataTable(sql).ToConvetList<limitidsDT>();

                foreach (limitidsDT l in limitids)
                {
                    if (l.LimitId.Substring(l.LimitId.Length - 1).In("I", "D"))
                    {
                        l.Op_Type = l.LimitId.Substring(l.LimitId.Length - 1);
                        //string a = l.LimitId[l.LimitId.Length - 1]
                        l.LimitId = l.LimitId.TrimEnd(l.LimitId[l.LimitId.Length - 1]);
                    }
                    else
                    {
                        l.Op_Type = "C";
                    }

                }


                #region check limitid with customer and expire date Added by Zaman at 15-03-2021 at TBL

                string limit_Id_Cus_Check = "";
                int limit_Id_Cus_Check_IsOK = 1;

                foreach (limitidsDT l in limitids)
                {
                    limit_Id_Cus_Check = l.LimitId;

                    sql = string.Format(@"SELECT limit_id,expiry_date FROM loan_dp_limit_cust_line WHERE limit_id = '{0}' AND customer = '{1}'", limit_Id_Cus_Check, customer);
                    dt = db.GetDataTable(sql);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        //valid

                        DateTime limitExpireDate = dt.Rows[0]["expiry_date"].toDateTime();
                        if (limitExpireDate < tdate)
                        {
                            if (dbTrnOpen > 0)
                            {
                                dbTrn.RollBack();
                                dbTrnOpen = 0;
                            }

                            limit_Id_Cus_Check_IsOK = 0;
                            rvList = new List<rvDt>();
                            rv.Vmsg_code = "0";
                            rv.VMSG = string.Format(@"this limit ID ({0}) has been expired. Operation Failed !!!", limit_Id_Cus_Check);
                            rvList.Add(rv);
                            break;

                        }

                    }
                    else
                    {
                        if (dbTrnOpen > 0)
                        {
                            dbTrn.RollBack();
                            dbTrnOpen = 0;
                        }

                        limit_Id_Cus_Check_IsOK = 0;
                        rvList = new List<rvDt>();
                        rv.Vmsg_code = "0";
                        rv.VMSG = string.Format(@"this limit ID ({0}) not belongs to the customer({1}). Operation Failed !!!", limit_Id_Cus_Check,customer);
                        rvList.Add(rv);
                        break;

                    }
                }

                if (limit_Id_Cus_Check_IsOK != 1)
                {
                    return rvList.ToDataTable();
                }

                #endregion 


                if (limitids.Exists(t => t.Op_Type == "C"))
                {
                    sql = string.Format(@"SELECT * FROM loan_dp_limit_account_line WHERE accountno = '{0}'", AccountNo);
                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        rvList = new List<rvDt>();
                        rv.Vmsg_code = "-2";
                        rv.VMSG = string.Format(@"Limit Already Assigned");
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }
                    sql = string.Format(@"SELECT * FROM loan_dp_limit_acc_line_unauth WHERE accountno = '{0}'", AccountNo);
                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        rvList = new List<rvDt>();
                        rv.Vmsg_code = "-2";
                        rv.VMSG = string.Format(@"Limit Already Assigned but not authorized.");
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }

                }

                if (limitids.Exists(t => t.Op_Type.In("I", "D")))
                {
                    sql = string.Format(@"SELECT * FROM loan_dp_limit_account_line WHERE accountno = '{0}'", AccountNo);
                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count <= 0)
                    {
                        if (florabankId.In(4))
                        {
                            foreach (limitidsDT l in limitids)
                            {
                                l.Op_Type = "C";
                            }
                        }
                        else
                        {
                            rvList = new List<rvDt>();
                            rv.Vmsg_code = "-2";
                            rv.VMSG = string.Format(@"No limit information found to modify.");
                            rvList.Add(rv);
                            return rvList.ToDataTable();

                        }

                    }

                }





                string limit_Id_ValidityCheck = "";

                foreach (limitidsDT l in limitids)
                {
                    limit_Id_ValidityCheck = l.LimitId;

                    sql = string.Format(@"SELECT count(*) FROM loan_dp_limit_cust_line WHERE limit_id = '{0}'", limit_Id_ValidityCheck);
                    int a2 = db.ExecuteScalar(sql).toInt32();

                    if (a2 <= 0)
                    {
                        rvList = new List<rvDt>();
                        rv.Vmsg_code = "-2";
                        rv.VMSG = string.Format(@"Invalid Limit Id ({0})", limit_Id_ValidityCheck);
                        rvList.Add(rv);
                        break;
                        //return rvList.ToDataTable();
                    }

                    //l.isPorcessed = 1;
                }


                if (rv.Vmsg_code == "-2")
                {
                    return rvList.ToDataTable();
                }


                if (Module.In("BG", "BGAMEND") && ApplicantCIF != LimitCustomer)
                {
                    //TotalLimitAmount = limitids.Sum(t => t.Amount).toDecimal(2);
                    //TotalLimitAmount = limitids.Select(t => t.Amount).Sum().toDecimal(2);


                    foreach (limitidsDT l in limitids)
                    {
                        TotalLimitAmount += l.Amount.toDecimal(2);
                    }

                    if (TotalLimitAmount <= 0)
                    {
                        rvList = new List<rvDt>();
                        rv.Vmsg_code = "-2";
                        rv.VMSG = string.Format(
                            @"Total Limit Amount Should Same As Account Amount. Operation Failed !");
                        rvList.Add(rv);
                        return rvList.ToDataTable();

                    }

                }


                string LimitCheckMsg = "";
                int LimitCheckCode = 0;

                sql = "wsp_Chk_Cus_Limit_MultiLine";
                Dictionary<string,object> pDicInside = new Dictionary<string, object>();
                pDicInside.Add("@customerCode", customer);
                pDicInside.Add("@atype_code", atype_code);
                pDicInside.Add("@florabank_ID", florabankId);
                pDicInside.Add("@serverDate", tdate);
                pDicInside.Add("@limit_ids", limit_IDs);
                pDicInside.Add("@AccountNo", AccountNo);
                pDicInside.Add("@Module", Module);
                pDicInside.Add("@vMsg", "");
                pDicInside.Add("@vCode", "");

                dt = cd.GetDataTable(sql, pDicInside, "SeegmaHMS");

                if (dt != null && dt.Rows.Count > 0)
                {
                    LimitCheckMsg = dt.Rows[0]["vMsg"].toString();
                    LimitCheckCode = dt.Rows[0]["vCode"].toInt32();
                }


                if (LimitCheckCode > 0 || AmendmentOperation == "D")
                {

                    dbTrnOpen = 1;
                    dbTrn.BeginTransaction();


                    string FromLimitId_RevolvingYN = "", ToLimitId_RevolvingYN = "";

                    if (Module.In("BG", "BGAMEND"))
                    {
                        AmendmentOperation = AmendmentOperation.isNullOrEmpty() ? "" : AmendmentOperation;

                        if (AmendmentOperation != "D")
                        {
                            if (ApplicantCIF != LimitCustomer)
                            {

                                #region this feature will implement later for Auto limit swap and auto limit transfer
                                /*
                                List<limitidsDT> limitidsfortransfer = new List<limitidsDT>();
                                string FromLimitIdForTransfer = "",
                                    TransferMsgCode = "",
                                    TransferMsg = "",
                                    VLimitTrnId = "",
                                    SWAPMsgCode = "",
                                    SWAPMsg = "",
                                    SWAP_NO = "";
                                decimal FromLimitAmountForTransfer = 0;


                                foreach (limitidsDT l in limitids)
                                {
                                    limitidsDT r = new limitidsDT();
                                    r.LimitId = l.LimitId;
                                    r.Amount = l.Amount;
                                    r.isPorcessed = l.isPorcessed;
                                    r.Op_Type = l.Op_Type;
                                    limitidsfortransfer.Add(r);
                                }

                                if (LimitCustomer.isNullOrEmpty())
                                {
                                    if (dbTrnOpen > 0)
                                    {
                                        dbTrn.RollBack();
                                        dbTrnOpen = 0;
                                    }

                                    rvList = new List<rvDt>();
                                    rv.Vmsg_code = "-2";
                                    rv.VMSG = string.Format(@"Invalid Limit Customer. Operation Failed !");
                                    rvList.Add(rv);
                                    return rvList.ToDataTable();

                                }

                                if (ApplicantCIF.isNullOrEmpty())
                                {
                                    if (dbTrnOpen > 0)
                                    {
                                        dbTrn.RollBack();
                                        dbTrnOpen = 0;
                                    }

                                    rvList = new List<rvDt>();
                                    rv.Vmsg_code = "-2";
                                    rv.VMSG = string.Format(@"Invalid Applicant Customer. Operation Failed !");
                                    rvList.Add(rv);
                                    return rvList.ToDataTable();
                                }

                                string LimitCheckMsgForTransfer = "";
                                int LimitCheckCodeForTransfer = 0;

                                sql = "wsp_Chk_Cus_Limit_MultiLine";
                                Dictionary<string, object> pDic2 = new Dictionary<string, object>();
                                pDic2.Add("@customerCode", customer);
                                pDic2.Add("@atype_code", atype_code);
                                pDic2.Add("@florabank_ID", florabankId);
                                pDic2.Add("@serverDate", tdate);
                                pDic2.Add("@limit_ids", limit_IDs);
                                pDic2.Add("@AccountNo", AccountNo);
                                pDic2.Add("@Module", Module);
                                pDic2.Add("@vMsg", "");
                                pDic2.Add("@vCode", "");

                                dt = cd.GetDataTable_WithTrn(sql, pDic2, dbTrn);


                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    LimitCheckMsgForTransfer = dt.Rows[0]["vMsg"].toString();
                                    LimitCheckCodeForTransfer = dt.Rows[0]["vCode"].toInt32();
                                }


                                if (LimitCheckCodeForTransfer > 0)
                                {

                                    sql = string.Format(
                                        @"SELECT count(*) FROM loan_dp_limit_cust_line WHERE customer = '{0}' AND atype_code = '{1}'",
                                        ApplicantCIF, atype_code);

                                    int a2 = db.ExecuteScalar(sql).toInt32();

                                    if (a2 > 0)
                                    {
                                        Transfer_Op_Type = "T";
                                    }
                                    else
                                    {
                                        Transfer_Op_Type = "S";
                                    }


                                    if (Transfer_Op_Type == "S" && limitidsfortransfer.Count > 1)
                                    {
                                        if (dbTrnOpen > 0)
                                        {
                                            dbTrn.RollBack();
                                            dbTrnOpen = 0;
                                        }
                                        rvList = new List<rvDt>();
                                        rv.Vmsg_code = "-2";
                                        rv.VMSG = string.Format(@"SWAP operation does not support multiple limit line. Operation Failed !!");
                                        rvList.Add(rv);
                                        return rvList.ToDataTable();

                                    }


                                    if (Transfer_Op_Type == "T" && ApplicantLimitId.isNullOrEmpty())
                                    {
                                        if (dbTrnOpen > 0)
                                        {
                                            dbTrn.RollBack();
                                            dbTrnOpen = 0;
                                        }
                                        rvList = new List<rvDt>();
                                        rv.Vmsg_code = "-2";
                                        rv.VMSG = string.Format(@"Invalid Applicant Limit ID. Operation Failed !");
                                        rvList.Add(rv);
                                        return rvList.ToDataTable();
                                    }



                                    int VLimitSwapID = 0, VLimit_id_sl = 0;

                                    if (Transfer_Op_Type == "S")
                                    {
                                        FromLimitAmountForTransfer =  limitidsfortransfer.FirstOrDefault().Amount.toDecimal(2);
                                        FromLimitIdForTransfer = limitidsfortransfer.FirstOrDefault().LimitId.toString().Trim();

                                        sql = string.Format(@"SELECT count(Limit_id)  from loan_dp_limit_cust_line 
							where customer='{0}' and atype_code='{1}'", ApplicantCIF, atype_code);

                                        VLimit_id_sl = db.ExecuteScalar(sql).toInt32();

                                        ApplicantLimitId =
                                            ApplicantCIF.Trim() + atype_code.Trim() + (VLimit_id_sl + 1).toString().PadLeft(3, '0');


                                        customer_limit = new wsp_get_customer_limit_New()
                                            .Execute(LimitCustomer, atype_code, FromLimitIdForTransfer)
                                            .ToConvetList<customer_limit_table>();

                                        LimitCustomerAvailableLimit =
                                            customer_limit.FirstOrDefault().balance.toDecimal(2);

                                        //need start from 311
                                    }//344

                                    



                                }//422
                                else
                                {
                                    if (dbTrnOpen > 0)
                                    {
                                        dbTrn.RollBack();
                                        dbTrnOpen = 0;
                                    }
                                    rvList = new List<rvDt>();
                                    rv.Vmsg_code = "-2";
                                    rv.VMSG = string.Format(@"{0}", LimitCheckMsgForTransfer);
                                    rvList.Add(rv);
                                    return rvList.ToDataTable();
                                }

                                if (isTransferOK != "Y")
                                {
                                    if (dbTrnOpen > 0)
                                    {
                                        dbTrn.RollBack();
                                        dbTrnOpen = 0;
                                    }
                                    rvList = new List<rvDt>();
                                    rv.Vmsg_code = "-2";
                                    rv.VMSG = string.Format(@"{0}", LimitCheckMsgForTransfer);
                                    rvList.Add(rv);
                                    return rvList.ToDataTable();
                                }

                            */
                                #endregion this feature will implement later for Auto limit swap and auto limit transfer

                            }//437





                        }//439

                    }//442  IF @Module in ('BG','BGAMEND')

                    // end limit transfer 




                    if (Module.In("LC","LCAMEND","CBG","BG","BGAMEND"))
                    {

                        if (Module.In("BG", "BGAMEND") && ApplicantCIF != LimitCustomer)
                        {
                            #region this feature will implement later for Auto limit swap and auto limit transfer
                            /*
		SELECT @acnolimitid = @AccountNo + @ApplicantLimitId  
  

	--	SELECT * FROM Florabank_online.dbo.loan_dp_limit_acc_line_unauth

		--INSERT INTO florabank_online.dbo.loan_dp_limit_account_line  
		INSERT INTO Non_Fund_limit_acc_line (Trn_branch_code,accountno,acnolimitid,limit_id,tdate,Description,
											Limit,margin,Stock_Value,DP_Stock,Other_Value,DP_other,DP,user_code,
											appr_user_code,edituser_code,tsysdate,autho_sys_date,edit_date,passYN, Module)  
									SELECT @Trn_branch_code,@AccountNo,@acnolimitid,@ApplicantLimitId,@tdate,@Description,
									@TotalLimitAmount,@margin,@Stock_Value,@DP_Stock,@Other_Value,@DP_other,@TotalLimitAmount,@userCode,
									NULL,NULL,@tsysdate,NULL,NULL,'N',@Module 

                             */

                            #endregion
                        }//467 -- IF @Module = 'BG' AND @ApplicantCIF <> @LimitCustomer

                        else
                        {
                            foreach (limitidsDT l in limitids)
                            {
                                limit_id = l.LimitId;
                                Limit = l.Amount;
                                DP = l.Amount;

                                acnolimitid = AccountNo + limit_id;


                                sql = string.Format(
                                    @"INPUT INTO Non_Fund_limit_acc_line (Trn_branch_code,accountno,acnolimitid,limit_id,tdate,Description,
                    Limit,margin,Stock_Value,DP_Stock,Other_Value,DP_other,DP,user_code,
                    appr_user_code,edituser_code,autho_sys_date,edit_date,passYN, Module)  
        values ( '{0}','{1}','{2}','{3}','{4}','{5}',{6},{7},{8},{9},{10},  
            {11},{12},{13},NULL,NULL,NULL,NULL,'N','{14}' )", Trn_branch_code, AccountNo, acnolimitid, limit_id,
                                    tdate.toDateTime().ToString("dd-MMM-yyyy"), Description, Limit, margin, Stock_Value, DP_Stock, Other_Value,
                                    DP_other, DP, userCode, Module);

                                dbTrn.ExecuteNonQuery(sql);

                                l.isPorcessed = 1;
                            }//491 -- end  LC loop

                        }//492


                    }//495


                    if (Module.In("PAD", "LTR", "FDBP", "EDF", "PC", "Other_Loan", "FCB", "LDBP", "FBDISCOUNT"))
                    {

                        foreach (limitidsDT l in limitids)
                        {
                            limit_id = l.LimitId;
                            Limit = l.Amount;
                            DP = l.Amount;
                            Op_Type = l.Op_Type;

                            acnolimitid = AccountNo + limit_id;

                            sql = string.Format(
                                @"INPUT INTO loan_dp_limit_acc_line_unauth ( Trn_branch_code,accountno,acnolimitid,limit_id,tdate,Description,Limit,margin,Stock_Value,
DP_Stock,Other_Value,DP_other,DP,user_code,appid,op_type) 
    values ( '{0}','{1}','{2}','{3}','{4}','{5}',{6},{7},{8},{9},{10},  
     {11},{12},{13},'FX','{14}' )", Trn_branch_code, AccountNo, acnolimitid, limit_id, tdate.toDateTime().ToString("dd-MMM-yyyy"),
                                Description, Limit, margin, Stock_Value, DP_Stock, Other_Value,
                                DP_other, DP, userCode, Op_Type);

                            dbTrn.ExecuteNonQuery(sql);

                            l.isPorcessed = 1;

                        }//526 -- end PAD loop


                    }//528 --IF @Module = 'PAD'  



                    if (dbTrnOpen > 0)
                    {
                        dbTrn.CommitTransaction();
                        dbTrnOpen = 0;
                    }

                    rvList = new List<rvDt>();
                    rv.Vmsg_code = "1";
                    rv.VMSG = "Operation Successfull";
                    rvList.Add(rv);
                    return rvList.ToDataTable();




                }//550
                else
                {
                    rvList = new List<rvDt>();
                    rv.Vmsg_code = "-2";
                    rv.VMSG = string.Format(@"{0}", LimitCheckMsg);
                    rvList.Add(rv);
                    return rvList.ToDataTable();

                }//556



            }
            catch (Exception ex)
            {
                if (dbTrnOpen > 0)
                {
                    dbTrn.RollBack();
                    dbTrnOpen = 0;
                }

                rvList = new List<rvDt>();
                rv.Vmsg_code = "-1";
                rv.VMSG = ex.Message;
                rvList.Add(rv);

            }

            if (dbTrnOpen > 0)
            {
                dbTrn.CommitTransaction();
                dbTrnOpen = 0;
            }

            return rvList.ToDataTable();
        }



        private class customer_limit_table
        {
            public decimal customer_limit { get; set; }
            public DateTime expire_date { get; set; }
            public decimal balance { get; set; }
            public string passYN { get; set; }

            //DECLARE @customer_limit table (customer_limit NUMERIC(18,4),expire_date DATETIME,balance NUMERIC(18,4) ,passYN VARCHAR(1)) 
        }

        private class rvDt
        {
            public string Vmsg_code { get; set; }
            public string VMSG { get; set; }
        }


        private class limitidsDT
        {
            public string LimitId { get; set; }
            public decimal Amount { get; set; }
            public int isPorcessed { get; set; }
            public string Op_Type { get; set; }


            //DECLARE @limitids TABLE(LimitId VARCHAR(50),Amount DECIMAL(18,2),isPorcessed int,Op_Type VARCHAR(1))  
        }



    }



}
