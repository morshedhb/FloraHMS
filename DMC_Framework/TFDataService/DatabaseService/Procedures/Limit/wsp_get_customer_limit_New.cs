using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;

namespace TFDataService.DatabaseService.Procedures.Limit
{
    public class wsp_get_customer_limit_New
    {
        //private string childLimitIdstring = "";



        public DataTable Execute(string Vcustomerno, string Vatype_code, string Vlimit_ID)
        {
            DataTable dt = new DataTable();

            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("@Vcustomerno", Vcustomerno);
            param.Add("@Vatype_code", Vatype_code);
            param.Add("@Vlimit_ID", Vlimit_ID);

            dt = Execute(param);

            return dt;
        }

        public DataTable Execute(Dictionary<string, object> param)
        {


            string Vcustomerno = param["@Vcustomerno"].toString();
            string Vatype_code = param["@Vatype_code"].toString();
            string Vlimit_ID = param["@Vlimit_ID"].toString();


            DataTable rvDt = new DataTable();
            List<rvLimitEntity> rvLimit = new List<rvLimitEntity>();
            //rvDt.Columns.Add("customer_limit", typeof(decimal));
            //rvDt.Columns.Add("expire_date", typeof(DateTime));
            //rvDt.Columns.Add("balance", typeof(decimal));
            //rvDt.Columns.Add("passYN", typeof(string));


            DataTable dt = new DataTable();

            var db = DBCon.GetCon("ConStr");

            try
            {
                var mth = new StackTrace().GetFrame(1).GetMethod();
                var cls = mth.ReflectedType.Name;

                if (cls.toString() == "ReportWebService")
                {
                    db = DBCon.GetReportCon("ConStr");
                }
                else
                {
                    db = DBCon.GetCon("ConStr");
                }


                string sql = "";


                string main_product_code = "", Main_Limit_ID = "", outputOption = "", CustomerNo = "";

                //SELECT @CustomerNo = Data FROM dbo.fn_Split(@Vcustomerno,'$') WHERE ID = 1
                //SELECT @outputOption = Data FROM dbo.fn_Split(@Vcustomerno,'$') WHERE ID = 2
                //SELECT @outputOption = ISNULL(@outputOption,'1')	-- 1 = limitInfo , 2 = LimitReport

                CustomerNo = Vcustomerno.Split('$').Length > 0 ? Vcustomerno.Split('$')[0] : "";
                outputOption = Vcustomerno.Split('$').Length > 1 ? Vcustomerno.Split('$')[1] : "1";
                if (string.IsNullOrWhiteSpace(outputOption))
                {
                    outputOption = "1";
                }


                Vcustomerno = CustomerNo;

                /*
                 * 	SELECT @main_product_code=main_atype_code,@Main_Limit_ID=main_limit_id from florabank_online.dbo.loan_dp_limit_cust_line 
	WHERE atype_code = @Vatype_code and customer = @Vcustomerno and limit_id = @Vlimit_ID  and  status<>'CLOSED'

                 */
                sql = string.Format(
                    @"SELECT main_atype_code,main_limit_id from loan_dp_limit_cust_line 
	WHERE atype_code = '{0}' and customer = '{1}' and limit_id = '{2}'  and  status<>'CLOSED'", Vatype_code,
                    Vcustomerno, Vlimit_ID);

                dt = db.GetDataTable(sql);

                if (dt != null && dt.Rows.Count > 0)
                {
                    main_product_code = dt.Rows[0]["main_atype_code"].toString();
                    Main_Limit_ID = dt.Rows[0]["main_limit_id"].toString();
                }




                DataTable cust_limit_line = new DataTable();
                cust_limit_line.Columns.Add("Customer", typeof(string));
                cust_limit_line.Columns.Add("CustomerName", typeof(string));
                cust_limit_line.Columns.Add("LimitId", typeof(string));
                cust_limit_line.Columns.Add("RefLimitId", typeof(string));
                cust_limit_line.Columns.Add("MainLimitId", typeof(string));
                cust_limit_line.Columns.Add("AtypeCode", typeof(string));
                cust_limit_line.Columns.Add("RefAtypeCode", typeof(string));
                cust_limit_line.Columns.Add("MainAtypeCode", typeof(string));
                cust_limit_line.Columns.Add("CustomerLimit", typeof(decimal));
                cust_limit_line.Columns.Add("FundedYN", typeof(string));
                cust_limit_line.Columns.Add("RevolvingYN", typeof(string));
                cust_limit_line.Columns.Add("Expire_Date", typeof(DateTime));
                cust_limit_line.Columns.Add("extra_expire_days", typeof(Int32));
                cust_limit_line.Columns.Add("PassYN", typeof(string));
                cust_limit_line.Columns.Add("AccountUseAmt", typeof(decimal));
                cust_limit_line.Columns.Add("SwapIn", typeof(decimal));
                cust_limit_line.Columns.Add("SwapOut", typeof(decimal));
                cust_limit_line.Columns.Add("TransferIn", typeof(decimal));
                cust_limit_line.Columns.Add("TransferOut", typeof(decimal));
                cust_limit_line.Columns.Add("BalanceFlat", typeof(decimal));
                cust_limit_line.Columns.Add("ModifiedCustomerLimit", typeof(decimal));
                cust_limit_line.Columns.Add("LogicalBalance", typeof(decimal));
                cust_limit_line.Columns.Add("BalnaceFinal", typeof(decimal));
                cust_limit_line.Columns.Add("isProcessed", typeof(decimal));
                cust_limit_line.Columns.Add("Remarks", typeof(string));



                //INSERT INTO @cust_limit_line(Customer,LimitId,RefLimitId,MainLimitId,AtypeCode,RefAtypeCode,MainAtypeCode,CustomerLimit,FundedYN,
                //RevolvingYN,Expire_Date,extra_expire_days,PassYN,isProcessed)

                sql = string.Format(
                    @"select customer,limit_id,NULL RefLimitId,main_limit_id,atype_code,ref_atype_code,main_atype_code,customer_limit,fund_type,
                            revolvingYN,expiry_date,extra_expiry_days,passYN,0 isProcessed
	                from  loan_dp_limit_cust_line 
	                where customer='{0}' and passYN='Y' AND  main_atype_code='{1}' 
                    and main_limit_id='{2}'  and  status<>'CLOSED'

                    and atype_code not in (SELECT ExceptionAtypeCode FROM FX_InnerLimitCalException WHERE AtypeCode = '{3}')", Vcustomerno, main_product_code, Main_Limit_ID, Vatype_code);

                dt = db.GetDataTable(sql);

                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = cust_limit_line.NewRow();

                    newRow["Customer"] = dr["customer"].toString();
                    newRow["LimitId"] = dr["limit_id"].toString();
                    newRow["RefLimitId"] = "";
                    newRow["MainLimitId"] = dr["main_limit_id"].toString();
                    newRow["AtypeCode"] = dr["atype_code"].toString();
                    newRow["RefAtypeCode"] = dr["ref_atype_code"].toString();
                    newRow["MainAtypeCode"] = dr["main_atype_code"].toString();
                    newRow["CustomerLimit"] = dr["customer_limit"].toDecimal(2);
                    newRow["FundedYN"] = dr["fund_type"].toString();
                    newRow["RevolvingYN"] = dr["revolvingYN"].toString();
                    newRow["Expire_Date"] = dr["expiry_date"].toDateTime();
                    newRow["extra_expire_days"] = dr["extra_expiry_days"].toInt32();
                    newRow["PassYN"] = dr["passYN"].toString();
                    newRow["isProcessed"] = dr["isProcessed"].toInt32();

                    cust_limit_line.Rows.Add(newRow);
                }




                //sql = string.Format(@"SELECT ExceptionAtypeCode FROM FX_InnerLimitCalException WHERE AtypeCode = '{0}'", Vatype_code);
                //dt = db.GetDataTable(sql);


                #region for considering DAD

                if (cust_limit_line.Rows.Count > 0)
                {

                    string ConsiderDAD = "";
                    decimal DadAccountBal = 0;

                    sql = string.Format(
                        @"SELECT para_value FROM FX_Common_parameter WHERE para_id = 'ConsiderDadAccountWhileCalculateLimit_YN' AND status = 1");

                    ConsiderDAD = db.ExecuteScalar(sql).toString();

                    if (string.IsNullOrWhiteSpace(ConsiderDAD))
                    {
                        ConsiderDAD = "N";
                    }

                    //DECLARE @dad_atype_codes TABLE(atype_code VARCHAR(10))
                    DataTable dad_atype_codes = new DataTable();
                    dad_atype_codes.Columns.Add("atype_code", typeof(string));
                    string dad_atype_codesString = "";

                    if (ConsiderDAD == "Y")
                    {
                        sql = string.Format(
                            @"SELECT para_value FROM FX_Common_parameter WHERE para_group = 'DAD_ATYPE_LIMIT' AND status = 1");
                        dt = db.GetDataTable(sql);
                        foreach (DataRow dataRow in dt.Rows)
                        {
                            if (string.IsNullOrWhiteSpace(dad_atype_codesString))
                            {
                                dad_atype_codesString = string.Format(@"'{0}'", dataRow["para_value"].toString().Trim());
                            }
                            else
                            {
                                dad_atype_codesString += string.Format(@",'{0}'", dataRow["para_value"].toString().Trim());
                            }

                            DataRow newNew = dad_atype_codes.NewRow();
                            newNew["atype_code"] = dataRow["para_value"].toString();
                            dad_atype_codes.Rows.Add(newNew);
                        }

                        sql = string.Format(@"SELECT SUM(dbo.FBNUMNVL(Bal_tk,0)) FROM cus_ac_1 
							WHERE customer = '{0}' 
							AND atype_code IN ({1})
							AND status = 'OPERATIVE'
							AND curr_code NOT IN ('BDT','TK')", Vcustomerno, dad_atype_codesString);

                        DadAccountBal = db.ExecuteScalar(sql).toDecimal(2);

                    }


                    if (DadAccountBal > 0)
                    {
                        /*
                         * 			UPDATE @cust_limit_line SET CustomerLimit = (CustomerLimit + @DadAccountBal), 
                                            Remarks = 'Customer Limit ('+ CONVERT(VARCHAR(50),CustomerLimit) + '). Consider DAD Account Balance (' + CONVERT(VARCHAR(50),@DadAccountBal) + ')' 
                --WHERE LimitId = @Vlimit_ID
                WHERE AtypeCode IN (SELECT lc_type_code FROM dbo.lc_type_code WHERE CashYN = 'B' AND MODULE = 'LC')

                         */

                        sql = string.Format(@"SELECT lc_type_code FROM lc_type_code WHERE CashYN = 'B' AND MODULE = 'LC'");
                        dt = db.GetDataTable(sql);

                        foreach (DataRow dataRow in dt.Rows)
                        {
                            string lctypeCode = dataRow["lc_type_code"].toString().Trim();
                            foreach (DataRow row in cust_limit_line.Rows)
                            {
                                if (row["AtypeCode"].toString().Trim() == lctypeCode)
                                {
                                    string remarks =
                                        string.Format(@"Customer Limit ({0}). Consider DAD Account Balance ({1})",
                                            row["CustomerLimit"].toString(), DadAccountBal);

                                    row["CustomerLimit"] = (row["CustomerLimit"].toDecimal(2) + DadAccountBal).toDecimal(2);
                                    row["Remarks"] = remarks;
                                }
                            }
                        }

                    }

                }

                #endregion  for considering DAD








                DataTable cust_limit_line_Copy = cust_limit_line.Copy();


                string LimitId = "";
                string RevolvingYN = "";
                string FundedYN = "";
                string AtypeCode = "";
                string Customer = "";
                string RefAtypeCode = "";
                string MainAtypeCode = "";
                string RefLimitId = "";

                decimal AccountUseAmt = 0;
                decimal FundedAccountUseAmt = 0;
                decimal LcUseAmt = 0;
                decimal BgUseAmt = 0;
                decimal TransferInAmt = 0;
                decimal TransferInAmt_Auth = 0;
                decimal TransferInAmt_UnAuth = 0;
                decimal TransferOutAmt = 0;
                decimal TransferOutAmt_Auth = 0;
                decimal TransferOutAmt_UnAuth = 0;
                decimal SwapInAmt = 0;
                decimal SwapOutAmt = 0;
                decimal BalanceFlat = 0;
                decimal CustomerLimit = 0;


                foreach (DataRow dr in cust_limit_line.Rows)
                {
                    LimitId = dr["LimitId"].toString().Trim();
                    RevolvingYN = dr["RevolvingYN"].toString().Trim();
                    FundedYN = dr["FundedYN"].toString().Trim();
                    AtypeCode = dr["AtypeCode"].toString().Trim();
                    Customer = dr["Customer"].toString().Trim();
                    CustomerLimit = dr["CustomerLimit"].toDecimal(2);
                    RefAtypeCode = dr["RefAtypeCode"].toString().Trim();
                    MainAtypeCode = dr["MainAtypeCode"].toString().Trim();

                    FundedAccountUseAmt = 0; LcUseAmt = 0; BgUseAmt = 0; TransferInAmt = 0; TransferOutAmt = 0;
                    SwapInAmt = 0; SwapOutAmt = 0; BalanceFlat = 0;


                    RefLimitId =
                        cust_limit_line_Copy.Select(string.Format(@"AtypeCode = '{0}' and MainAtypeCode = '{1}'",
                            RefAtypeCode, MainAtypeCode))[0]["LimitId"].toString();

                    dr["RefLimitId"] = RefLimitId;

                    if (FundedYN == "F")
                    {
                        if (RevolvingYN == "Y")
                        {
                            FundedAccountUseAmt = 0;
                            sql = string.Format(@"select dbo.FBNUMNVL(sum(dbo.fn_get_baltk(a.accountno,'{0}')),0) FundedAccountUseAmt  
                                        FROM loan_dp_limit_account_line a, loan_dp_limit_cust_line b, cus_ac_1 c
                                        WHERE a.limit_id = b.limit_id AND a.accountno = c.accountno
                                        AND a.limit_id = '{0}'
                                        AND b.Status <> 'CLOSED'
                                            AND a.Limit > 0", LimitId);

                            FundedAccountUseAmt = db.ExecuteScalar(sql).toDecimal(2);
                        }
                        else
                        {
                            sql = string.Format(@"select dbo.FBNUMNVL(sum(abs(a.limit)),0) FundedAccountUseAmt 
                                        FROM loan_dp_limit_account_line a, loan_dp_limit_cust_line b, cus_ac_1 c
                                        WHERE a.limit_id = b.limit_id AND a.accountno = c.accountno
                                        AND a.limit_id = '{0}'
                                        AND b.Status <> 'CLOSED'
                                            AND a.Limit > 0", LimitId);

                            FundedAccountUseAmt = db.ExecuteScalar(sql).toDecimal(2);
                        }
                    }
                    else
                    {
                        //For LC only
                        sql = string.Format(@"SELECT dbo.FBNUMNVL(SUM(dbo.fn_fe_get_outstanding(c.lc_no,'{0}')),0)
			                                FROM loan_dp_limit_account_line a, loan_dp_limit_cust_line b,
			                                fe_lc_open_cash c,fe_lc_open_Cash_detail cd
			                                WHERE a.limit_id = b.limit_id AND a.accountno = c.lc_no AND c.lc_no = cd.lc_no
			                                AND a.limit_id = '{1}'
			                                AND b.Status <> 'CLOSED'
			                                AND c.status <> 'CLOSE'
			                                AND cd.lclimit_usedYN = 'Y'
			                                AND c.PassYN = 'Y'
			                                AND a.Limit > 0", RevolvingYN, LimitId);
                        LcUseAmt = db.ExecuteScalar(sql).toDecimal(2);


                        //for BG

                        sql = string.Format(
                            @"SELECT dbo.FBNUMNVL(SUM(dbo.fn_fe_get_BG_outstanding(a.accountno,'{0}','{1}')),0)
                            FROM
                            Non_Fund_limit_acc_line a,
                            loan_dp_limit_cust_line b,
                            FE_bank_guarantee_issue_reg c
			
                            WHERE a.limit_id = b.limit_id AND a.accountno = c.BG_no
                            AND a.limit_id = '{1}'
                            AND b.Status <> 'CLOSED'
                            AND c.status <> 'CLOSED'
                            AND a.Limit > 0", RevolvingYN, LimitId);

                        BgUseAmt = db.ExecuteScalar(sql).toDecimal(2);
                    }



                    AccountUseAmt = FundedAccountUseAmt + LcUseAmt + BgUseAmt;

                    dr["AccountUseAmt"] = AccountUseAmt;


                    sql = string.Format(
                        @"SELECT dbo.FBNUMNVL(SUM(TransferAmount),0) FROM loan_dp_limit_cus_transfer WHERE ToLimitID = '{0}'", LimitId);

                    TransferInAmt_Auth = db.ExecuteScalar(sql).toDecimal(2);

                    sql = string.Format(
                        @"SELECT dbo.FBNUMNVL(SUM(a.TransferAmount),0) FROM loan_dp_limit_cus_transfer_log a,FX_Limit_Transfer b 
		                        WHERE a.LimitTransferID = b.LimitTransferId  
		                        AND a.ToLimitID = '{0}'
		                        AND b.Op_Type != 'RT'", LimitId);

                    TransferInAmt_UnAuth = db.ExecuteScalar(sql).toDecimal(2);

                    TransferInAmt = TransferInAmt_Auth + TransferInAmt_UnAuth;

                    dr["TransferIn"] = TransferInAmt;



                    //Transfer Out

                    sql = string.Format(
                        @"SELECT dbo.FBNUMNVL(SUM(TransferAmount),0) FROM loan_dp_limit_cus_transfer WHERE FromLimitID = '{0}'", LimitId);

                    TransferOutAmt_Auth = db.ExecuteScalar(sql).toDecimal(2);

                    sql = string.Format(
                        @"SELECT dbo.FBNUMNVL(SUM(a.TransferAmount),0) FROM loan_dp_limit_cus_transfer_log a,FX_Limit_Transfer b 
		                        WHERE a.LimitTransferID = b.LimitTransferId  
		                        AND a.FromLimitID = '{0}'
		                        AND b.Op_Type != 'RT'", LimitId);

                    TransferOutAmt_UnAuth = db.ExecuteScalar(sql).toDecimal(2);

                    TransferOutAmt = TransferOutAmt_Auth + TransferOutAmt_UnAuth;

                    dr["TransferOut"] = TransferOutAmt;




                    sql = string.Format(
                        @"SELECT dbo.FBNUMNVL(SUM(TransferAmount),0) FROM LimitSwapToNonLimitProduct WHERE ToCustomer = '{0}' AND ToProduct = '{1}'", Customer, AtypeCode);

                    SwapInAmt = db.ExecuteScalar(sql).toDecimal(2);

                    dr["SwapIn"] = SwapInAmt;


                    sql = string.Format(
                        @"SELECT dbo.FBNUMNVL(SUM(TransferAmount),0) FROM LimitSwapToNonLimitProduct WHERE FromLimitID = '{0}' AND PassYN = 'N'",
                        LimitId);

                    SwapOutAmt = db.ExecuteScalar(sql).toDecimal(2);

                    dr["SwapOut"] = SwapOutAmt;

                    BalanceFlat = CustomerLimit - AccountUseAmt - TransferOutAmt - SwapOutAmt + TransferInAmt + SwapInAmt;

                    dr["BalanceFlat"] = BalanceFlat;


                } // End loop here all reference limit ID is filled up









                DataTable childlimitids = new DataTable();
                childlimitids.Columns.Add("LimitId", typeof(string));
                childlimitids.Columns.Add("AtypeCode", typeof(string));

                decimal ModifiedCustomerLimit = 0, SumOfSwapTrnsfer = 0, SumOfAccountUse = 0;

                foreach (DataRow dr in cust_limit_line.Rows)
                {
                    childlimitids.Rows.Clear();

                    LimitId = dr["LimitId"].toString();
                    AtypeCode = dr["AtypeCode"].toString();

                    List<ChildLimitIDs> childList = getChildLimitId(cust_limit_line, LimitId);

                    foreach (ChildLimitIDs c in childList)
                    {
                        DataRow r = childlimitids.NewRow();
                        r["LimitId"] = c.LimitId;
                        r["AtypeCode"] = c.AtypeCode;
                        childlimitids.Rows.Add(r);
                    }

                    SumOfSwapTrnsfer = getTotalSwapTransfer(cust_limit_line, childlimitids);

                    ModifiedCustomerLimit = dr["CustomerLimit"].toDecimal(2) + SumOfSwapTrnsfer;
                    dr["ModifiedCustomerLimit"] = ModifiedCustomerLimit;

                    SumOfAccountUse = getTotalAccountUse(cust_limit_line, childlimitids);

                    dr["LogicalBalance"] = ModifiedCustomerLimit - SumOfAccountUse;


                } // End 2nd loop






                decimal LogicalBalance = 0, RefLimitIdLogicalBalance = 0, BalnaceFinal = 0;
                string MyRefLimitId = "";

                foreach (DataRow dr in cust_limit_line.Rows)
                {

                    LimitId = dr["LimitId"].toString();
                    MyRefLimitId = dr["RefLimitId"].toString();
                    LogicalBalance = dr["LogicalBalance"].toDecimal(2);

                    DataRow[] drs = cust_limit_line.Select(string.Format(@"LimitId = '{0}'", MyRefLimitId));
                    if (drs.Length > 0)
                    {
                        RefLimitIdLogicalBalance = drs[0]["LogicalBalance"].toDecimal(2);
                    }


                    if (LogicalBalance < RefLimitIdLogicalBalance)
                    {
                        BalnaceFinal = LogicalBalance;
                    }
                    else
                    {
                        BalnaceFinal = RefLimitIdLogicalBalance;
                    }

                    if (BalnaceFinal < 0)
                    {
                        BalnaceFinal = 0;
                    }

                    dr["BalnaceFinal"] = BalnaceFinal;

                }// End 3rd loop



                decimal BalanceFinal = 0, RefLimitIdBalanceFinal = 0;


                foreach (DataRow dr in cust_limit_line.Rows)
                {
                    LimitId = dr["LimitId"].toString();
                    MyRefLimitId = dr["RefLimitId"].toString();
                    BalanceFinal = dr["BalnaceFinal"].toDecimal(2);


                    DataRow[] drs = cust_limit_line.Select(string.Format(@"LimitId = '{0}'", MyRefLimitId));
                    if (drs.Length > 0)
                    {
                        RefLimitIdBalanceFinal = drs[0]["BalnaceFinal"].toDecimal(2);
                    }

                    if (BalanceFinal > RefLimitIdBalanceFinal)
                    {
                        dr["BalnaceFinal"] = RefLimitIdBalanceFinal;
                    }

                }// end 4th loop

                string CustomerName = "";
                sql = string.Format(@"SELECT sub_head_name FROM gl_sub_head_mstr WHERE customer = '{0}'", Vcustomerno);
                CustomerName = db.ExecuteScalar(sql).toString().Trim();

                foreach (DataRow dr in cust_limit_line.Rows)
                {
                    dr["CustomerName"] = CustomerName;
                }


                string OverLimitDateAllowYN = "";

                sql = string.Format(@"SELECT OverLimitDateAllowYN FROM interest_rate WHERE atype_code = '{0}'", Vatype_code);

                OverLimitDateAllowYN = db.ExecuteScalar(sql).toString().Trim();

                if (string.IsNullOrWhiteSpace(OverLimitDateAllowYN))
                {
                    OverLimitDateAllowYN = "N";
                }

                if (OverLimitDateAllowYN != "Y")
                {
                    OverLimitDateAllowYN = "N";
                }



                if (outputOption == "1" || string.IsNullOrWhiteSpace(outputOption) || outputOption == "")
                {
                    if (cust_limit_line.Rows.Count > 0)
                    {
                        if (OverLimitDateAllowYN == "Y")
                        {
                            foreach (DataRow dr in cust_limit_line.Rows)
                            {
                                string limitID = dr["LimitId"].toString();
                                if (limitID == Vlimit_ID)
                                {
                                    rvLimitEntity rv = new rvLimitEntity();

                                    rv.customer_limit = dr["CustomerLimit"].toDecimal(2);
                                    rv.expire_date = "31-Dec-2050".toDateTime();
                                    rv.balance = dr["BalnaceFinal"].toDecimal(2);
                                    rv.passYN = dr["PassYN"].toString();

                                    rvLimit.Add(rv);
                                }
                            }
                        }
                        else
                        {
                            foreach (DataRow dr in cust_limit_line.Rows)
                            {
                                string limitID = dr["LimitId"].toString();
                                if (limitID == Vlimit_ID)
                                {
                                    int extra_expire_days = dr["extra_expire_days"].toInt32();
                                    DateTime drValue = dr["Expire_Date"].toDateTime();
                                    DateTime LimitExpireDate = drValue.AddDays(extra_expire_days);

                                    rvLimitEntity rv = new rvLimitEntity();

                                    rv.customer_limit = dr["CustomerLimit"].toDecimal(2);
                                    rv.expire_date = LimitExpireDate;
                                    rv.balance = dr["BalnaceFinal"].toDecimal(2);
                                    rv.passYN = dr["PassYN"].toString();

                                    rvLimit.Add(rv);
                                }
                            }
                        }
                    }
                    else
                    {
                        rvLimitEntity rv = new rvLimitEntity();

                        rv.customer_limit = 0;
                        rv.expire_date = "16-Dec-1971".toDateTime(); ;
                        rv.balance = 0;
                        rv.passYN = "N";

                        rvLimit.Add(rv);

                    }

                    rvDt = rvLimit.ToDataTable();
                }

                if (outputOption == "2")
                {
                    rvDt = cust_limit_line;
                }


            }
            catch (Exception ex)
            {
                rvDt = (new List<rvLimitEntity>()).ToDataTable();
            }


            return rvDt;
        }

        private decimal getTotalAccountUse(DataTable cust_limit_line, DataTable childlimitids)
        {
            decimal rv = 0;

            List<LimitEntity> limitList = cust_limit_line.ToConvetList<LimitEntity>();
            List<ChildLimitIDs> childList = childlimitids.ToConvetList<ChildLimitIDs>();


            foreach (var l in limitList)
            {
                string limitID = l.LimitId;

                foreach (ChildLimitIDs cl in childList)
                {
                    if (cl.LimitId == limitID)
                    {
                        rv += l.AccountUseAmt;
                    }
                }

            }


            return rv;
        }

        private decimal getTotalSwapTransfer(DataTable cust_limit_line, DataTable childlimitids)
        {
            decimal rv = 0;

            List<LimitEntity> limitList = cust_limit_line.ToConvetList<LimitEntity>();
            List<ChildLimitIDs> childList = childlimitids.ToConvetList<ChildLimitIDs>();


            foreach (var l in limitList)
            {
                string limitID = l.LimitId;

                foreach (ChildLimitIDs cl in childList)
                {
                    if (cl.LimitId == limitID)
                    {
                        rv += (l.SwapIn - l.SwapOut + l.TransferIn - l.TransferOut);
                    }
                }

            }


            return rv;
        }






        List<ChildLimitIDs> rvChildLimitList = new List<ChildLimitIDs>();

        private List<ChildLimitIDs> getChildLimitId(DataTable LimitDt, string ParentLimitId)
        {

            List<ChildLimitIDs> pList = new List<ChildLimitIDs>();

            DataTable dt1 = LimitDt.Copy();

            DataRow[] drs = dt1.Select(string.Format("LimitId = '{0}'", ParentLimitId));

            ChildLimitIDs p = new ChildLimitIDs();
            p.LimitId = drs[0]["LimitId"].toString();
            p.AtypeCode = drs[0]["AtypeCode"].toString();
            rvChildLimitList.Add(p);

            dt1.Rows.Remove(drs[0]);

            pList = getChildLimitIdList(dt1, "L1");


            return pList;
        }

        private List<ChildLimitIDs> getChildLimitIdList(DataTable LimitDt, string ParentLimitId)
        {
            try
            {
                DataRow[] drs = LimitDt.Select(string.Format("RefLimitId = '{0}'", ParentLimitId));


                foreach (DataRow row in drs)
                {
                    ChildLimitIDs cl = new ChildLimitIDs();
                    cl.LimitId = row["LimitId"].toString();
                    cl.AtypeCode = row["AtypeCode"].toString();
                    rvChildLimitList.Add(cl);

                    getChildLimitIdList(LimitDt, row["LimitId"].toString());
                }
            }
            catch (Exception ex)
            {
                rvChildLimitList = new List<ChildLimitIDs>();
            }

            return rvChildLimitList;
        }




    }




    public class LimitEntity
    {
        public string Customer { get; set; }
        public string CustomerName { get; set; }
        public string LimitId { get; set; }
        public string RefLimitId { get; set; }
        public string MainLimitId { get; set; }
        public string AtypeCode { get; set; }
        public string RefAtypeCode { get; set; }
        public string MainAtypeCode { get; set; }
        public decimal CustomerLimit { get; set; }
        public string FundedYN { get; set; }
        public string RevolvingYN { get; set; }
        public DateTime Expire_Date { get; set; }
        public int extra_expire_days { get; set; }
        public string PassYN { get; set; }
        public decimal AccountUseAmt { get; set; }
        public decimal SwapIn { get; set; }
        public decimal SwapOut { get; set; }
        public decimal TransferIn { get; set; }
        public decimal TransferOut { get; set; }
        public decimal BalanceFlat { get; set; }
        public decimal ModifiedCustomerLimit { get; set; }
        public decimal LogicalBalance { get; set; }
        public decimal BalnaceFinal { get; set; }
        public decimal isProcessed { get; set; }
        public string Remarks { get; set; }
    }

    public class ChildLimitIDs
    {
        public string LimitId { get; set; }
        public string AtypeCode { get; set; }
    }
    public class rvLimitEntity
    {
        public decimal customer_limit { get; set; }
        public DateTime expire_date { get; set; }
        public decimal balance { get; set; }
        public string passYN { get; set; }
    }





    public static partial class LinqExtensions
    {
        public class Node<T>
        {
            internal Node() { }

            public int Level { get; internal set; }
            public LinqExtensions.Node<T> Parent { get; internal set; }
            public T Item { get; internal set; }
            public IList<LinqExtensions.Node<T>> Children { get; internal set; }
        }

        public static IEnumerable<LinqExtensions.Node<T>> ByHierarchy<T>(
            this IEnumerable<T> source,
            Func<T, bool> startWith,
            Func<T, T, bool> connectBy)
        {
            return source.ByHierarchy<T>(startWith, connectBy, null);
        }

        private static IEnumerable<LinqExtensions.Node<T>> ByHierarchy<T>(
            this IEnumerable<T> source,
            Func<T, bool> startWith,
            Func<T, T, bool> connectBy, LinqExtensions.Node<T> parent)
        {
            int level = (parent == null ? 0 : parent.Level + 1);

            if (source == null)
                throw new ArgumentNullException("source");

            if (startWith == null)
                throw new ArgumentNullException("startWith");

            if (connectBy == null)
                throw new ArgumentNullException("connectBy");

            foreach (T value in from item in source
                                where startWith(item)
                                select item)
            {
                var children = new List<LinqExtensions.Node<T>>();
                LinqExtensions.Node<T> newNode = new LinqExtensions.Node<T>
                {
                    Level = level,
                    Parent = parent,
                    Item = value,
                    Children = children.AsReadOnly()
                };

                foreach (LinqExtensions.Node<T> subNode in source.ByHierarchy<T>(possibleSub => connectBy(value, possibleSub),
                                                                  connectBy, newNode))
                {
                    children.Add(subNode);
                }

                yield return newNode;
            }
        }

        public static void DumpHierarchy<T>(this IEnumerable<LinqExtensions.Node<T>> nodes, Func<T, string> display)
        {
            DumpHierarchy<T>(nodes, display, 0);
        }

        private static void DumpHierarchy<T>(IEnumerable<LinqExtensions.Node<T>> nodes, Func<T, string> display, int level)
        {
            foreach (var node in nodes)
            {
                for (int i = 0; i < level; i++) Console.Write("  ");
                Console.WriteLine(display(node.Item));
                if (node.Children != null)
                    DumpHierarchy(node.Children, display, level + 1);
            }
        }

    }


}
