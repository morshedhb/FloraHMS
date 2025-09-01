using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using FBUtility;
using TFDataService;
using TFEntity.Common;
using BR.Common.DataService;
using System.Text.RegularExpressions;
using TFEntity.DMC;
using System.Diagnostics.Metrics;

namespace DB_Objects.SP.Limit
{
    public class dwsp_fe_save_Limit_Line
    {


        public DataTable GetDt(DbAgent dbTrnCon, FormMaster fMaster, string AccountNo, string limit_IDs, string Module, DateTime tdate, int userCode, int florabankId,
            string customer, string atype_code, string Trn_branch_code, string NewAcYN)
        {
            fMaster.AddConsoleLog($@"Starting Execute the Method '{"GetDt".DoEncrypt_Log()}' ");
            DataTable rvDt = new DataTable();
            DataTable dt = new DataTable();
            List<ReturnDt_Entity> rvList = new List<ReturnDt_Entity>();
            ReturnDt_Entity rv = new ReturnDt_Entity();

            string tdate_str = tdate.ToString("dd-MMM-yyyy");

            string sql = "";
            string vCode = "";
            FX_Data db = new FX_Data(fMaster.formSettings);
            try
            {

                string d_AccountNo = AccountNo.Trim();


                string acnolimitid = "", limit_id = "", Description = "", Op_Type = "", LcNo = "", AmendmentOperation = "", BgNo = "", isTransferOK = "";
                string LimitCustomer = "", ApplicantLimitId = "", ApplicantCIF = "", Newlimit_IDs = "", Transfer_Op_Type = "";
                decimal Limit, margin, Stock_Value, DP_Stock, Other_Value, DP_other, DP, TotalLimitAmount = 0;
                DateTime tsysdate;
                int AmendmentNumber;


                string MainCustomer = "";
                if (Module == "LC")
                {
                    
                    sql = $@"SELECT count(*) FROM fe_lc_import_export_trn WHERE Reference_No='{d_AccountNo}'";
                    fMaster.AddConsoleLog($@"Starting Execute Check Transaction From Lc Module");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    int count = db.getValue(sql).toInt32();
                    fMaster.AddConsoleLog($@"Succeessfully Execute Check Transaction From Lc Module");
                    if (count > 0)
                    {
                        sql = $@"SELECT customer FROM fe_lc_open_cash WHERE lc_no = '{d_AccountNo}'";
                        fMaster.AddConsoleLog($@"Starting Execute Check Customer From Lc Module");
                        fMaster.AddConsoleLog($@"Query Executing as: ");
                        fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                        MainCustomer = db.getValue(sql).toString();
                        fMaster.AddConsoleLog($@"Successfully Execute Check Customer From Lc Module");
                        if (MainCustomer != customer)
                        {
                            rv.vCode = "0";
                            rv.vMsg = @$"This LC({d_AccountNo}) not belongs to the customer ({customer}). Customer mismatch.  Operation Failed !!";
                            rvList.Add(rv);
                            rvDt = rvList.ToDataTable();
                            rvDt.TableName = "ReturnDt";
                            return rvDt;
                        }
                    }
                }


                if (Module != "LC")
                {
                    sql = $@"SELECT count(*) FROM fe_lc_import_export_trn WHERE bill_no = '{d_AccountNo}'";
                    fMaster.AddConsoleLog($@"Starting Execute Check Transaction From Other Module");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    int count = db.getValue(sql).toInt32();
                    fMaster.AddConsoleLog($@"Succeessfully Execute Check Transaction From Other Module");
                    if (count > 0)
                    {
                        sql = $@"SELECT customer FROM wv_Funded_NonFunded_Account WHERE accountno = '{d_AccountNo}'";
                        fMaster.AddConsoleLog($@"Starting Execute Check Customer From Other Module");
                        fMaster.AddConsoleLog($@"Query Executing as: ");
                        fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                        MainCustomer = db.getValue(sql).toString();
                        fMaster.AddConsoleLog($@"Successfully Execute Check Customer From Other Module");
                        if (MainCustomer != customer)
                        {
                            rv.vCode = "0";
                            rv.vMsg = @$"This Account({d_AccountNo}) not belongs to the customer ({customer}). Customer mismatch.  Operation Failed !!";
                            rvList.Add(rv);
                            rvDt = rvList.ToDataTable();
                            rvDt.TableName = "ReturnDt";
                            return rvDt;
                        }
                    }
                }


                if (!NewAcYN.isNullOrEmpty() && NewAcYN != "Y") 
                {
                    sql = $@"select * from wv_Funded_NonFunded_Account WHERE accountno = '{d_AccountNo}'";
                    fMaster.AddConsoleLog($@"Starting Execute Check Customer Account Number");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    DataTable all_Funded_nonFunded_Account_dt = db.getDt(sql);
                    fMaster.AddConsoleLog($@"Successfully Execute Check Customer Account Number");
                    if (all_Funded_nonFunded_Account_dt.hasRow())
                    {

                    }
                    else
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"Invalid Account number({d_AccountNo}).  Operation Failed !!";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }
                }



                if (Module == "LCAMEND")
                {
                    dt = new FN.fn_Split().GetDt(d_AccountNo, "$");
                    if (dt.hasRow())
                    {
                        List<fn_split> fn_split_list = dt.ToConvetList<fn_split>();

                        LcNo = fn_split_list.FirstOrDefault(r => r.ID == 1).Data.toString();
                        AmendmentNumber = fn_split_list.FirstOrDefault(r => r.ID == 2).Data.toInt32();


                    }
                    else
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"Invalid LC amendment number({d_AccountNo}).  Operation Failed !!";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }

                    sql = $@"SELECT OperationType FROM fe_lc_open_cash_amendment WHERE lc_no = '{LcNo}' AND amendment_number_O26E = {AmendmentNumber}";
                    fMaster.AddConsoleLog($@"Starting Execute Check Lc Amendment Operation Type");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    dt = db.getDt(dbTrnCon, sql);
                    fMaster.AddConsoleLog($@"Successfully Execute Check Lc Amendment Operation Type");
                    if (dt.hasRow())
                    {
                        AmendmentOperation = dt.Rows[0][0].toString().Trim();
                    }
                    else
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"LC Amendment Opeartion Type not found.  Operation Failed !!";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }
                }



                if (Module == "BGAMEND")
                {
                    dt = new FN.fn_Split().GetDt(d_AccountNo, "$");
                    if (dt.hasRow())
                    {
                        List<fn_split> fn_split_list = dt.ToConvetList<fn_split>();

                        BgNo = fn_split_list.FirstOrDefault(r => r.ID == 1).Data.toString();
                        AmendmentNumber = fn_split_list.FirstOrDefault(r => r.ID == 2).Data.toInt32();


                    }
                    else
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"Invalid BG amendment number({d_AccountNo}).  Operation Failed !!";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }

                    sql = $@"SELECT OperationType FROM FX_BG_Amendment WHERE BG_no = '{BgNo}' AND AmendmentNo = {AmendmentNumber}";
                    fMaster.AddConsoleLog($@"Starting Execute Check BG Operation Type");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    dt = db.getDt(dbTrnCon, sql);
                    fMaster.AddConsoleLog($@"Successfully Execute Check BG Operation Type");
                    if (dt.hasRow())
                    {
                        AmendmentOperation = dt.Rows[0][0].toString().Trim();
                    }
                    else
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"BG Amendment Opeartion Type not found.  Operation Failed !!";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }
                }


                DataTable bg_dt = new DataTable();
                if (Module == "BG")
                {
                    BgNo = d_AccountNo;

                    sql = $@"select * from FE_bank_guarantee_issue_reg WHERE BG_no = '{BgNo}'";
                    fMaster.AddConsoleLog($@"Starting Execute Check BG Information");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    bg_dt = db.getDt(dbTrnCon,sql);
                    fMaster.AddConsoleLog($@"Successfully Execute Check BG Information");
                    if (bg_dt.hasRow())
                    {
                        //		SELECT @LimitCustomer = ISNULL(LimitCustomer,''), @ApplicantLimitId = ApplicantLimitId,@ApplicantCIF = ISNULL(Customer,'') FROM dbo.FE_bank_guarantee_issue_reg WHERE BG_no = @BgNo
                        LimitCustomer = bg_dt.Rows[0]["LimitCustomer"].toString().Trim();
                        ApplicantLimitId = bg_dt.Rows[0]["ApplicantLimitId"].toString().Trim();
                        ApplicantCIF = bg_dt.Rows[0]["Customer"].toString().Trim();

                    }
                }


                Description = "From TF";
                margin = 0;
                Stock_Value = 0;
                DP_Stock = 0;
                Other_Value = 0;
                DP_other = 0;
                tsysdate = DateTime.Now.Date;




                decimal limitBalance = 0;
                DateTime expire_date;
                string passYN = "";

                List<limitids_251_dt> limitids_251 = new List<limitids_251_dt>();

                dt = new FN.fn_InnerSplit().GetDt(limit_IDs, "~", "#");
                if (dt.hasRow())
                {
                    List<fn_InnerSplit> fn_InnerSplit_list = dt.ToConvetList<fn_InnerSplit>();

                    foreach (var a in fn_InnerSplit_list)
                    {
                        string temp_Op_Type = "";
                        string temp_limit_id = "";


                        string Op_Type_1 = a.Data.Substring(a.Data.Length - 1);
                        if (Op_Type_1.In("I", "D"))
                        {
                            temp_Op_Type = a.Data.Substring(a.Data.Length - 1);
                        }
                        else
                        {
                            temp_Op_Type = "C";
                        }
                        if (Op_Type_1.In("I", "D", "C"))
                        {
                            temp_limit_id = a.Data.Substring(0, (a.Data.Length - 1));
                        }
                        else
                        {
                            temp_limit_id = a.Data;
                        }


                        limitids_251_dt l = new limitids_251_dt();
                        l.LimitId = temp_limit_id;
                        l.Amount = a.Amount;
                        l.isPorcessed = 0;
                        l.Op_Type = temp_Op_Type;

                        limitids_251.Add(l);
                    }
                }



                string limit_Id_Cus_Check = "";
                int limit_Id_Cus_Check_IsOK = 1;



                foreach (var a in limitids_251)
                {
                    limit_Id_Cus_Check = a.LimitId;

                    sql = $@"SELECT count(limit_id) FROM loan_dp_limit_cust_line WHERE limit_id = '{limit_Id_Cus_Check}' AND customer = '{customer}'";
                    fMaster.AddConsoleLog($@"Starting Execute Check Customer Limit Information");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    int temp_count = db.getValue(sql).toInt32();
                    fMaster.AddConsoleLog($@"Successfully Execute Check Customer Limit Information");
                    if (temp_count <= 0)
                    {
                        limit_Id_Cus_Check_IsOK = 0;
                        break;
                    }
                }

                //limitids_251.ForEach(l => l.isPorcessed = 1);

                if (limit_Id_Cus_Check_IsOK != 1)
                {
                    rv.vCode = "0";
                    rv.vMsg = @$"this limit ID ({limit_Id_Cus_Check}) not belongs to the customer({customer}). Operation Failed !!!";
                    rvList.Add(rv);
                    rvDt = rvList.ToDataTable();
                    rvDt.TableName = "ReturnDt";
                    return rvDt;

                }


                DataTable loan_dp_limit_account_line_dt = new DataTable();
                sql = $@"SELECT * FROM loan_dp_limit_account_line WHERE accountno = '{d_AccountNo}'";
                fMaster.AddConsoleLog($@"Starting Execute Check Customer DP Limit Information");
                fMaster.AddConsoleLog($@"Query Executing as: ");
                fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                loan_dp_limit_account_line_dt = db.getDt(sql);
                fMaster.AddConsoleLog($@"Successfully Execute Check Customer DP Limit Information");
                if (limitids_251.Any(r => r.Op_Type == "C"))
                {
                    if (loan_dp_limit_account_line_dt.hasRow())
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"Limit Already Assigned";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }

                    sql = $@"SELECT count(*) FROM loan_dp_limit_acc_line_unauth WHERE accountno = '{d_AccountNo}'";
                    fMaster.AddConsoleLog($@"Starting Execute Check Customer DP Limit authorized");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");

                    //int temp_count1 = db.getValue(sql).toInt32();
                    
                    int temp_count1 = db.getValue(dbTrnCon,sql).toInt32();
                    fMaster.AddConsoleLog($@"Successfully Execute Check Customer DP Limit authorized");
                    if (temp_count1 > 0)
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"Limit Already Assigned but not authorized.";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }
                }


                if (limitids_251.Any(r => r.Op_Type.In("I", "D")))
                {
                    if (loan_dp_limit_account_line_dt.hasRow())
                    {
                        if (florabankId.In(4))
                        {
                            limitids_251.ForEach(l => l.Op_Type = "C");
                        }
                        else
                        {
                            rv.vCode = "0";
                            rv.vMsg = @$"No limit information found to modify.";
                            rvList.Add(rv);
                            rvDt = rvList.ToDataTable();
                            rvDt.TableName = "ReturnDt";
                            return rvDt;

                        }
                    }
                }


                string limit_Id_ValidityCheck = "";

                foreach (var a in limitids_251)
                {
                    limit_Id_ValidityCheck = a.LimitId;

                    sql = $@"SELECT * FROM loan_dp_limit_cust_line WHERE limit_id = '{limit_Id_ValidityCheck}'";
                    fMaster.AddConsoleLog($@"Starting Execute Check Customer DP Limit ID");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    dt = db.getDt(sql);
                    fMaster.AddConsoleLog($@"Successsfully Execute Check Customer DP Limit ID");
                    if (dt.hasRow())
                    {

                    }
                    else
                    {
                        vCode = "0";
                        break;
                    }

                }

                if (vCode == "0")
                {
                    rv.vCode = "0";
                    rv.vMsg = @$"Invalid Limit Id({limit_Id_ValidityCheck})";
                    rvList.Add(rv);
                    rvDt = rvList.ToDataTable();
                    rvDt.TableName = "ReturnDt";
                    return rvDt;
                }



                if (Module.In("BG", "BGAMEND") && ApplicantCIF != LimitCustomer)
                {
                    TotalLimitAmount = limitids_251.Sum(r => r.Amount).toDecimal(2);
                    if (TotalLimitAmount <= 0)
                    {
                        rv.vCode = "0";
                        rv.vMsg = @$"Total Limit Amount Should Same As Account Amount. Operation Failed !";
                        rvList.Add(rv);
                        rvDt = rvList.ToDataTable();
                        rvDt.TableName = "ReturnDt";
                        return rvDt;
                    }
                }


                decimal limit_balace = 0;
                decimal AssignLimit_amt = limitids_251.Sum(r => r.Amount);
                string chkLimitID = limitids_251.FirstOrDefault().LimitId;
                string limitpassYN = "";
                DateTime limitExpireDate = DateTime.MinValue; 


                sql = $@"EXEC dwsp_get_customer_limit_New '{customer}','{atype_code}','{chkLimitID}'";
                fMaster.AddConsoleLog($@"Starting Execute Get Limit Information");
                fMaster.AddConsoleLog($@"Query Executing as: ");
                fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                dt = db.getDt(sql);
                fMaster.AddConsoleLog($@"Successfully Execute Get Limit Information");
                List<customer_limit_252_dt> customer_limit_252 = new List<customer_limit_252_dt>();

                if (dt.hasRow())
                {
                    //limit_balace = dt.Rows[0]["balance"].toDecimal(2);
                    //limitExpireDate = dt.Rows[0]["expire_date"].toDateTime();
                   // limitpassYN = dt.Rows[0]["passYN"].toString();
                    customer_limit_252 = dt.ToConvetList<customer_limit_252_dt>();
                }

                limit_balace = customer_limit_252.FirstOrDefault().balance.toDecimal(2);
                limitExpireDate = customer_limit_252.FirstOrDefault().expire_date.toDateTime();
                limitpassYN = customer_limit_252.FirstOrDefault().passYN.toString().Trim();


                if (limitpassYN != "Y")
                {
                    rv.vCode = "0";
                    rv.vMsg = @$"Limit Line is Not Authorized.";
                    rvList.Add(rv);
                    rvDt = rvList.ToDataTable();
                    rvDt.TableName = "ReturnDt";
                    return rvDt;
                }

                if (limitExpireDate == null || limitExpireDate == DateTime.MinValue || limitExpireDate < tdate)
                {
                    rv.vCode = "0";
                    rv.vMsg = @$"Limit Line Has Been Expired.";
                    rvList.Add(rv);
                    rvDt = rvList.ToDataTable();
                    rvDt.TableName = "ReturnDt";
                    return rvDt;
                }

                /* commented by hira date:25-Feb-24 for stop checking Limit after account open. 
                if (!Module.In("PAD", "LTR"))
                {
                    if (AmendmentOperation != "D")
                    {
                        if (AssignLimit_amt > limit_balace)
                        {
                            rv.vCode = "0";
                            rv.vMsg = @$"Insufficient Limit Balance({limit_balace}).";
                            rvList.Add(rv);
                            rvDt = rvList.ToDataTable();
                            rvDt.TableName = "ReturnDt";
                            return rvDt;
                        }
                    }
                }

                */
                #region limit Transfer

                string FromLimitId_RevolvingYN = "", ToLimitId_RevolvingYN = ""; ;

                if (Module.In("BG", "BGAMEND"))
                {
                    if (AmendmentOperation != "D")
                    {
                        if (ApplicantCIF != LimitCustomer)
                        {
                            //DECLARE @limitidtransfer_253 TABLE(LimitId VARCHAR(50), Amount DECIMAL(18, 2), isPorcessed int, Op_Type VARCHAR(1))

                            //DECLARE @FromLimitIdForTransfer VARCHAR(100), @FromLimitAmountForTransfer NUMERIC(18,2)
                            //DECLARE @TransferMsgCode VARCHAR(20), @TransferMsg VARCHAR(500), @VLimitTrnId VARCHAR(20)
                            //DECLARE @SWAPMsgCode VARCHAR(20), @SWAPMsg VARCHAR(500), @SWAP_NO VARCHAR(20)

                            //INSERT INTO @limitidtransfer_253

                            //SELECT* FROM @limitids_251

                            string FromLimitIdForTransfer = "", TransferMsgCode = "", TransferMsg = "", VLimitTrnId = "";
                            decimal FromLimitAmountForTransfer = 0;
                            string SWAPMsgCode = "", SWAPMsg = "", SWAP_NO = "";


                            List<limitids_251_dt> limitidtransfer_253 = new List<limitids_251_dt>(limitids_251);

                            if (LimitCustomer.isNullOrEmpty())
                            {
                                rv.vCode = "0";
                                rv.vMsg = @$"Invalid Limit Customer. Operation Failed !";
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;
                            }
                            if (ApplicantCIF.isNullOrEmpty())
                            {
                                rv.vCode = "0";
                                rv.vMsg = @$"Invalid Applicant Customer. Operation Failed !";
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;
                            }

                            sql = $@"SELECT * FROM loan_dp_limit_cust_line WHERE customer = '{ApplicantCIF}' AND atype_code = '{atype_code}'";
                            fMaster.AddConsoleLog($@"Starting Execute Get Limit Information With Atype Code");
                            fMaster.AddConsoleLog($@"Query Executing as: ");
                            fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                            dt = db.getDt(sql);
                            fMaster.AddConsoleLog($@"Successfully Execute Get Limit Information With Atype Code");
                            if (dt.hasRow())
                            {
                                Transfer_Op_Type = "T";
                            }
                            else
                            {
                                Transfer_Op_Type = "S";
                            }

                            if (Transfer_Op_Type == "S" && limitidtransfer_253.Count > 1)
                            {
                                rv.vCode = "0";
                                rv.vMsg = @$"SWAP operation does not support multiple limit line. Operation Failed !!";
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;
                            }

                            if (Transfer_Op_Type == "T" && ApplicantLimitId.isNullOrEmpty())
                            {
                                rv.vCode = "0";
                                rv.vMsg = @$"Invalid Applicant Limit ID. Operation Failed !";
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;
                            }

                            if (Transfer_Op_Type == "S")
                            {
                                int VLimitSwapID = 0;
                                FromLimitAmountForTransfer = limitidtransfer_253[0].Amount.toDecimal(2);
                                FromLimitIdForTransfer = limitidtransfer_253[0].LimitId;

                                int VLimit_id_sl = 0;

                                sql = $@"SELECT count(Limit_id) FROM loan_dp_limit_cust_line WHERE customer = '{ApplicantCIF}' AND atype_code = '{atype_code}'";
                                fMaster.AddConsoleLog($@"Starting Execute Count Limit Information With Atype Code");
                                fMaster.AddConsoleLog($@"Query Executing as: ");
                                fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                dt = db.getDt(sql);
                                fMaster.AddConsoleLog($@"Successfully Execute Count Limit Information With Atype Code");
                                if (dt.hasRow())
                                {
                                    VLimit_id_sl = dt.Rows[0][0].toInt32();
                                }

                                //ApplicantLimitId = ltrim(rtrim(@ApplicantCIF)) + ltrim(rtrim(@atype_code)) + right('000' + convert(varchar(3), ISNULL(@VLimit_id_sl, 0) + 1), 3)
                                ApplicantLimitId = $@"{ApplicantCIF.Trim()}{atype_code.Trim()}{VLimit_id_sl.ToString("000")}";


                                sql = $@"exec dwsp_insertLimitSwaptoNon_Prod '{VLimitSwapID}','{tdate_str}','{LimitCustomer}','{FromLimitIdForTransfer}',{limit_balace},'{ApplicantCIF}','{atype_code}',{TotalLimitAmount},'Auto SWAP from BG',{userCode},'{Trn_branch_code}',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL";
                                fMaster.AddConsoleLog($@"Starting Execute Save Swap Informaion");
                                fMaster.AddConsoleLog($@"Query Executing as: ");
                                fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                dt = db.getDt(dbTrnCon, sql);
                                fMaster.AddConsoleLog($@"Successfully Execute Save Swap Informaion");
                                if (dt.hasRow())
                                {
                                    SWAPMsgCode = dt.Rows[0]["vCode"].toString();
                                    SWAPMsg = dt.Rows[0]["vMsg"].toString();
                                    SWAP_NO = dt.Rows[0]["SwapOUT"].toString();
                                }
                                else
                                {
                                    rv.vCode = "0";
                                    rv.vMsg = $@"Nothing return from limit transfer info(GB) for SWAP";
                                    rvList.Add(rv);
                                    rvDt = rvList.ToDataTable();
                                    rvDt.TableName = "ReturnDt";
                                    return rvDt;
                                }
                                if (SWAPMsgCode == "OK")
                                {
                                    isTransferOK = "Y";
                                    //sql = $@"exec dwsp_Ins_FX_Limit_Transfer '{d_AccountNo}','{tdate}',@SWAP_NO,@FromLimitIdForTransfer,@ApplicantLimitId,@LimitCustomer,@ApplicantCIF,@atype_code,@atype_code,@FromLimitAmountForTransfer,@tdate,@userCode,NULL,NULL,NULL,NULL,NULL,NULL,@Trn_branch_code,'N','Auto SWAP from BG',GETDATE(),@Transfer_Op_Type,@limit_balace,NULL";
                                    sql = $@"exec dwsp_Ins_FX_Limit_Transfer '{d_AccountNo}','{tdate_str}','{SWAP_NO}','{FromLimitIdForTransfer}','{ApplicantLimitId}','{LimitCustomer}','{ApplicantCIF}','{atype_code}','{atype_code}',{FromLimitAmountForTransfer},'{tdate_str}',{userCode},NULL,NULL,NULL,NULL,NULL,NULL,'{Trn_branch_code}','N','Auto SWAP from BG','{DateTime.Now.Date.ToString("dd-MMM-yyyy")}','{Transfer_Op_Type}',{limit_balace},NULL";
                                    fMaster.AddConsoleLog($@"Starting Execute Save Limit Transfer Informaion");
                                    fMaster.AddConsoleLog($@"Query Executing as: ");
                                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                    dt = db.getDt(dbTrnCon, sql);
                                    fMaster.AddConsoleLog($@"Successfully Execute Save Limit Transfer Informaion");
                                    if (dt.hasRow())
                                    {
                                        vCode = dt.Rows[0]["vCode"].toString();
                                    }
                                    else
                                    {
                                        rv.vCode = "0";
                                        rv.vMsg = $@"Nothing return from limit transfer info(FX) for SWAP";
                                        rvList.Add(rv);
                                        rvDt = rvList.ToDataTable();
                                        rvDt.TableName = "ReturnDt";
                                        return rvDt;
                                    }
                                    if (vCode != "1")
                                    {
                                        rv.vCode = "0";
                                        rv.vMsg = $@"Failed to insert limit transfer info(FX) for SWAP";
                                        rvList.Add(rv);
                                        rvDt = rvList.ToDataTable();
                                        rvDt.TableName = "ReturnDt";
                                        return rvDt;
                                    }
                                }
                                else
                                {
                                    rv.vCode = "0";
                                    //rv.vMsg = @$"Invalid Applicant Limit ID. Operation Failed !";
                                    rv.vMsg = SWAPMsg;
                                    rvList.Add(rv);
                                    rvDt = rvList.ToDataTable();
                                    rvDt.TableName = "ReturnDt";
                                    return rvDt;
                                }


                            }



                            if (Transfer_Op_Type == "T")
                            {
                                foreach (var a in limitidtransfer_253)
                                {
                                    string VLimitTransferID = "";

                                    FromLimitAmountForTransfer = a.Amount;
                                    FromLimitIdForTransfer = a.LimitId;

                                    sql = $@"SELECT revolvingYN FROM loan_dp_limit_cust_line WHERE limit_id = '{FromLimitIdForTransfer}'";
                                    fMaster.AddConsoleLog($@"Starting Execute Check Revolving Informaion From Limit Id Transfer");
                                    fMaster.AddConsoleLog($@"Query Executing as: ");
                                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                    dt = db.getDt(sql);
                                    fMaster.AddConsoleLog($@"Successfully Execute Check Revolving Informaion From Limit Id Transfer");
                                    if (dt.hasRow())
                                    {
                                        FromLimitId_RevolvingYN = dt.Rows[0][0].toString().Trim();
                                    }
                                    else
                                    {
                                        FromLimitId_RevolvingYN = "N";
                                    }

                                    sql = $@"SELECT revolvingYN FROM loan_dp_limit_cust_line WHERE limit_id = '{ApplicantLimitId}'";
                                    fMaster.AddConsoleLog($@"Starting Execute Check Revolving Informaion With Limit Id");
                                    fMaster.AddConsoleLog($@"Query Executing as: ");
                                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                    dt = db.getDt(sql);
                                    fMaster.AddConsoleLog($@"Successfully Execute Check Revolving Informaion With Limit Id");
                                    if (dt.hasRow())
                                    {
                                        ToLimitId_RevolvingYN = dt.Rows[0][0].toString().Trim();
                                    }
                                    else
                                    {
                                        ToLimitId_RevolvingYN = "N";
                                    }

                                    if (FromLimitId_RevolvingYN != ToLimitId_RevolvingYN)
                                    {

                                    }

                                    sql = $@"SELECT * FROM LimitSwapToNonLimitProduct WHERE ToLimitID = '{ApplicantLimitId}'";
                                    fMaster.AddConsoleLog($@"Starting Execute Check Limit Swap");
                                    fMaster.AddConsoleLog($@"Query Executing as: ");
                                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                    dt = db.getDt(sql);
                                    fMaster.AddConsoleLog($@"Successfully Execute Check Limit Swap");
                                    if (dt.hasRow())
                                    {

                                    }
                                    else
                                    {
                                        rv.vCode = "0";
                                        rv.vMsg = @$"Both Limit ID should be CASE to CASE or Revolving. Operation Failed !";
                                        rvList.Add(rv);
                                        rvDt = rvList.ToDataTable();
                                        rvDt.TableName = "ReturnDt";
                                        return rvDt;

                                    }


                                    //exec Florabank_online.dbo.WSP_Cus_Limit_Transfer @VLimitTransferID, @tdate, @FromLimitIdForTransfer, @LimitCustomer, @atype_code,
                                    //@ApplicantLimitId, @ApplicantCIF, @atype_code, @FromLimitAmountForTransfer,'N',@Tdate,@userCode,'Auto Transfer from BG',NULL,
                                    //NULL,NULL,NULL,@TransferMsg output, @TransferMsgCode output,@VLimitTrnId output


                                    sql = $@"exec dwsp_Cus_Limit_Transfer '{VLimitTransferID}','{tdate_str}','{FromLimitIdForTransfer}','{LimitCustomer}','{atype_code}','{ApplicantLimitId}','{ApplicantCIF}','{atype_code}',{FromLimitAmountForTransfer},'N','{tdate_str}',{userCode},'Auto Transfer from BG',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL";
                                    fMaster.AddConsoleLog($@"Starting Execute Save Limit Transafer");
                                    fMaster.AddConsoleLog($@"Query Executing as: ");
                                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                    dt = db.getDt(dbTrnCon, sql);
                                    fMaster.AddConsoleLog($@"Successfully Execute Save Limit Transafer");
                                    if (dt.hasRow())
                                    {
                                        //TransferMsg output, @TransferMsgCode output,@VLimitTrnId
                                        TransferMsgCode = dt.Rows[0]["vCode"].toString();
                                        TransferMsg = dt.Rows[0]["vMsg"].toString();
                                        VLimitTrnId = dt.Rows[0]["VlimitTransfer"].toString();

                                    }
                                    else
                                    {
                                        rv.vCode = "0";
                                        rv.vMsg = @$"Nothing returnd from limit trnsfer info(GB) for Transfer";
                                        rvList.Add(rv);
                                        rvDt = rvList.ToDataTable();
                                        rvDt.TableName = "ReturnDt";
                                        return rvDt;

                                    }
                                    if (TransferMsgCode == "OK")
                                    {
                                        isTransferOK = "Y";
                                        //@d_AccountNo, @tdate, @VLimitTrnId, @FromLimitIdForTransfer, @ApplicantLimitId, @LimitCustomer, @ApplicantCIF,@atype_code, @atype_code, @FromLimitAmountForTransfer, @tdate, @userCode, NULL, NULL, NULL,NULL, NULL, NULL, @Trn_branch_code,'N','Auto Transfer from BG',GETDATE(),@Transfer_Op_Type,@limit_balace,NULL
                                        sql = $@"exec dwsp_Ins_FX_Limit_Transfer '{d_AccountNo}','{tdate_str}','{VLimitTrnId}','{FromLimitIdForTransfer}','{ApplicantLimitId}','{LimitCustomer}','{ApplicantCIF}','{atype_code}','{atype_code}',{FromLimitAmountForTransfer},'{tdate_str}',{userCode},NULL,NULL,NULL,NULL,NULL,NULL,'{Trn_branch_code}','N','Auto Transfer from BG','{DateTime.Now.Date.ToString("dd-MMM-yyyy")}','{Transfer_Op_Type}',{limit_balace},NULL";
                                        fMaster.AddConsoleLog($@"Starting Execute Save FX Limit Transafer");
                                        fMaster.AddConsoleLog($@"Query Executing as: ");
                                        fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                                        dt = db.getDt(dbTrnCon, sql);
                                        fMaster.AddConsoleLog($@"Successfully Execute Save FX Limit Transafer");
                                        if (dt.hasRow())
                                        {
                                            vCode = dt.Rows[0]["vCode"].toString();
                                        }
                                        else
                                        {
                                            rv.vCode = "0";
                                            rv.vMsg = @$"Nothing returnd from limit trnsfer info(FX) for Transfer";
                                            rvList.Add(rv);
                                            rvDt = rvList.ToDataTable();
                                            rvDt.TableName = "ReturnDt";
                                            return rvDt;
                                        }
                                        if (vCode != "1")
                                        {
                                            rv.vCode = "0";
                                            rv.vMsg = $@"Failed to insert limit transfer info(FX)";
                                            rvList.Add(rv);
                                            rvDt = rvList.ToDataTable();
                                            rvDt.TableName = "ReturnDt";
                                            return rvDt;
                                        }

                                    }
                                    else
                                    {
                                        //        SELECT @Vmsg_code = '0', @VMSG = @TransferMsg

                                        //SELECT @isTransferOK = 'N'

                                        //BREAK

                                        isTransferOK = "N";
                                        vCode = "0";
                                        break;

                                    }

                                }//end loop

                            }


                            if (isTransferOK != "Y")
                            {
                                rv.vCode = "0";
                                rv.vMsg = TransferMsg;
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;

                            }



                        }
                    }
                }

                #endregion


                if (Module.In("LC", "LCAMEND", "CBG", "BG", "BGAMEND"))
                {
                    if (Module.In("BG", "BGAMEND") && ApplicantCIF != LimitCustomer)
                    {
                        acnolimitid = $@"{d_AccountNo}{ApplicantLimitId}";

                        sql = $@"exec dwsp_ins_Non_Fund_limit_acc_line '{Trn_branch_code}','{d_AccountNo}','{acnolimitid}','{ApplicantLimitId}','{tdate_str}','{Description}',{TotalLimitAmount},{margin},{Stock_Value},{DP_Stock},{Other_Value},{DP_other},{TotalLimitAmount},{userCode},NULL,NULL,'{DateTime.Now.Date.ToString("dd-MMM-yyyy")}',NULL,NULL,'N','{Module}'";
                        fMaster.AddConsoleLog($@"Starting Execute Save Non Fund limit Account line For BG");
                        fMaster.AddConsoleLog($@"Query Executing as: ");
                        fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                        dt = db.getDt(dbTrnCon, sql);
                        fMaster.AddConsoleLog($@"Successfully Execute Save Non Fund limit Account line For BG");
                        if (dt.hasRow())
                        {
                            vCode = dt.Rows[0]["vCode"].toString();
                            string sMsg = dt.Rows[0]["vMsg"].toString();

                            if (vCode != "1")
                            {
                                rv.vCode = "0";
                                rv.vMsg = sMsg;
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;
                            }
                        }
                        else
                        {
                            rv.vCode = "0";
                            rv.vMsg = $@"Nothing return from non fund limit line save operation for BG.";
                            rvList.Add(rv);
                            rvDt = rvList.ToDataTable();
                            rvDt.TableName = "ReturnDt";
                            return rvDt;
                        }


                    }
                    else
                    {
                        foreach (var a in limitids_251)
                        {
                            limit_id = a.LimitId;
                            Limit = a.Amount;
                            DP = a.Amount;

                            acnolimitid = $@"{d_AccountNo}{limit_id}";

                            sql = $@"exec dwsp_ins_Non_Fund_limit_acc_line '{Trn_branch_code}','{d_AccountNo}','{acnolimitid}','{limit_id}','{tdate_str}','{Description}',{Limit},{margin},{Stock_Value},{DP_Stock},{Other_Value},{DP_other},{DP},{userCode},NULL,NULL,'{DateTime.Now.Date.ToString("dd-MMM-yyyy")}',NULL,NULL,'N','{Module}'";
                            fMaster.AddConsoleLog($@"Starting Execute Save Non Fund limit Account line");
                            fMaster.AddConsoleLog($@"Query Executing as: ");
                            fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                            dt = db.getDt(dbTrnCon, sql);
                            fMaster.AddConsoleLog($@"Successfully Execute Save Non Fund limit Account line");
                            if (dt.hasRow())
                            {
                                vCode = dt.Rows[0]["vCode"].toString();
                                string sMsg = dt.Rows[0]["vMsg"].toString();

                                if (vCode != "1")
                                {
                                    rv.vCode = "0";
                                    rv.vMsg = sMsg;
                                    rvList.Add(rv);
                                    rvDt = rvList.ToDataTable();
                                    rvDt.TableName = "ReturnDt";
                                    return rvDt;
                                }
                            }
                            else
                            {
                                rv.vCode = "0";
                                rv.vMsg = $@"Nothing return from non fund limit line save operation.";
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;
                            }

                        }
                    }
                }

                if (Module.In("PAD", "LTR", "FDBP", "EDF", "PC", "Other_Loan", "FCB", "LDBP", "FBDISCOUNT"))
                {
                    foreach (var a in limitids_251)
                    {
                        limit_id = a.LimitId;
                        Limit = a.Amount;
                        DP = a.Amount;
                        Op_Type = a.Op_Type;

                        acnolimitid = $@"{d_AccountNo}{limit_id}";
                        sql = $@"exec dwsp_ins_dp_limit_acline_unauth '{Trn_branch_code}','{d_AccountNo}','{acnolimitid}','{limit_id}','{tdate_str}','{Description}',{Limit},{margin},{Stock_Value},{DP_Stock},{Other_Value},{DP_other},{DP},{userCode},'FX','{Op_Type}',NULL,NULL";
                        fMaster.AddConsoleLog($@"Starting Execute Save DP limit Account line Unauth");
                        fMaster.AddConsoleLog($@"Query Executing as: ");
                        fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                        dt = db.getDt(dbTrnCon, sql);
                        fMaster.AddConsoleLog($@"Successfully Execute Save DP limit Account line Unauth");
                        if (dt.hasRow())
                        {
                            vCode = dt.Rows[0]["vCode"].toString();
                            string sMsg = dt.Rows[0]["vMsg"].toString();

                            if (vCode != "1")
                            {
                                rv.vCode = "0";
                                rv.vMsg = sMsg;
                                rvList.Add(rv);
                                rvDt = rvList.ToDataTable();
                                rvDt.TableName = "ReturnDt";
                                return rvDt;
                            }
                        }
                        else
                        {
                            rv.vCode = "0";
                            rv.vMsg = $@"Nothing return from limit line save operation(GB).";
                            rvList.Add(rv);
                            rvDt = rvList.ToDataTable();
                            rvDt.TableName = "ReturnDt";
                            return rvDt;
                        }


                        #region setting prime limit id
                        //sql = $@"exec dwsp_upd_cus_ac_1_prim_limitid '{limit_id}','{d_AccountNo}'";

                        ////sql = $@"UPD INTO cus_ac_1 SET prim_limit_id = '{limit_id}' WHERE  accountno = '{d_AccountNo}';";


                        //fMaster.AddConsoleLog($@"Starting Execute Save Prime Limit Id");
                        //fMaster.AddConsoleLog($@"Query Executing as: ");
                        //fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                        //dt = db.getDt(dbTrnCon, sql);
                        //fMaster.AddConsoleLog($@"Successfully Execute Save Prime Limit Id");
                        //if (dt.hasRow())
                        //{
                        //    vCode = dt.Rows[0]["vCode"].toString();
                        //    string sMsg = dt.Rows[0]["vMsg"].toString();

                        //    if (vCode != "1")
                        //    {
                        //        rv.vCode = "0";
                        //        rv.vMsg = sMsg;
                        //        rvList.Add(rv);
                        //        rvDt = rvList.ToDataTable();
                        //        rvDt.TableName = "ReturnDt";
                        //        return rvDt;
                        //    }
                        //}
                        //else
                        //{
                        //    rv.vCode = "0";
                        //    rv.vMsg = $@"Nothing return from save prime limit id save operation(GB).";
                        //    rvList.Add(rv);
                        //    rvDt = rvList.ToDataTable();
                        //    rvDt.TableName = "ReturnDt";
                        //    return rvDt;
                        //}

                        #endregion setting prime limit id

                    }
                }

                rv.vCode = "1";
                rv.vMsg = $@"Operation Successfull";
                rvList.Add(rv);
                rvDt = rvList.ToDataTable();
                rvDt.TableName = "ReturnDt";
                return rvDt;





                /*






                */

            }
            catch (Exception ex)
            {
                rv.vCode = "-1";
                rv.vMsg = ex.Message;
                rvList.Add(rv);
                rvDt = rvList.ToDataTable();
                rvDt.TableName = "ReturnDt";

            }

            fMaster.AddConsoleLog($@"Successfully Execute Into The Limit Class");
            return rvDt;
    
        }



        private class fn_split
        {
            public int ID { get; set; }
            public string Data { get; set; }

        }
        //private class fn_InnerSplitString
        //{
        //    public int ID { get; set; }
        //    public string Col1 { get; set; }
        //    public string Col2 { get; set; }

        //}
        private class fn_InnerSplit
        {
            public int ID { get; set; }
            public string Data { get; set; }
            public decimal Amount { get; set; }

        }


        private class limitids_251_dt
        {
            public string LimitId { get; set; }
            public decimal Amount { get; set; }
            public int isPorcessed { get; set; }
            public string Op_Type { get; set; }

        }

        //DECLARE @customer_limit_252 table(customer_limit NUMERIC(18,4),expire_date DATETIME, balance NUMERIC(18,4) ,passYN VARCHAR(1)) 
        private class customer_limit_252_dt
        {
            public decimal customer_limit { get; set; }
            public DateTime expire_date { get; set; }
            public decimal balance { get; set; }
            public string passYN { get; set; }

        }

        //DECLARE @limitidtransfer_253 TABLE(LimitId VARCHAR(50), Amount DECIMAL(18, 2), isPorcessed int, Op_Type VARCHAR(1))
        //private class limitidtransfer_253_dt
        //{
        //    public string LimitId { get; set; }
        //    public decimal Amount { get; set; }
        //    public int isPorcessed { get; set; }
        //    public string Op_Type { get; set; }

        //}


    }
}
