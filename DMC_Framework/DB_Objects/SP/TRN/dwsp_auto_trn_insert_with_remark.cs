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


namespace DB_Objects.SP.TRN
{
    public class dwsp_auto_trn_insert_with_remark
    {

        public DataTable GetDt(DbAgent dbTrnCon, FormMaster fMaster, string Branch_Code, DateTime Server_Date, int User_Code, string LC_Reference_No,
    string LC_Type_Code, string module_type, string Bill_Ac_No, decimal Amount_FC, string Curr_Code, decimal FC_Rate, string Operation_Type,
    string FCRate_Type, string Customer, string Bank_Code, string VoucherInfo, string CustomerRemark, string AddMoreRemarkYN,
    string Current_FCRate_AppliedYN, string Account_Wise_CurrencyYN, string ActionType)
        {





            DataTable rvDt = new DataTable();
            DataTable dt = new DataTable();
            List<ReturnDt_Entity> rvList = new List<ReturnDt_Entity>();
            ReturnDt_Entity rv = new ReturnDt_Entity();

            string Server_Date_str = Server_Date.ToString("dd-MMM-yyyy");

            string sql = "";
            string vCode = "";
            FX_Data db = new FX_Data(fMaster.formSettings);



            if (AddMoreRemarkYN.isNullOrEmpty())
            {
                AddMoreRemarkYN = "Y";
            }
            if (Current_FCRate_AppliedYN.isNullOrEmpty())
            {
                Current_FCRate_AppliedYN = "N";
            }
            if (Account_Wise_CurrencyYN.isNullOrEmpty())
            {
                Account_Wise_CurrencyYN = "N";
            }


            List<returnDt> rvDt_List = new List<returnDt>();

            try
            {
                string databaseType = "DatabaseType".getSettingsValue();

                string tDate_Str = Server_Date.ToString("dd-MMM-yyyy");


                //starting SP from here..
                string trnCode = "";
                string ac_BrCode = "";
                string BranchCode = "";
                string Nostro_ac = "";

                int a = 0;

                List<trninfotable> @trninfotable_4 = new List<trninfotable>();
                List<selectedtransaction> selectedtrn_5 = new List<selectedtransaction>();



                if (Operation_Type.isNullOrEmpty())
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Invalid Operation type ('{Operation_Type}'). Operation type can not be null. Operation Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }

                sql = $@"SELECT * FROM Operation WHERE Operation_Type = '{Operation_Type}'";
                dt = db.getDt(sql);
                if (dt.hasRow())
                {
                    //Valid Operation Type
                }
                else
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Invalid Operation type ('{Operation_Type}'). Operation Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();
                }

                #region creating selectedtransaction_List

                if (VoucherInfo.Length > 0)
                {
                    int VoucherLocation = 0;
                    int VoucherLength = 0;
                    string VoucherData = "";
                    int VoucherDataLocation = 0;
                    int VoucherDataLength = 0;

                    string VChargeCode = "";
                    string VAccountNo = "";

                    decimal VAmountTK = 0;
                    string Vtrn_code = "";

                    string VoucherBranchCode = "";
                    int VoucherRID = 0;
                    decimal VoucherAmountFC = 0;
                    decimal VoucherFcRate = 0;



                    VoucherLocation = 0;

                    // # 018 , 0024-1440054809 , 11250.00 # 007 , 900394 , 150.00 # 057 , 901474 , 11100.00
                    string[] voucherArray = VoucherInfo.Split('#');

                    foreach (string s in voucherArray)
                    {
                        VChargeCode = "";
                        VAccountNo = "";
                        VAmountTK = 0;
                        Vtrn_code = "";
                        VoucherBranchCode = "";
                        VoucherRID = 0;
                        VoucherAmountFC = 0;
                        VoucherFcRate = 0;


                        if (s.Length > 3)
                        {
                            string[] VoucherValueArray = s.Split(',');
                            if (VoucherValueArray.Length > 0)
                            {
                                VChargeCode = VoucherValueArray[0].Trim();
                            }

                            if (VoucherValueArray.Length > 1)
                            {
                                VAccountNo = VoucherValueArray[1].Trim();
                            }

                            if (VoucherValueArray.Length > 2)
                            {
                                VAmountTK = VoucherValueArray[2].Trim().toDecimal(2);
                            }

                            //if (VoucherValueArray.Length > 3)
                            //{
                            //    Vtrn_code = VoucherValueArray[3].Trim();
                            //}

                            if (VoucherValueArray.Length > 3)
                            {
                                VoucherBranchCode = VoucherValueArray[3].Trim();
                            }

                            if (VoucherValueArray.Length > 4)
                            {
                                VoucherRID = VoucherValueArray[4].Trim().toInt32();
                            }
                            if (VoucherValueArray.Length > 5)
                            {
                                VoucherAmountFC = VoucherValueArray[5].Trim().toDecimal(4);
                            }
                            if (VoucherValueArray.Length > 6)
                            {
                                VoucherFcRate = VoucherValueArray[6].Trim().toDecimal(4);
                            }

                            selectedtransaction trn = new selectedtransaction();
                            trn.ChargeCode = VChargeCode;
                            trn.AccountNo = VAccountNo;
                            trn.AmountTK = VAmountTK;
                            trn.trn_code = Vtrn_code;
                            trn.BranchCode = VoucherBranchCode;
                            trn.RID = VoucherRID;
                            trn.AmountFC = VoucherAmountFC;
                            trn.FCRate = VoucherFcRate;

                            selectedtrn_5.Add(trn);

                        }


                    }

                }

                #endregion


                #region checking Entry User

                if (User_Code <= 0)
                {
                    string msg =
                        string.Format(@"Invalid Entry User Code({0}).", User_Code);


                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Invalid Entry User Code({User_Code}).";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }

                sql = string.Format(@"SELECT * FROM user_login WHERE user_code = {0}", User_Code);
                dt = db.getDt(sql);
                if (dt != null && dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["enabledYN"].toString() != "Y")
                    {
                        returnDt err = new returnDt();
                        err.Transaction_Status = "-3";
                        err.Transaction_Msg = $@"User Code({User_Code}) is not Active.";
                        err.batchno = "";
                        rvDt_List.Add(err);
                        return rvDt_List.ToDataTable();
                    }
                }
                else
                {
                    string msg =
                        string.Format(@"User Code({0}) not found.", User_Code);

                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = msg;
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }



                #endregion

                if (LC_Reference_No.isNullOrEmpty())
                {
                    string msg =
                        string.Format(@"Reference information({0}) is not found.", LC_Reference_No);

                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = msg;
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();
                }

                if (selectedtrn_5 == null || selectedtrn_5.Count <= 0)
                {
                    string msg =
                        string.Format(@"Voucher information is not found.", LC_Reference_No);

                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = msg;
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();
                }

                string LocalCurrency = "";
                decimal mis_earning_fc = 0;

                sql = string.Format(@"select curr_code from parameter_mstr");
                LocalCurrency = db.getValue(sql).toString().Trim();
                if (string.IsNullOrWhiteSpace(LocalCurrency))
                {
                    LocalCurrency = "TK";
                }





                #region Preparing Trn Legs and values >> selectedtransaction_List

                string selectedRIDs = "";
                foreach (selectedtransaction dr in selectedtrn_5)
                {
                    string rid = dr.RID.toString().Trim();
                    if (selectedRIDs.isNullOrEmpty())
                    {
                        selectedRIDs = rid;
                    }
                    else
                    {
                        selectedRIDs = $@"{selectedRIDs},{rid}";
                    }

                }


                sql = string.Format(
                    @"SELECT a.user_code ,a.lc_type_code ,a.Accountno ,a.operation_Type ,a.dr_cr ,a.charge_code ,a.amount_local ,
--a.module ,
a.trn_code ,a.RID ,a.BranchCode ,a.AccountChangeYN ,a.amt_formule ,a.BranchChangeYN ,a.Amount_ChangeYN,
b.cal_sequence ,b.Module ,b.FCYN ,b.charge_code ,b.charge_Name ,b.rep_sequence 
FROM parameter_gl_integration a, view_lc_charge_master b 
WHERE a.charge_code = b.charge_code AND a.operation_Type = '{0}' AND a.RID in ({1})",
                    Operation_Type, selectedRIDs);

                dt = db.getDt(sql);



                foreach (selectedtransaction dr in selectedtrn_5)
                {
                    DataRow[] drs = dt.Select(string.Format(@"RID = '{0}'", dr.RID));
                    if (drs.Length > 0)
                    {
                        dr.AccountName = drs[0]["charge_Name"].toString();
                        dr.AccountModule = drs[0]["Module"].toString();
                        dr.ForeignCurrencyYN = drs[0]["FCYN"].toString();
                        dr.CalSequence = drs[0]["cal_sequence"].toInt32();
                        dr.DrCr = drs[0]["dr_cr"].toString();
                        dr.MinimumAmountTK = drs[0]["amount_local"].toDecimal(2);

                        dr.FCRate = FC_Rate;
                    }
                }

                string GL_RIDs = "";
                string Selected_GL_Accounts = "";
                foreach (selectedtransaction dr in selectedtrn_5)
                {
                    string rid = dr.RID.toString().Trim();
                    string module = dr.AccountModule.toString().Trim();
                    string AccountNo = dr.AccountNo.toString().Trim();
                    if (module.toUpper() == "GL")
                    {
                        if (string.IsNullOrWhiteSpace(GL_RIDs))
                        {
                            GL_RIDs = rid;
                        }
                        else
                        {
                            GL_RIDs = string.Format(@"{0},{1}", GL_RIDs, rid);
                        }

                        if (string.IsNullOrWhiteSpace(Selected_GL_Accounts))
                        {
                            Selected_GL_Accounts = string.Format(@"'{0}'", AccountNo);
                        }
                        else
                        {
                            Selected_GL_Accounts = string.Format(@"{0},'{1}'", Selected_GL_Accounts, AccountNo);
                        }
                    }
                }

                if (!Selected_GL_Accounts.Trim().isNullOrEmpty())
                {
                    sql = string.Format(@"select * from glhead where accountno in ({0})", Selected_GL_Accounts);
                    dt = db.getDt(sql);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (selectedtransaction dr in selectedtrn_5)
                        {
                            string module = dr.AccountModule.toString().Trim();
                            string AccountNo = dr.AccountNo.toString().Trim();

                            if (module.toUpper() == "GL")
                            {
                                foreach (DataRow r in dt.Rows)
                                {
                                    if (r["accountno"].toString().Trim() == AccountNo)
                                    {
                                        string cCode = "";
                                        if (dr.ChargeCode.toString().Trim() == "007")
                                        {
                                            cCode = LocalCurrency;
                                        }
                                        else
                                        {
                                            if (Account_Wise_CurrencyYN == "Y")
                                            {
                                                cCode = r["curr_code"].toString().Trim();
                                            }
                                            else
                                            {
                                                cCode = Curr_Code;
                                            }
                                        }

                                        dr.AccountName = r["account_name"].toString();
                                        dr.CurrencyCode = cCode;
                                    }
                                }
                            }
                        }
                    }
                }


                #endregion


                foreach (selectedtransaction s in selectedtrn_5)
                {
                    s.FCRate = FC_Rate;
                }


                decimal paidAmount = 0; decimal VoucherAmount = 0; decimal IRAmount = 0;
                string DP_AccountAtypeCode = ""; string DP_Account_No = "";
                string AccountCurrCode = "";

                if (LC_Type_Code == "131")
                {
                    sql = $@"SELECT Curr_Code FROM FX_Inward_Remittance_Wage WHERE IR_No = '{LC_Reference_No}'";
                    AccountCurrCode = db.getValue(sql).toString();

                    selectedtrn_5.ToList().ForEach(c => c.AmountFC = (c.AmountTK / c.FCRate).toDecimal(4));

                    if (Operation_Type.In("PMF", "PML"))
                    {
                        sql = $@"SELECT SUM(amount_tk) FROM fe_lc_import_export_trn 
                                WHERE Reference_No = '{LC_Reference_No}' AND Operation_Type = '{Operation_Type}' AND dr_cr = 'CR' AND autotrn_yn = 'N'";
                        paidAmount = db.getValue(sql).toDecimal(2);

                        VoucherAmount = selectedtrn_5.Where(item => item.DrCr == "CR").Sum(item => item.AmountTK).toDecimal(2);

                        sql = $@"SELECT SUM(Amount_TK) FROM FX_Inward_Remittance_Wage WHERE IR_No = '{LC_Reference_No}'";
                        IRAmount = db.getValue(sql).toDecimal(2);

                        if (VoucherAmount > (IRAmount - paidAmount))
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-4";
                            err.Transaction_Msg = $@"Total Paid Amount should not be grater than Remittance Amount. IR Amount({IRAmount}),Paid Amount ({paidAmount})";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                    }

                    if (Operation_Type == "INC")
                    {
                        sql = $@"SELECT  SUM(amount_tk) FROM fe_lc_import_export_trn WHERE Reference_No = '{LC_Reference_No}' AND Operation_Type = '{Operation_Type}' AND dr_cr = 'CR' AND autotrn_yn = 'N'";
                        paidAmount = db.getValue(sql).toDecimal(2);

                        VoucherAmount = selectedtrn_5.Where(item => item.DrCr == "CR").Sum(item => item.AmountTK).toDecimal(2);

                        sql = $@"SELECT SUM(Amount_TK) FROM FX_Inward_Remittance_Wage WHERE IR_No = '{LC_Reference_No}'";
                        IRAmount = db.getValue(sql).toDecimal(2);

                        if (VoucherAmount > (IRAmount - paidAmount))
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-4";
                            err.Transaction_Msg = $@"Total Paid Incentive Amount should not be grater than Remittance Incentive Amount({IRAmount}),Paid Amount ({paidAmount})";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                    }

                    if (Operation_Type == "SD")
                    {
                        DP_Account_No = selectedtrn_5.FirstOrDefault(r => r.ChargeCode == "024" && r.DrCr == "DR").AccountNo;

                        sql = $@"SELECT dbo.ALLTRIM(atype_code) FROM cus_ac_1 WHERE accountno = '{DP_Account_No}'";
                        DP_AccountAtypeCode = db.getValue(sql).toString();

                        sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_group = 'ALLOWED_ATYPE_FOR_ENCASH'";
                        dt = db.getDt(sql);

                        if (dt.hasRow())
                        {
                            DataRow[] drs = dt.Select($@"para_value == '{DP_AccountAtypeCode}'");
                            if (drs.Length <= 0)
                            {
                                returnDt err = new returnDt();
                                err.Transaction_Status = "-4";
                                err.Transaction_Msg = $@"Debit customer account ({DP_Account_No}) atype is not allowed for Encashment. Please Configure Parameter Group (ALLOWED_ATYPE_FOR_ENCASH)";
                                err.batchno = "";
                                rvDt_List.Add(err);
                                return rvDt_List.ToDataTable();
                            }
                        }
                        else
                        {
                            //Debit customer account {' + @DP_Account_No + '} atype is not allowed for Encashment.
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-4";
                            err.Transaction_Msg = $@"Debit customer account ({DP_Account_No}) atype is not allowed for Encashment. Please Configure Parameter Group (ALLOWED_ATYPE_FOR_ENCASH)";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                    }



                }

                if (LC_Type_Code == "132")
                {
                    sql = $@"SELECT Curr_Code FROM FX_Inward_Remittance_Wage WHERE IR_No = '{LC_Reference_No}'";
                    AccountCurrCode = db.getValue(sql).toString();

                    selectedtrn_5.ToList().ForEach(c => c.AmountFC = (c.AmountTK / c.FCRate).toDecimal(4));

                    if (Operation_Type.In("PMF", "PML"))
                    {
                        sql = $@"SELECT SUM(amount_tk) FROM fe_lc_import_export_trn 
                                WHERE Reference_No = '{LC_Reference_No}' AND Operation_Type = '{Operation_Type}' AND dr_cr = 'CR' AND autotrn_yn = 'N'";
                        paidAmount = db.getValue(sql).toDecimal(2);

                        VoucherAmount = selectedtrn_5.Where(item => item.DrCr == "CR").Sum(item => item.AmountTK).toDecimal(2);

                        sql = $@"SELECT SUM(Amount_TK) FROM FX_Inward_Remittance_Wage WHERE IR_No = '{LC_Reference_No}'";
                        IRAmount = db.getValue(sql).toDecimal(2);

                        if (VoucherAmount > (IRAmount - paidAmount))
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-4";
                            err.Transaction_Msg = $@"Total Paid Amount should not be grater than Remittance Amount. IR Amount({IRAmount}),Paid Amount ({paidAmount})";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                    }

                    if (Operation_Type == "INC")
                    {
                        sql = $@"SELECT  SUM(amount_tk) FROM fe_lc_import_export_trn WHERE Reference_No = '{LC_Reference_No}' AND Operation_Type = '{Operation_Type}' AND dr_cr = 'CR' AND autotrn_yn = 'N'";
                        paidAmount = db.getValue(sql).toDecimal(2);

                        VoucherAmount = selectedtrn_5.Where(item => item.DrCr == "CR").Sum(item => item.AmountTK).toDecimal(2);

                        sql = $@"SELECT SUM(Amount_TK) FROM FX_Inward_Remittance_Wage WHERE IR_No = '{LC_Reference_No}'";
                        IRAmount = db.getValue(sql).toDecimal(2);

                        if (VoucherAmount > (IRAmount - paidAmount))
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-4";
                            err.Transaction_Msg = $@"Total Paid Incentive Amount should not be grater than Remittance Incentive Amount({IRAmount}),Paid Amount ({paidAmount})";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                    }

                }




                // Added by Asma Akter DT: 13-July-2020 Check Loan A/C expired or not
                string LN_AccountNo = "";
                DateTime LN_AC_ExpiryDT = DateTime.MinValue;

                #region Checking Loan Account Expire Date
                string dr_Ln_AcNos = string.Join(",", selectedtrn_5.Where(p => p.DrCr == "DR").Select(x => x.AccountNo));

                sql = $@"SELECT  a.accountno,Expiry_dt FROM cus_ac_1 a 
                            WHERE a.accountno in ({dr_Ln_AcNos}) AND a.module='LN' AND a.Expiry_dt < {tDate_Str}";
                dt = db.getDt(sql);

                if (dt.hasRow())
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        DateTime LN_expire_date = dr["Expiry_dt"].toDateTime();
                        string accoutno = dr["accountno"].toString();

                        returnDt err = new returnDt();
                        err.Transaction_Status = "-4";
                        err.Transaction_Msg = $@"Customer Loan Account ({accoutno}) already expired on {LN_expire_date.ToString("dd-MMM-yyyy")}";
                        err.batchno = "";
                        rvDt_List.Add(err);
                        return rvDt_List.ToDataTable();

                    }
                }

                #endregion

                #region Funded Account Status
                string account_close = "";
                string ststus_close = "";

                string all_AcNos = string.Join(",", selectedtrn_5.Select(x => x.AccountNo));

                sql = $@"select a.accountno,a.status FROM cus_ac_1 a
	                    where a.accountno in ({all_AcNos}) AND a.module IN ('DP','LN','NS') and a.status<>'OPERATIVE'";

                dt = db.getDt(sql);

                if (dt.hasRow())
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string accoutno = dr["accountno"].toString();
                        string ac_Status = dr["status"].toString();

                        returnDt err = new returnDt();
                        err.Transaction_Status = "-4";
                        err.Transaction_Msg = $@"This account ({accoutno}) status is ({ac_Status}). transaction failed!";
                        err.batchno = "";
                        rvDt_List.Add(err);
                        return rvDt_List.ToDataTable();
                    }
                }


                #endregion

                #region all Account Validity Check
                foreach (selectedtransaction trn in selectedtrn_5)
                {
                    string vTrn_ACno = trn.AccountName;
                    string vTrnModule = trn.AccountModule;
                    string TrnGL_ACno = "";
                    string TrnDPLN_ACno = "";

                    if (vTrnModule == "GL")
                    {
                        #region Checking GL
                        sql = $@"SELECT * FROM glhead where accountno = '{vTrn_ACno}'";
                        dt = db.getDt(sql);

                        if (dt.hasRow())
                        {
                            //Valid GL number
                        }
                        else
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-3";
                            err.Transaction_Msg = $@"Invaild GL Account ({vTrn_ACno}). transaction failed!";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                        #endregion
                    }
                    else
                    {
                        sql = $@"SELECT * FROM cus_ac_1 where accountno = '{vTrn_ACno}'";
                        dt = db.getDt(sql);

                        if (dt.hasRow())
                        {
                            //Valid Account number
                        }
                        else
                        {
                            returnDt err = new returnDt();
                            err.Transaction_Status = "-3";
                            err.Transaction_Msg = $@"Invaild Account ({vTrn_ACno}). transaction failed!";
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                    }

                }//Checking all account LOOP

                #endregion


                if (FC_Rate.toDecimal(4) <= 0)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Rate should be Grater than zero. Transaction Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }



                // Added by Asma Akter DT: 08-June-2021 Check DR CR amount
                #region 
                decimal totalDRamountFC = 0; decimal totalCRamountFC = 0; decimal totalDRamountTK = 0; decimal totalCRamountTK = 0;

                totalDRamountFC = selectedtrn_5.Where(item => item.DrCr == "DR").Sum(item => item.AmountFC).toDecimal(2);
                totalCRamountFC = selectedtrn_5.Where(item => item.DrCr == "CR").Sum(item => item.AmountFC).toDecimal(2);

                totalDRamountTK = selectedtrn_5.Where(item => item.DrCr == "DR").Sum(item => item.AmountTK).toDecimal(2);
                totalCRamountTK = selectedtrn_5.Where(item => item.DrCr == "CR").Sum(item => item.AmountTK).toDecimal(2);

                totalDRamountFC = (totalDRamountTK / FC_Rate).toDecimal(4);
                totalCRamountFC = (totalCRamountTK / FC_Rate).toDecimal(4);

                if (totalDRamountFC != totalCRamountFC || totalDRamountTK != totalCRamountTK)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Invaild transaction. Dr or Cr amount mismatch!. Transaction Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();
                }

                #endregion


                //-- by Zaman at 19-01-2022

                #region 

                if (totalDRamountTK <= 0 || totalCRamountTK <= 0)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Total Debit And Total Credit should not be Zero. Transaction Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }

                if (selectedtrn_5.Any(r => r.AmountTK.isNullOrEmpty() || r.AmountTK <= 0))
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Amount of a transaction line is Zero. Transaction Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();
                }


                #endregion




                return new dwsp_TF_Transaction().GetDt( dbTrnCon, fMaster, Branch_Code, Server_Date, User_Code, LC_Reference_No,
                                                        LC_Type_Code, module_type, Bill_Ac_No, Amount_FC, Curr_Code,
                                                        FC_Rate, Operation_Type, FCRate_Type, Customer, Bank_Code, VoucherInfo,
                                                        CustomerRemark, AddMoreRemarkYN, Current_FCRate_AppliedYN, Account_Wise_CurrencyYN, "1");



                /*

		EXEC dwsp_TF_Transaction @Branch_Code,@Server_Date,@User_Code,@LC_Reference_No,@LC_Type_Code,@module_type,@Bill_Ac_No,@Amount_FC,
		@Curr_Code,@FC_Rate,@Operation_Type,@FCRate_Type,@Customer,@Bank_Code,@VoucherInfo,@CustomerRemark,@AddMoreRemarkYN,
		@Current_FCRate_AppliedYN,@Account_Wise_CurrencyYN,'1'

                */



            }
            catch (Exception ex)
            {

                throw ex;
            }





            return rvDt_List.ToDataTable();
        }






        class returnDt
        {
            public string Transaction_Status { get; set; } = "";
            public string Transaction_Msg { get; set; } = "";
            public string batchno { get; set; } = "";

        }

        class trninfotable
        {
            public decimal TraceNo { get; set; }
            public string AccountNo { get; set; }
            public string AccountModule { get; set; }
            public string AccountName { get; set; }
            public string DrCr { get; set; }
            public string CurrencyCode { get; set; }
            public string ForeignCurrencyYN { get; set; }
            public decimal AmountFC { get; set; }
            public decimal FCRate { get; set; }
            public decimal AmountTK { get; set; }
            public string ChargeCode { get; set; }
            public decimal ChargePercent { get; set; }
            public decimal MinimumAmountTK { get; set; }
            public int CalSequence { get; set; }
            public string trn_code { get; set; }
            public string BranchCode { get; set; }
            public int RID { get; set; }

        }

        class selectedtransaction
        {
            public decimal TraceNo { get; set; }
            public string AccountNo { get; set; }
            public string AccountModule { get; set; }
            public string AccountName { get; set; }
            public string DrCr { get; set; }
            public string CurrencyCode { get; set; }
            public string ForeignCurrencyYN { get; set; }
            public decimal AmountFC { get; set; }
            public decimal FCRate { get; set; }
            public decimal AmountTK { get; set; }
            public string ChargeCode { get; set; }
            public decimal ChargePercent { get; set; }
            public decimal MinimumAmountTK { get; set; }
            public int CalSequence { get; set; }
            public string trn_code { get; set; }
            public string BranchCode { get; set; }
            public int RID { get; set; }

        }



    }
}
