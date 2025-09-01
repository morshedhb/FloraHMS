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
    public class dwsp_TF_Transaction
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


                int d_User_Code = 0;
                decimal d_FC_Rate = FC_Rate;
                string d_Customer = Customer;
                string d_CustomerRemark = CustomerRemark;
                string d_AddMoreRemarkYN = AddMoreRemarkYN;


                /*
DECLARE @d_User_Code AS INT = @User_Code 
DECLARE @d_FC_Rate AS NUMERIC(8,4) = @FC_Rate
DECLARE @d_Customer AS VARCHAR(10) = @Customer
DECLARE @d_CustomerRemark AS VARCHAR(300) = @CustomerRemark
DECLARE @d_AddMoreRemarkYN AS CHAR(1) = @AddMoreRemarkYN
                 */

                //starting SP from here..
                string trnCode = "";
                string ac_BrCode = "";
                string BranchCode = "";
                string Nostro_ac = "";

                int a = 0;

                List<trninfotable> trninfotable_4 = new List<trninfotable>();
                List<selectedtransaction> selectedtrn_5 = new List<selectedtransaction>();

                #region creating selectedtrn_5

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





                #region Preparing Trn Legs and values >> selectedtrn_5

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


                //This block is a replica from with remarks sp. this will check only when this sp called directly for Save/Update SP
                if (ActionType == "2")
                {
                    string LN_AccountNo = "";
                    DateTime LN_AC_ExpiryDT = DateTime.MinValue;

                    /*
                    string ln_ac_numbers = "";

                    foreach (selectedtransaction t in selectedtrn_5)
                    {
                        if(ln_ac_numbers.isNullOrEmpty())
                        {
                            ln_ac_numbers = t.AccountNo.Trim();
                        }
                        else
                        {
                            ln_ac_numbers = $@"{ln_ac_numbers},{t.AccountNo.Trim()}";
                        }
                    }
                    */

                    #region Checking Loan Account Expire Date
                    //string dr_Ln_AcNos = string.Join(",", selectedtrn_5.Where(p => p.DrCr == "DR").Select(x => x.AccountNo));

                    string dr_Ln_AcNos = string.Join(",", selectedtrn_5.Where(p => p.DrCr == "DR").Select(x => string.Format("'{0}'", x.AccountNo)));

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

                    //string all_AcNos = string.Join(",", selectedtrn_5.Select(x => x.AccountNo));
                    string all_AcNos = string.Join(",", selectedtrn_5.Select(x => string.Format("'{0}'", x.AccountNo)));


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


                }// end of >> if (ActionType == "2")


                //--by Zaman at 19 - 01 - 2022

                if(FC_Rate.toDecimal(4) <= 0)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Rate should be Grater than zero. Transaction Failed !!";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }





                int BatchNumber = 0;
                string BatchNo = "", BatchPart = "";
                decimal TraceNo = 0;
                int TrnCount = 0;

                string Lc_type_Name = "", Remarks = "", Operation_Name = "", Ctrl_no = "";
                string CustomerName = "", Cus_AC_Module = "", Cus_AC_Curr_Code = "";
                decimal DrawableBalance = 0, Cus_FC_Rate = 0;
                decimal TotalAmount = 0, DR_Amount = 0, CR_Amount = 0, Trn_Amount = 0;
                string CIBTFCBankCode = "", ABPPADNo = "";
                DateTime Ref_Date = DateTime.MinValue;
                string PAD_ABP_No = "";
                decimal tt_od_rate = 0, m_fcrate = 0, margin_amt = 0, OD_Sight_rate = 0;
                string SG_BranchCode = "", BG_Remarks = "", CommonRemarks = "";


                Ref_Date = Server_Date;
                CommonRemarks = CustomerRemark;


                int florabank_ID = 0;
                string Pmodule = "";


                sql = string.Format(@"select florabank_ID from parameter_mstr");
                florabank_ID = db.getValue(sql).toInt32();


                if (LC_Type_Code.In("01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12", "13", "14",
                        "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "99") &&
                    module_type == "LC")
                {
                    if (!Operation_Type.In("I", "D", "A", "IM", "DM"))
                    {
                        sql = string.Format(@"select Reim_Bank_code from fe_lc_open_cash where LC_No = '{0}' ", LC_Reference_No);
                        CIBTFCBankCode = db.getValue(sql).toString().Trim();
                    }
                }




                // for PAD (CASH/BTB)

                #region forPAD

                if (LC_Type_Code.In("30", "35") && module_type == "BILL")
                {
                    ABPPADNo = Bill_Ac_No;

                    if (florabank_ID == 2)
                    {
                        sql = string.Format(@"select * from fe_lc_open_pad  
		                        where branch_code='{0}' and lc_type_code='{1}' and Accountno= '{2}'", Branch_Code, LC_Type_Code, Bill_Ac_No);

                        dt = db.getDt(sql);

                        if (Operation_Type == "O")
                        {
                            Ref_Date = Server_Date;
                        }

                        tt_od_rate = dt.Rows[0]["TT_OD_rate"].toDecimal(4);
                        if(tt_od_rate <= 0)
                        {
                            tt_od_rate = 1;
                        }
                        CustomerRemark = string.Format(@"{0} LC NO. {1}, {2}", dt.Rows[0]["nostro_ac"].toString(),
                            dt.Rows[0]["LC_No"].toString(), CommonRemarks);

                    }

                    else
                    {
                        //if (florabank_ID.In(5, 6, 8))//comment by Asma Akter for SBAC 09Feb2021
                        if (florabank_ID.In(5, 8))
                        {
                            sql = string.Format(@"select * from fe_lc_open_pad  
		                        where branch_code='{0}' and lc_type_code='{1}' and Accountno= '{2}'", Branch_Code, LC_Type_Code, Bill_Ac_No);

                            dt = db.getDt(sql);

                            if (Operation_Type == "O")
                            {
                                Ref_Date = dt.Rows[0]["interest_apply_dt"].toDateTime();
                            }
                            else
                            {
                                Ref_Date = Server_Date;
                            }

                            tt_od_rate = dt.Rows[0]["TT_OD_rate"].toDecimal(4);
                            if (tt_od_rate <= 0)
                            {
                                tt_od_rate = 1;
                            }

                            CustomerRemark = string.Format(@"{0} LC NO. {1}", dt.Rows[0]["nostro_ac"].toString(),
                                dt.Rows[0]["LC_No"].toString());
                        }
                        else
                        {
                            sql = string.Format(@"select * from fe_lc_open_pad  
		                        where branch_code='{0}' and lc_type_code='{1}' and Accountno= '{2}'", Branch_Code, LC_Type_Code, Bill_Ac_No);

                            dt = db.getDt(sql);

                            if (Operation_Type == "O")
                            {
                                Ref_Date = dt.Rows[0]["Negotation_date"].toDateTime();
                            }
                            else
                            {
                                Ref_Date = Server_Date;
                            }

                            tt_od_rate = dt.Rows[0]["TT_OD_rate"].toDecimal(4);
                            if (tt_od_rate <= 0)
                            {
                                tt_od_rate = 1;
                            }

                            CustomerRemark = string.Format(@"{0} LC NO. {1}", dt.Rows[0]["nostro_ac"].toString(),
                                dt.Rows[0]["LC_No"].toString());
                        }

                    }

                    if (florabank_ID == 6)
                    {
                        Ref_Date = Server_Date;
                    }
                }


                #endregion


                #region FDBC LDBC FBU

                if (LC_Type_Code.In("20", "22", "70") && module_type == "BILL")
                {
                    if (florabank_ID == 2)
                    {
                        tt_od_rate = d_FC_Rate;
                    }
                    else
                    {
                        sql = string.Format(@"select * from fe_lc_open_bill_common   
		                        where Branch_code='{0}' and lc_type_code='{1}' and bill_no_acno='{2}'", Branch_Code, LC_Type_Code, Bill_Ac_No);

                        dt = db.getDt(sql);

                        CIBTFCBankCode = dt.Rows[0]["reim_bank_code"].toString().Trim();
                        tt_od_rate = dt.Rows[0]["realised_rate"].toString().Trim().toDecimal(2);
                        OD_Sight_rate = dt.Rows[0]["OD_Sight_Rate"].toString().Trim().toDecimal(2);

                    }
                }


                #endregion

                #region Bank Guarantee

                //if (LC_Type_Code.In("201", "202", "203", "204", "205", "206", "207", "208", "209") && module_type == "BG")
                if (module_type == "BG")
                {
                    if (Operation_Type.In("O", "R"))
                    {
                        sql = string.Format(
                            @"SELECT b.sub_head_name FROM gl_sub_head_mstr b, FE_bank_guarantee_issue_reg a 
                            WHERE a.customer = b.Customer AND a.Branch_code ='{0}' and a.BG_no='{1}' and a.status='OPERATIVE'",
                            Branch_Code, Bill_Ac_No);

                        dt = db.getDt(sql);

                        BG_Remarks = string.Format(@"Margin against BG No. {0}, Client Name: {1}", Bill_Ac_No,
                            dt.Rows[0]["sub_head_name"].toString().Trim());
                    }

                    if (Operation_Type.In("CH"))
                    {
                        sql = string.Format(
                            @"SELECT b.sub_head_name FROM gl_sub_head_mstr b, FE_bank_guarantee_issue_reg a 
                            WHERE a.customer = b.Customer AND a.Branch_code ='{0}' and a.BG_no='{1}' and a.status='OPERATIVE'",
                            Branch_Code, Bill_Ac_No);

                        dt = db.getDt(sql);

                        BG_Remarks = string.Format(@"Charge against issuance of Bg No. {0}, Client Name: {1}", Bill_Ac_No,
                            dt.Rows[0]["sub_head_name"].toString().Trim());
                    }

                }

                #endregion Bank Guarantee

                #region FDBP LDBP CAD
                //FDBP LDBP CAD

                if (LC_Type_Code.In("60", "62", "63", "80", "90") && module_type == "BILL")
                {
                    //if (florabank_ID.In(5, 6, 8, 10))
                    if (florabank_ID.In(4, 5, 8, 10))//BKB/JBL/SBAC/SMBL/NCC
                    {
                        sql = string.Format(@"select * from fe_lc_open_bill_loan   
		where Branch_code='{0}' and lc_type_code='{1}' and bill_no_acno='{2}'", Branch_Code, LC_Type_Code, Bill_Ac_No);

                        dt = db.getDt(sql);


                        if (Operation_Type == "O")
                        {
                            Ref_Date = dt.Rows[0]["interest_apply_dt"].toDateTime();
                        }
                        else
                        {
                            Ref_Date = Server_Date;
                        }


                        CIBTFCBankCode = dt.Rows[0]["reim_bank_code"].toString().Trim();
                        tt_od_rate = dt.Rows[0]["realised_rate"].toString().Trim().toDecimal(2);
                        OD_Sight_rate = dt.Rows[0]["OD_Sight_Rate"].toString().Trim().toDecimal(2);

                    }
                    else
                    {
                        sql = string.Format(@"select * from fe_lc_open_bill_loan   
		where Branch_code='{0}' and lc_type_code='{1}' and bill_no_acno='{2}'", Branch_Code, LC_Type_Code, Bill_Ac_No);

                        dt = db.getDt(sql);

                        CIBTFCBankCode = dt.Rows[0]["reim_bank_code"].toString().Trim();
                        tt_od_rate = dt.Rows[0]["realised_rate"].toString().Trim().toDecimal(2);
                        OD_Sight_rate = dt.Rows[0]["OD_Sight_Rate"].toString().Trim().toDecimal(2);

                    }


                    if (florabank_ID == 6)
                    {
                        Ref_Date = Server_Date;
                    }


                    if (OD_Sight_rate <= 0)
                    {
                        OD_Sight_rate = d_FC_Rate;
                    }

                }//End FDBP LDBP CAD

                #endregion FDBP LDBP CAD

                #region ABP
                //ABP 
                if (LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59") && module_type == "ACCE")
                {
                    sql = string.Format(@"select TT_OD_rate,misc_earning_fc,nostro_ac,BTB_LC_No from fe_lc_open_abp  
	where Branch_code = '{0}' and lc_type_code = '{1}' and ABP_No = '{2}' and status='OPERATIVE'", Branch_Code, LC_Type_Code, Bill_Ac_No);

                    dt = db.getDt(sql);

                    tt_od_rate = dt.Rows[0]["TT_OD_rate"].toDecimal(4);
                    mis_earning_fc = dt.Rows[0]["misc_earning_fc"].toDecimal(4);
                    CustomerRemark = string.Format(@"{0} LC NO. {1}, {2}", dt.Rows[0]["nostro_ac"].toString(), dt.Rows[0]["BTB_LC_No"].toString(), CommonRemarks);

                    sql = string.Format(
                        @"select rate,amount_of_margin from fe_lc_open_cash_detail where lc_no='{0}' and branch_code='{1}'", LC_Reference_No, Branch_Code);
                    dt = db.getDt(sql);

                    m_fcrate = dt.Rows[0]["rate"].toDecimal(4);
                    margin_amt = (dt.Rows[0]["amount_of_margin"].toDecimal(4) / m_fcrate);

                }

                #endregion ABP

                #region Outward Remittance
                //Outward Remittance
                if (LC_Type_Code == "92" && module_type == "BILL")
                {
                    /* Comment by Asma Akter 09/July/2020 
                    sql = string.Format(
                        @"select * from fe_Outward_Remittance where lcaf_no='{0}' and Branch_code='{1}'", LC_Reference_No, Branch_Code);
                     */
                    sql = string.Format(
                        @"select tt_rate from fe_Outward_Remittance where lcaf_no='{0}' and Branch_code='{1}'", Bill_Ac_No, Branch_Code);
                    dt = db.getDt(sql);

                    if (dt.hasRow())
                    {
                        tt_od_rate = dt.Rows[0]["tt_rate"].toDecimal(4);
                    }
                    else
                    {
                        tt_od_rate = 0;
                    }

                }

                #endregion




                #region Inward Remittance

                if (LC_Type_Code == "93" && module_type == "BILL")
                {
                    //add by Asma Akter dt: 11Mar2021

                    sql = $@"select rate from fe_Inward_Remittance where IRM_No='{Bill_Ac_No}' and branch_code='{Branch_Code}'";
                    dt = db.getDt(sql);

                    if (dt.hasRow())
                    {
                        tt_od_rate = dt.Rows[0]["rate"].toDecimal(4);
                    }
                    else
                    {
                        tt_od_rate = 0;
                    }

                }


                #endregion Inward Remittance


                #region LIM, Other Loan(Time Loan)  
                //LIM, Other Loan(Time Loan)  
                if (LC_Type_Code.In("45", "95") && module_type == "BILL")
                {
                    sql = string.Format(
                        @"select Offset_loan_NO from Cus_Ac_Lim_Ltr_Sod  
	where Branch_Code ='{0}' and lc_type_code='{1}' and Accountno='{2}'", Branch_Code, LC_Type_Code, Bill_Ac_No);
                    dt = db.getDt(sql);

                    ABPPADNo = dt.Rows[0]["Offset_loan_NO"].toString().Trim();

                    sql = string.Format(@"select branch_code from fe_lc_open_shipping_guarantee where sg_no='{0}'", ABPPADNo.Trim());
                    dt = db.getDt(sql);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        SG_BranchCode = dt.Rows[0]["branch_code"].toString().Trim();
                    }


                    if (string.IsNullOrWhiteSpace(SG_BranchCode))
                    {
                        SG_BranchCode = Branch_Code;
                    }
                }

                if (LC_Type_Code.In("95") && module_type == "BILL")
                {
                    sql = $@"SELECT para_value para_value FROM FX_Common_parameter WHERE para_id = 'LTR_Transaction_FC_rate'";
                    string para_value = db.getValue(sql).toString();
                    if (para_value == "LTR_FC_Rate")
                    {
                        sql = $@"select ltr_rate from Cus_Ac_Lim_Ltr_Sod 
                                where Branch_Code ='{Branch_Code}' and lc_type_code='{LC_Type_Code}' and Accountno='{Bill_Ac_No}'";

                        d_FC_Rate = db.getValue(sql).toDecimal(4);

                    }
                    else
                    {
                        sql = $@"select Offset_loan_FcRate from Cus_Ac_Lim_Ltr_Sod  
			                    where Branch_Code ='{Branch_Code}' and lc_type_code='{LC_Type_Code}' and Accountno='{Bill_Ac_No}'";

                        d_FC_Rate = db.getValue(sql).toDecimal(4);
                    }
                }


                #endregion


                #region Other Income

                //Other Income
                if (LC_Type_Code == "84" && module_type == "OM")
                {
                    sql = string.Format(@"select dr_accountno from fe_lc_Other_Income  
	                                where Branch_Code ='{1}' and ref_no='{0}'", LC_Reference_No, Branch_Code);
                    ABPPADNo = db.getValue(sql).toString();
                }


                #endregion


                #region Customer Remarks


                CustomerRemark = CustomerRemark.Trim();
                Remarks = "";
                string tempString = "";

                if (CustomerRemark.Length > 0 || CustomerRemark.Length == 0 || AddMoreRemarkYN.toString() == "Y")
                {
                    sql = string.Format(@"select sub_head_name from gl_sub_head_mstr where customer= '{0}'", Customer);
                    CustomerName = db.getValue(sql).toString().Trim();

                    sql = string.Format(@"select Lc_type from lc_type_code where lc_type_code= '{0}'", LC_Type_Code);
                    Lc_type_Name = db.getValue(sql).toString().Trim();

                    sql = string.Format(@"select * from operation where Operation_Type= '{0}'", Operation_Type);
                    dt = db.getDt(sql);


                    if (Operation_Type.In("I", "D"))
                    {
                        Operation_Name = dt.Rows[0]["Operation_Name"].toString().Trim() + " Amend. Charge";
                    }
                    else
                    {
                        Operation_Name = dt.Rows[0]["Operation_Name"].toString().Trim() + " ";
                    }


                    sql = string.Format(@"select control_no from fe_Inward_Remittance where irm_no = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        Ctrl_no = tempString;
                    }

                    sql = string.Format(
                        @"select control_no from fe_lc_open_bill_common a,Fe_LC_Open_master b where a.master_lc_no=b.master_lc_no and a.bill_no_acno = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        Ctrl_no = tempString;
                    }

                    sql = string.Format(
                        @"select control_no from fe_lc_open_bill_loan a,Fe_LC_Open_master b where a.master_lc_no=b.master_lc_no and a.bill_no_acno = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        Ctrl_no = tempString;
                    }

                    sql = string.Format(
                        @"select control_no from fe_lc_open_pad a,fe_lc_open_cash b where a.lc_no=b.lc_no and accountno = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        Ctrl_no = tempString;
                    }

                    sql = string.Format(
                        @"select control_no from fe_lc_open_abp a,fe_lc_open_cash b where a.btb_lc_no=b.lc_no and abp_no = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        Ctrl_no = tempString;
                    }

                    sql = string.Format(@"select control_no from fe_lc_open_packing_credit where accountno = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        Ctrl_no = tempString;
                    }


                    sql = string.Format(
                        @"select accountno from fe_lc_open_pad a,fe_lc_open_cash b where a.lc_no=b.lc_no and accountno = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        PAD_ABP_No = tempString;
                    }

                    sql = string.Format(
                        @"select abp_no from fe_lc_open_abp a,fe_lc_open_cash b where a.btb_lc_no=b.lc_no and abp_no = '{0}'",
                        Bill_Ac_No);
                    tempString = db.getValue(sql).toString().Trim();
                    if (!string.IsNullOrWhiteSpace(tempString))
                    {
                        PAD_ABP_No = tempString;
                    }

                    if (Ctrl_no.Length > 0)
                    {
                        Remarks = Ctrl_no;
                    }
                    else
                    {
                        if (Operation_Type.In("SD", "EX"))
                        {
                            Remarks = string.Format(@"Ref. No-{0}", Bill_Ac_No);
                        }
                        else
                        {
                            Remarks = string.Format(@"Ref. No-{0}", LC_Reference_No);
                        }

                        Lc_type_Name = string.Format(@"{0}, {1}", Lc_type_Name, Operation_Name);
                    }
                }

                tempString = "";
                if (CustomerRemark.Length >= 20 && Remarks == CustomerRemark.Substring(0, 20))
                {
                    //Remarks = string.Format(@"{0},",Remarks)

                    if (CustomerRemark.Length > 0)
                    {
                        if (Remarks == CustomerRemark)
                        {
                            tempString = "";
                        }
                        else
                        {
                            try
                            {
                                tempString = CustomerRemark.Substring(21, 300);
                            }
                            catch (Exception ex) { }

                        }

                        tempString += " ";
                    }
                    else
                    {
                        tempString = "";
                    }

                    Remarks += tempString;
                }
                else
                {
                    if (CustomerRemark.Length > 0)
                    {
                        if (Remarks == CustomerRemark)
                        {
                            tempString = "";
                        }
                        else
                        {
                            tempString = CustomerRemark;
                        }

                        tempString += " ";
                    }
                    else
                    {
                        tempString = "";
                    }

                    Remarks += tempString;

                }



                #endregion


                //Find FC Rate for Bill  
                if (Current_FCRate_AppliedYN == "Y")
                {
                    sql = string.Format(@"select * from parameter_currency where curr_code = '{0}'", Curr_Code);
                    dt = db.getDt(sql);

                    if (FCRate_Type.In("tt_od", "bc", "tt_clean", "tt_document", "od_sight", "od_transfer"))
                    {
                        d_FC_Rate = dt.Rows[0][FCRate_Type].toDecimal(4);
                    }

                }


                #region FC Rate

                #region commented by Zaman at 10-03-2022 for implementing rate of every TRN leg


                //               string RateAdjustment = "";
                //               decimal ExchangeEarning = 0;

                //               sql = string.Format(@"select rate_adjustment from parameter_operation_wise_rate  
                //where lc_type_code='{0}' and operation_Type = '{1}'", LC_Type_Code, Operation_Type);

                //               RateAdjustment = db.getValue(sql).toString();

                //               sql = string.Format(@"select exchange_gain_percent  
                //from parameter_commission_rate   
                //where lc_type_code = '{0}'", LC_Type_Code);

                //               ExchangeEarning = db.getValue(sql).toString().toDecimal(2);

                //               RateAdjustment = RateAdjustment.Trim();

                //               if (RateAdjustment.Length > 0)
                //               {
                //                   foreach (selectedtransaction dr in selectedtrn_5)
                //                   {
                //                       dr.FCRate = FC_Rate;
                //                   }
                //               }
                //               else
                //               {
                //                   foreach (selectedtransaction dr in selectedtrn_5)
                //                   {
                //                       dr.FCRate = FC_Rate;
                //                   }

                //                   //DataRow[] drs1 = selectedtransaction.Select("ChargeCode = '007'");

                //                   var drs1 = selectedtrn_5.Where(r => r.ChargeCode == "007").ToList();

                //                   if (drs1.Count > 0)
                //                   {
                //                       foreach (selectedtransaction dr in selectedtrn_5)
                //                       {
                //                           if (dr.ChargeCode.toString().In("018", "021", "022", "038", "039", "020"))
                //                           {
                //                               dr.FCRate = FC_Rate;
                //                           }
                //                           else if (dr.ChargeCode.toString() == "007")
                //                           {
                //                               dr.FCRate = 1;
                //                           }
                //                           else if (dr.ChargeCode.toString().In("053", "057"))
                //                           {
                //                               dr.FCRate = tt_od_rate;
                //                           }
                //                           else
                //                           {
                //                               dr.FCRate = FC_Rate;
                //                           }
                //                       }


                //                       if (!string.IsNullOrWhiteSpace(RateAdjustment) && RateAdjustment.Length > 0)
                //                       {
                //                           if (Operation_Type.In("O", "OOBR"))
                //                           {
                //                               if (RateAdjustment == "-")
                //                               {
                //                                   FC_Rate = ((FC_Rate + "0.01".toDecimal(4)) * ExchangeEarning).toDecimal(4);
                //                               }
                //                               else
                //                               {
                //                                   FC_Rate = ((FC_Rate + "-0.01".toDecimal(4)) * ExchangeEarning).toDecimal(4);
                //                               }
                //                           }
                //                       }

                //                   }
                //                   else
                //                   {
                //                       tt_od_rate = FC_Rate;
                //                   }
                //               }


                #endregion


                string RateAdjustment = "";
                decimal ExchangeEarning = 0;

                sql = $@"select rate_adjustment from parameter_operation_wise_rate where lc_type_code='{LC_Type_Code}' and operation_Type='{Operation_Type}'";
                dt = db.getDt(sql);
                if(dt.hasRow())
                {
                    RateAdjustment = dt.Rows[0][0].toString();
                }

                sql = $@"select exchange_gain_percent  
	                        from parameter_commission_rate   
	                        where lc_type_code='{LC_Type_Code}'";
                dt = db.getDt(sql);
                if(dt.hasRow())
                {
                    ExchangeEarning = dt.Rows[0][0].toDecimal(4);
                }

                if(!RateAdjustment.isNullOrEmpty())
                {
                    //selectedtrn_5.ForEach(r => r.FCRate = d_FC_Rate);

                    selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0).ToList().ForEach(l => l.FCRate = d_FC_Rate);
                }
                else
                {
                    selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0).ToList().ForEach(l => l.FCRate = d_FC_Rate);

                    if(selectedtrn_5.Any(r=>r.ChargeCode == "007"))
                    {
                        selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0 && r.ChargeCode.In("018", "021", "022", "038", "039")).ToList().ForEach(l => l.FCRate = d_FC_Rate);
                        selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0 && r.ChargeCode.In("007")).ToList().ForEach(l => l.FCRate = 1);
                        selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0 && r.ChargeCode.In("053", "057")).ToList().ForEach(l => l.FCRate = tt_od_rate);
                        selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0 && r.ChargeCode.In("020")).ToList().ForEach(l => l.FCRate = d_FC_Rate);

                        selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0 && !r.ChargeCode.In("018", "021", "022", "038", "039", "007", "053", "057", "020")).ToList().ForEach(l => l.FCRate = d_FC_Rate);
                    }

                    else
                    {
                        tt_od_rate = d_FC_Rate;
                    }


                }


                #endregion








                #region TRN Assign Branch for LC

                int Transaction_Status = 0;
                string Transaction_MSG = "", trn_assign_branch = "";

                if (LC_Type_Code.In("01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12", "13", "14",
                        "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "99") &&
                    module_type == "LC")
                {
                    sql = string.Format(@"select * from view_trn_wise_br_assign where lc_no = '{0}'", LC_Reference_No);
                    dt = db.getDt(sql);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        sql = string.Format(@"select trn_assign_branch from view_trn_wise_br_assign where lc_no='{0}'", LC_Reference_No);
                        trn_assign_branch = db.getValue(sql).toString().Trim();

                        if (string.IsNullOrWhiteSpace(trn_assign_branch.Trim()))
                        {
                            trn_assign_branch = Branch_Code;
                        }

                    }
                }
                else
                {
                    sql = string.Format(
                        @"select * from view_trn_wise_br_assign_2 where lc_no='{0}' and accountno='{1}'",
                        LC_Reference_No, Bill_Ac_No);
                    dt = db.getDt(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        sql = string.Format(
                            @"select trn_assign_branch from view_trn_wise_br_assign_2 where lc_no='{0}' and accountno='{1}'", LC_Reference_No, Bill_Ac_No);
                        trn_assign_branch = db.getValue(sql).toString().Trim();

                        if (string.IsNullOrWhiteSpace(trn_assign_branch.Trim()))
                        {
                            trn_assign_branch = Branch_Code;
                        }

                    }
                }


                #endregion

                #region Creating Batch No

                sql = $@"exec fe_batchno '{LC_Type_Code}','{module_type}','{tDate_Str}',''";
                dt = db.getDt(sql);
                if (dt.hasRow())
                {
                    BatchPart = dt.Rows[0]["Batch_Part"].toString();
                }
                else
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-2";
                    err.Transaction_Msg = $@"Cannot assign batch part";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }


                if (databaseType == "ORACLE")
                {
                    sql = $@"exec florabank_online.SP_traceno_batch '{Branch_Code}','{tDate_Str}','','Y'";
                }
                else
                {
                    sql = $@"exec florabank_online.dbo.SP_traceno_batch '{Branch_Code}','{tDate_Str}','','Y'";
                }

                dt = db.getDt(sql);

                if (dt.hasRow())
                {
                    BatchNumber = dt.Rows[0][0].toInt32();
                }
                else
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-2";
                    err.Transaction_Msg = $@"Cannot assign batchno";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }



                BatchNo = BatchPart + BatchNumber.toString();
                TraceNo = 0;



                #endregion


                decimal TTODRate = 0;


                #region Checking ABP payment

                //Added by zaman at 26-08-2018 for cheacking allowed payment amount of ABP payment voucher

                foreach (selectedtransaction s in selectedtrn_5)
                {
                    trninfotable t = new trninfotable();

                    t.TraceNo = s.TraceNo;
                    t.AccountNo = s.AccountNo;
                    t.AccountModule = s.AccountModule;
                    t.AccountName = s.AccountName;
                    t.DrCr = s.DrCr;
                    t.CurrencyCode = s.CurrencyCode;
                    t.ForeignCurrencyYN = s.ForeignCurrencyYN;
                    t.AmountFC = s.AmountFC;
                    t.FCRate = s.FCRate;
                    t.AmountTK = s.AmountTK;
                    t.ChargeCode = s.ChargeCode;
                    t.ChargePercent = s.ChargePercent;
                    t.MinimumAmountTK = s.MinimumAmountTK;
                    t.CalSequence = s.CalSequence;
                    t.trn_code = s.trn_code;
                    t.BranchCode = s.BranchCode;
                    t.RID = s.RID;

                    trninfotable_4.Add(t);
                }



                if (LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59") &&
                    Operation_Type.In("PMF", "PML"))
                {

                    //trninfotable = selectedtransaction.Copy();
                    TTODRate = d_FC_Rate;

                    //zaman 10-03-2022
                    #region commented
                    /*
                    foreach (trninfotable dr in trninfotable_4)
                    {
                        decimal amtTk = dr.AmountTK.toDecimal(2);
                        decimal tempFCRate = dr.FCRate.toDecimal(4);
                        if (LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59") &&
                            Operation_Type.In("PMF", "PML") &&
                            dr.ChargeCode.toString().In("001", "053", "057", "044") && dr.DrCr.toString() == "CR")
                        {
                            dr.AmountFC = (amtTk / TTODRate).toDecimal(4);
                            dr.FCRate = TTODRate;
                        }
                        else
                        {
                            dr.AmountFC = (amtTk / tempFCRate).toDecimal(4);
                        }
                    }
                    */
                    #endregion





                    //New code start 10 - 03 - 2022

                    if (LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59") &&
                        Operation_Type.In("PMF", "PML"))
                    {
//selectedtrn_5.Where(r => r.FCRate.toDecimal(4) <= 0 && !r.ChargeCode.In("018", "021", "022", "038", "039", "007", "053", "057", "020")).ToList().ForEach(l => l.FCRate = d_FC_Rate);

                        if(trninfotable_4.Any(r=>r.ChargeCode.In("001", "053", "057", "044") && r.DrCr == "CR"))
                        {

                            trninfotable_4.Where(r => r.ChargeCode.In("001", "053", "057", "044") && r.DrCr == "CR" && r.AmountFC.toDecimal(4) <= 0).ToList().ForEach(l => l.AmountFC = (l.AmountTK / TTODRate).toDecimal(4));
                            trninfotable_4.Where(r => r.ChargeCode.In("001", "053", "057", "044") && r.DrCr == "CR" && r.AmountFC.toDecimal(4) <= 0).ToList().ForEach(l => l.FCRate = TTODRate);
                        }
                        else
                        {
                            trninfotable_4.Where(r => !r.ChargeCode.In("001", "053", "057", "044") && r.DrCr != "CR" && r.AmountFC.toDecimal(4) <= 0).ToList().ForEach(l => l.AmountFC = 0);
                            //trninfotable_4.Where(r => !r.ChargeCode.In("001", "053", "057", "044") && r.DrCr != "CR" && r.AmountFC.toDecimal(4) <= 0).ToList().ForEach(l => l.FCRate = FCRate);
                        }




                    }




                        //New code End 10 - 03 - 2022








                        decimal AbpPaidAmtFC = 0, TrnAmtFc = 0, AbpAmountFc = 0, AbpAllowedFc = 0, AbpInterestAmtFC = 0;
                    int AbpInterestAmountAllowedPercent = 0;
                    decimal AllowedAbpInterestAmt = 0;

                    if (databaseType == "ORACLE")
                    {
                        sql = string.Format(@"select wfn_getAbpPaidAmtFc('{0}') PaidAmt from dual", Bill_Ac_No);
                    }
                    else
                    {
                        sql = string.Format(@"select dbo.wfn_getAbpPaidAmtFc('{0}') PaidAmt", Bill_Ac_No);
                    }

                    AbpPaidAmtFC = db.getValue(sql).toDecimal(4);

                    TrnAmtFc = trninfotable_4.AsEnumerable()
                        .Where(y => y.DrCr == "DR")
                        .Sum(x => x.AmountFC.toDecimal(4)).toDecimal(4);

                    sql = string.Format(@"select * FROM Fe_lc_open_ABP WHERE ABP_No = '{0}'", Bill_Ac_No);
                    dt = db.getDt(sql);

                    AbpAmountFc = dt.Rows[0]["Amount_Fc"].toDecimal(4);
                    AbpInterestAmtFC = dt.Rows[0]["interest_amt_fc"].toDecimal(4);

                    sql = string.Format(
                        @"select para_value FROM FX_Common_parameter WHERE para_id = 'AbpInterestAmtAllowedPercent'");

                    AbpInterestAmountAllowedPercent = db.getValue(sql).toInt32();

                    if (AbpInterestAmountAllowedPercent > 0)
                    {
                        AllowedAbpInterestAmt = AbpAmountFc.toDecimal(4) *
                                                (AbpInterestAmountAllowedPercent.toDecimal(2) / "100.00".toDecimal(2))
                                                .toDecimal(4);
                    }
                    else
                    {
                        AllowedAbpInterestAmt = 0;
                    }

                    if (AbpInterestAmtFC > AllowedAbpInterestAmt)
                    {
                        Transaction_Status = -3;
                        Transaction_MSG = string.Format(@"Interest Amount FC( {0} ) is grater than max allowed Interest amount ( {1} ). Operation Failed !", AbpInterestAmtFC, AllowedAbpInterestAmt);

                        returnDt err = new returnDt();
                        err.Transaction_Status = "-3";
                        err.Transaction_Msg = Transaction_MSG;
                        err.batchno = "";
                        rvDt_List.Add(err);
                        return rvDt_List.ToDataTable();

                    }

                    AbpAllowedFc = AbpAmountFc - AbpPaidAmtFC + AbpInterestAmtFC;

                    if (TrnAmtFc > AbpAllowedFc)
                    {
                        Transaction_Status = -3;
                        Transaction_MSG =
                            String.Format(
                                @"Transaction Amount FC( {0} ) is grater than allowed amount ( {1} ). Already paid ABP amount( {2} ). Operation Failed !",
                                TrnAmtFc, AbpAllowedFc, AbpPaidAmtFC);

                        returnDt err = new returnDt();
                        err.Transaction_Status = "-3";
                        err.Transaction_Msg = Transaction_MSG;
                        err.batchno = "";
                        rvDt_List.Add(err);
                        return rvDt_List.ToDataTable();
                    }
                }

                #endregion


                if (LC_Type_Code.In("20", "70") &&
                    (Operation_Type.In("PMF", "PML") || (Operation_Type.In("RT") && florabank_ID == 10)) &&
                    module_type == "BILL")
                {
                    //trninfotable.Rows.Clear();
                    //trninfotable = selectedtransaction.Copy();

                    foreach (trninfotable dr in trninfotable_4)
                    {
                        dr.AmountFC = (dr.AmountTK.toDecimal(2) / dr.FCRate.toDecimal(2)).toDecimal(4);
                    }

                    decimal TotalRealisedAmount = 0, PaymentAmountFC = 0;

                    sql = string.Format(@"select realised_amt FROM fe_lc_open_bill_common WHERE bill_no_acno = '{0}'",
                        Bill_Ac_No);
                    TotalRealisedAmount = db.getValue(sql).toDecimal(4);

                    PaymentAmountFC = trninfotable_4.AsEnumerable()
                        .Where(y => y.DrCr == "DR")
                        .Sum(x => x.AmountFC).toDecimal(4);

                    if (PaymentAmountFC > TotalRealisedAmount)
                    {
                        Transaction_Status = -3;
                        Transaction_MSG =
                            String.Format(
                                @"Transaction Amount FC( {0} ) is grater than total realised amount ( {1} ). Operation Failed !",
                                PaymentAmountFC, TotalRealisedAmount);

                        returnDt err = new returnDt();
                        err.Transaction_Status = "-3";
                        err.Transaction_Msg = Transaction_MSG;
                        err.batchno = "";
                        rvDt_List.Add(err);
                        return rvDt_List.ToDataTable();

                    }
                }





                Transaction_Status = 0;
                Transaction_MSG = "";
                TotalAmount = (Amount_FC * FC_Rate).toDecimal(2);
                DR_Amount = 0;
                CR_Amount = 0;
                Trn_Amount = 0;
                int tempInt = 0;

                string CIBTBankCode = "", CIBTTrnCode = "", CIBTAdviceNo = "", CIBTOrginRespon = "";
                DateTime CIBTOrginDate = DateTime.MinValue;
                string CIBTZoneCode = "", CIBTNostroACTransaction = "";


                sql = string.Format(
    @"select count(*) from parameter_ibta where lc_type_code='{0}' and operation_Type='{1}'",
    LC_Type_Code, Operation_Type);
                tempInt = db.getValue(sql).toInt32();
                if (tempInt > 0)
                {
                    if (LC_Type_Code.In("30", "35", "40", "45", "75", "85", "90", "95") ||
                        (LC_Type_Code.In("01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12", "13",
                             "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27",
                             "99") && Operation_Type.In("I", "D", "A")))
                    {
                        //select @CIBTFCBankCode=Reim_Bank_code from fe_lc_open_cash where lc_no=@LC_Reference_No and lc_type=left(right(@LC_Reference_No,6),2) and Branch_code=@Branch_Code  
                        sql = string.Format(
                            @"select Reim_Bank_code from fe_lc_open_cash where lc_no='{0}' and Branch_code={1}", LC_Reference_No, Branch_Code);
                        CIBTFCBankCode = db.getValue(sql).toString();
                    }
                }



                int open_cursor = 0, C_cal_sequence = 0;
                string C_dr_cr = "", C_accountno = "", C_module = "", C_curr_code = "";
                decimal C_fcrate = 0, C_amount = 0, C_min_amount = 0;
                string C_account_name = "", C_charge_code = "", B_curr_code = "", UserDefineBranchCode = "";
                //string ac_BrCode = "";

                foreach (selectedtransaction dr in selectedtrn_5) // Start cursor
                {
                    #region cursor
                    open_cursor = 0;
                    C_cal_sequence = 0;
                    C_dr_cr = "";
                    C_accountno = "";
                    C_module = "";
                    C_curr_code = "";
                    C_fcrate = 0;
                    C_amount = 0;
                    C_min_amount = 0;
                    C_account_name = "";
                    C_charge_code = "";
                    B_curr_code = "";
                    UserDefineBranchCode = "";



                    C_dr_cr = dr.DrCr.toString();
                    C_accountno = dr.AccountNo.toString();
                    C_module = dr.AccountModule.toString();
                    C_curr_code = dr.CurrencyCode.toString();
                    C_fcrate = dr.FCRate.toDecimal(4);
                    C_account_name = dr.AccountName.toString();
                    C_charge_code = dr.ChargeCode.toString();

                    C_amount = dr.AmountTK.toDecimal(2);
                    C_min_amount = dr.MinimumAmountTK.toDecimal(2);
                    C_cal_sequence = dr.CalSequence.toInt32();
                    UserDefineBranchCode = dr.BranchCode.toString();





                    Trn_Amount = C_amount;

                    if (C_module == "GL")
                    {
                        sql = string.Format(@"select curr_code from glhead where accountno='{0}'", C_accountno.Trim());
                        B_curr_code = db.getValue(sql).toString();

                    }


                    if (C_module != "GL" && C_charge_code.In("018", "019", "023", "024", "025", "026", "027", "028",
                            "030", "040", "053", "056", "060", "068", "076", "090"))
                    {
                        if (C_module == "NS")
                        {
                            sql = string.Format(@"select curr_code from from cus_ac_1 where accountno='{0}'",
                                C_accountno);

                            C_curr_code = db.getValue(sql).toString().Trim();
                            B_curr_code = C_curr_code;

                        }
                        else
                        {
                            sql = string.Format(
                                @"select curr_code from cus_ac_1 where accountno='{0}' and customer='{1}'",
                                C_accountno, Customer);

                            C_curr_code = db.getValue(sql).toString().Trim();
                            B_curr_code = C_curr_code;

                        }


                        if (string.IsNullOrWhiteSpace(C_module.Trim()) || string.IsNullOrWhiteSpace(C_curr_code.Trim()))
                        {
                            Transaction_Status = -10;
                            Transaction_MSG =
                                String.Format(
                                    @"Account No : {0}  is not belong to the Customer No: {1} . Operation Failed !",
                                    C_accountno, Customer);

                            returnDt err = new returnDt();
                            err.Transaction_Status = Transaction_Status.toString();
                            err.Transaction_Msg = Transaction_MSG;
                            err.batchno = "";
                            rvDt_List.Add(err);
                            return rvDt_List.ToDataTable();

                        }

                        C_account_name = string.Format(@"Customer {0}  Account", C_module);


                        if (C_dr_cr == "DR" && C_module == "DP")
                        {
                            if (databaseType == "SQL")
                            {
                                sql = string.Format(@"select florabank_online.dbo.CusDrawableBal('{0}','{1}') from dual", C_accountno,
                                    C_module);
                            }
                            else
                            {
                                sql = string.Format(@"select florabank_online.CusDrawableBal('{0}','{1}') from dual", C_accountno,
                                    C_module);
                            }

                            DrawableBalance = db.getValue(sql).toDecimal(2);
                            if (C_curr_code.Trim() != LocalCurrency.Trim())
                            {
                                DrawableBalance = (DrawableBalance * FC_Rate).toDecimal(2);
                            }

                            if (DrawableBalance < Trn_Amount)
                            {
                                Transaction_Status = -5;
                                Transaction_MSG =
                                    String.Format(
                                        @"Deposit Account No : {0} , Balance is not available: {1} . Operation Failed !",
                                        C_accountno, Customer);

                                returnDt err = new returnDt();
                                err.Transaction_Status = Transaction_Status.toString();
                                err.Transaction_Msg = Transaction_MSG;
                                err.batchno = "";
                                rvDt_List.Add(err);
                                return rvDt_List.ToDataTable();
                            }

                        }

                        if (C_dr_cr == "CR" && C_module == "LN")
                        {
                            if (databaseType == "SQL")
                            {
                                sql = string.Format(@"select florabank_online.dbo.loan_outstanding('{0}','{1}','{2}') from dual", C_module,
                                    C_accountno, Server_Date.ToString("dd-MMM-yyyy"));
                            }
                            else
                            {
                                sql = string.Format(@"select florabank_online.loan_outstanding('{0}','{1}','{2}') from dual", C_module,
                                    C_accountno, Server_Date.ToString("dd-MMM-yyyy"));

                            }
                            DrawableBalance = db.getValue(sql).toDecimal(2);
                            if (C_curr_code.Trim() != LocalCurrency.Trim())
                            {
                                DrawableBalance = (DrawableBalance * FC_Rate).toDecimal(2);
                            }


                            if (DrawableBalance + Trn_Amount > 0)
                            {
                                Transaction_Status = -11;
                                Transaction_MSG =
                                    String.Format(
                                        @"Loan Account No : {0} , Amount( {1} ) is exceed offset value of the Loan. Operation Failed !",
                                        C_accountno, Trn_Amount);

                                returnDt err = new returnDt();
                                err.Transaction_Status = Transaction_Status.toString();
                                err.Transaction_Msg = Transaction_MSG;
                                err.batchno = "";
                                rvDt_List.Add(err);
                                return rvDt_List.ToDataTable();
                            }

                        }


                        string AC_PassYN = "";
                        if (C_dr_cr == "DR" && C_module == "LN")
                        {
                            sql = string.Format(@"select appryn FROM cus_ac_1 WHERE accountno='{0}'", C_accountno);
                            AC_PassYN = db.getValue(sql).toString().Trim();

                            if (AC_PassYN != "Y")
                            {
                                Transaction_Status = -5;
                                Transaction_MSG =
                                    String.Format(
                                        @"Loan Account No : {0}  passing pending. Operation Failed !",
                                        C_accountno);

                                returnDt err = new returnDt();
                                err.Transaction_Status = Transaction_Status.toString();
                                err.Transaction_Msg = Transaction_MSG;
                                err.batchno = "";
                                rvDt_List.Add(err);
                                return rvDt_List.ToDataTable();
                            }
                        }

                        if (Account_Wise_CurrencyYN == "Y" && Current_FCRate_AppliedYN == "Y")
                        {
                            sql = string.Format(@"select * from parameter_currency where curr_code = '{0}'", Curr_Code);
                            dt = db.getDt(sql);

                            if (FCRate_Type.In("tt_od", "bc", "tt_clean", "tt_document", "od_sight", "od_transfer"))
                            {
                                C_fcrate = dt.Rows[0][FCRate_Type].toDecimal(4);
                            }
                            else
                            {
                                C_fcrate = FC_Rate;
                            }
                        }
                        else
                        {
                            B_curr_code = B_curr_code;
                            C_curr_code = Curr_Code;
                            C_fcrate = FC_Rate;

                        }
                    }

                    if (C_dr_cr == "DR")
                    {
                        DR_Amount = DR_Amount + Trn_Amount;
                    }
                    else
                    {
                        CR_Amount = CR_Amount + Trn_Amount;
                    }


                    TraceNo = TraceNo + 1;

                    CIBTBankCode = "";
                    CIBTTrnCode = "";
                    CIBTOrginRespon = "";
                    CIBTZoneCode = "";
                    CIBTNostroACTransaction = "N";

                    sql = string.Format(@"select * from parameter_ibta  
	where lc_type_code='{0}' and operation_Type='{1}' and charge_code='{2}'", LC_Type_Code, Operation_Type,
                        C_charge_code);

                    dt = db.getDt(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        CIBTBankCode = dt.Rows[0]["bank_code"].toString();
                        CIBTTrnCode = dt.Rows[0]["cibt_trn_code"].toString();
                        CIBTOrginRespon = dt.Rows[0]["orgin_respon"].toString();
                        CIBTZoneCode = dt.Rows[0]["zone_code"].toString();
                    }


                    if (string.IsNullOrWhiteSpace(CIBTBankCode.Trim()) ||
                        string.IsNullOrWhiteSpace(CIBTTrnCode.Trim()) ||
                        string.IsNullOrWhiteSpace(CIBTOrginRespon.Trim()))
                    {
                        CIBTBankCode = "";
                        CIBTTrnCode = "";
                        CIBTAdviceNo = "";
                        CIBTOrginRespon = "";
                        CIBTOrginDate = DateTime.MinValue;
                        CIBTZoneCode = "";
                    }
                    else
                    {
                        if (CIBTOrginRespon == "OR")
                        {
                            CIBTAdviceNo = "";
                            CIBTOrginDate = Server_Date;

                            if (CIBTNostroACTransaction == "Y")
                            {
                                try
                                {
                                    if (databaseType == "ORACLE")
                                    {
                                        sql = $@"FloraBank_online.sp_online_AdviceNo '{Branch_Code}',''";
                                    }
                                    else
                                    {
                                        sql = $@"FloraBank_online.dbo.sp_online_AdviceNo '{Branch_Code}',''";
                                    }

                                    dt = db.getDt(sql);
                                    if (dt.hasRow())
                                    {
                                        CIBTAdviceNo = dt.Rows[0][0].toString();//dt.Rows[0]["OLAdviceNo"].toString();
                                    }
                                    else
                                    {
                                        returnDt err = new returnDt();
                                        err.Transaction_Status = "-3";
                                        err.Transaction_Msg = "Failed to update Advice Number";
                                        err.batchno = "";
                                        rvDt_List.Add(err);
                                        return rvDt_List.ToDataTable();

                                    }
                                }
                                catch (Exception exr)
                                {
                                    Transaction_Status = -3;
                                    Transaction_MSG = string.Format(@"cannot update Advice no >> ({0})", exr.Message);

                                    returnDt err = new returnDt();
                                    err.Transaction_Status = Transaction_Status.toString();
                                    err.Transaction_Msg = Transaction_MSG;
                                    err.batchno = "";
                                    rvDt_List.Add(err);
                                    return rvDt_List.ToDataTable();
                                }

                                CIBTAdviceNo = string.Format(@"FEN{0}{1}", Server_Date.Year, CIBTAdviceNo);

                            }

                        }
                    }


                    if (C_module == "GL")
                    {
                        if (florabank_ID.In(4, 5, 6, 10))
                        {
                            sql = string.Format(@"select count(nostro_acno) from parameter_NOSTRO where nostro_acno='{0}'", C_accountno);
                            tempInt = 0;
                            tempInt = db.getValue(sql).toInt32();
                            if (LC_Type_Code.In("70", "80", "20", "60", "90") && C_charge_code != "057")
                            {
                                Nostro_ac = tempInt.toString();
                            }
                            else if (LC_Type_Code.In("30", "35", "40", "41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59", "92", "93", "01", "02", "23", "99"))
                            {
                                Nostro_ac = tempInt.toString();
                            }
                            else
                            {
                                Nostro_ac = "0";
                            }

                            if (Nostro_ac.toInt32() > 0)
                            {
                                sql = string.Format(@"select branch_code from parameter_NOSTRO where nostro_acno='{0}'",
                                    C_accountno);
                                BranchCode = db.getValue(sql).toString();
                            }
                            else
                            {
                                if (trn_assign_branch.Trim().Length > 1 && C_module.Trim() == "GL")
                                {
                                    BranchCode = trn_assign_branch;
                                }
                                else
                                {
                                    BranchCode = Branch_Code;
                                }
                            }
                        }



                        if (florabank_ID == 7)
                        {
                            sql = string.Format(@"select count(nostro_acno) from parameter_NOSTRO where nostro_acno='{0}'", C_accountno);
                            tempInt = 0;
                            tempInt = db.getValue(sql).toInt32();
                            Nostro_ac = tempInt.toString();

                            if (Nostro_ac.toInt32() > 0)
                            {
                                sql = string.Format(@"select branch_code from parameter_NOSTRO where nostro_acno='{0}'",
                                    C_accountno);
                                BranchCode = db.getValue(sql).toString();
                            }
                            else
                            {
                                sql = string.Format(@"select trn_Assign_Branch from view_trn_wise_br_assign where lc_no='{0}'", LC_Reference_No);
                                trn_assign_branch = db.getValue(sql).toString().Trim();

                                if (trn_assign_branch.Length > 1 || C_charge_code.In("096", "098", "099"))
                                {
                                    BranchCode = trn_assign_branch;
                                }
                                else
                                {
                                    BranchCode = Branch_Code;
                                }
                            }
                        }
                        else
                        {
                            sql = string.Format(@"select count(nostro_acno) from parameter_NOSTRO where nostro_acno='{0}'", C_accountno);
                            tempInt = 0;
                            tempInt = db.getValue(sql).toInt32();
                            Nostro_ac = tempInt.toString();

                            if (Nostro_ac.toInt32() > 0)
                            {
                                sql = string.Format(@"select branch_code from parameter_NOSTRO where nostro_acno='{0}'",
                                    C_accountno);
                                BranchCode = db.getValue(sql).toString();
                            }
                            else
                            {
                                if (trn_assign_branch.Trim().Length > 1 && C_module.Trim() == "GL")
                                {
                                    BranchCode = trn_assign_branch;
                                }
                                else
                                {
                                    BranchCode = Branch_Code;
                                }
                            }
                        }


                    }
                    else
                    {
                        sql = string.Format(@"select branch_code FROM cus_ac_1 WHERE accountno='{0}'", C_accountno);
                        ac_BrCode = db.getValue(sql).toString();
                        if (ac_BrCode == Branch_Code)
                        {
                            BranchCode = Branch_Code;
                        }
                        else
                        {
                            BranchCode = ac_BrCode;
                        }
                    }


                    sql = string.Format(
                        @"SELECT * FROM TrnCodeMiddleTable WHERE userCode = {0} AND AccountNo = '{1}' AND ChargeCode = '{2}' 
	                         AND DrCr = '{3}' AND lcBill_Type = '{4}' AND OperationType = '{5}' AND BranchCode = '{6}' AND ReferenceNo = '{7}'",
                        User_Code, C_accountno, C_charge_code, C_dr_cr, LC_Type_Code, Operation_Type, BranchCode, LC_Reference_No);
                    dt = db.getDt(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        trnCode = dt.Rows[0]["TrnCode"].toString();
                    }
                    else
                    {
                        trnCode = "03";
                    }

                    if (C_module == "ML")
                    {
                        sql = string.Format(
                            @"SELECT module FROM cus_ac_1 WHERE accountno = '{0}'", C_accountno);
                        C_module = db.getValue(sql).toString();

                    }

                    string FinalRemark = "";
                    if (AddMoreRemarkYN == "Y")
                    {
                        if (C_module == "GL")
                        {
                            FinalRemark = string.Format(@"{0}, Fvg- {1}, {2}", Remarks, CustomerName, Lc_type_Name);
                        }
                        else
                        {
                            FinalRemark = string.Format(@"{0}, {1}", Remarks, Lc_type_Name);
                        }
                    }
                    else
                    {
                        FinalRemark = Remarks;
                    }

                    if (!FinalRemark.Contains("CommonRemarks"))
                    {
                        FinalRemark = FinalRemark + " | " + CommonRemarks;
                    }

                    string ReferenceNo_New = "";
                    ReferenceNo_New = LC_Reference_No;

                    if (string.IsNullOrWhiteSpace(UserDefineBranchCode.Trim()))
                    {
                        if (C_charge_code.In("096", "098", "099"))
                        {
                            UserDefineBranchCode = BranchCode;
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(Bank_Code) && C_dr_cr == "CR")
                            {
                                UserDefineBranchCode = Bank_Code;
                            }
                            else
                            {
                                if (LC_Type_Code == "95" && Operation_Type == "O" && C_charge_code == "001")
                                {
                                    UserDefineBranchCode = SG_BranchCode;
                                }
                                else
                                {
                                    UserDefineBranchCode = BranchCode;
                                }
                            }
                        }
                    }

                    if (C_module.In("DP", "LN", "NS"))
                    {
                        sql = string.Format(@"select branch_code FROM cus_ac_1 WHERE accountno='{0}'", C_accountno);
                        ac_BrCode = db.getValue(sql).toString().Trim();

                        if (ac_BrCode == Branch_Code)
                        {
                            UserDefineBranchCode = Branch_Code;
                        }
                        else
                        {
                            UserDefineBranchCode = ac_BrCode;
                        }
                    }

                    if (florabank_ID == 7)
                    {
                        sql = string.Format(
                            @"select Branch_Code from parameter_NOSTRO WHERE dbo.ALLTRIM(Nostro_AcNo) = dbo.ALLTRIM('{0}')",
                            C_accountno);
                        tempString = "";
                        tempString = db.getValue(sql).toString().Trim();
                        if (!string.IsNullOrWhiteSpace(tempString))
                        {
                            UserDefineBranchCode = db.getValue(sql).toString().Trim();
                        }
                    }


                    if (LC_Type_Code.In("131", "132"))
                    {
                        string wage_module = "", wage_BranchCode = "", swiftRef61 = "";
                        DateTime wage_sendingDate = DateTime.MinValue;
                        decimal wage_Remittence_Amt_FC = 0;

                        sql = string.Format(@"select * from FX_Inward_Remittance_Wage WHERE IR_No = '{0}'",
                            ReferenceNo_New);
                        dt = db.getDt(sql);

                        wage_module = dt.Rows[0]["Module"].toString();
                        wage_BranchCode = dt.Rows[0]["Branch_Code"].toString();
                        wage_sendingDate = dt.Rows[0]["wage_sendingDate"].toDateTime();
                        wage_Remittence_Amt_FC = dt.Rows[0]["wage_Remittence_Amt_FC"].toDecimal(4);
                        swiftRef61 = dt.Rows[0]["swiftRef61"].toString();

                        if (wage_module.In("WAGE_BDT", "WAGE_FC", "NON_WAGE_BDT", "NON_WAGE_FC"))
                        {
                            FinalRemark = string.Format(
                                @"{0} Branch Code: {1} Value Date: {2} Remittence FC : {3} SWIFT :{4}", FinalRemark,
                                wage_BranchCode, wage_sendingDate.ToString("dd-MMM-yyyy"), wage_Remittence_Amt_FC,
                                swiftRef61);
                        }

                        if (wage_module.In("WAGE_ENC", "NON_WAGE_ENC"))
                        {
                            if (Operation_Type == "SD")
                            {
                                FinalRemark = string.Format(@"{0} Branch Code: {1} Encashment Voucher.", FinalRemark, wage_BranchCode);
                            }

                            if (Operation_Type == "PAEN")
                            {
                                FinalRemark = string.Format(@"{0} Branch Code: {1} Payment After Encashment.", FinalRemark, wage_BranchCode);
                            }
                        }
                    }


                    /* Add by Asma Akter Dt: 07Nov2020 for referance date manipulate*/
                    int Fast_trn = 0;
                    if (LC_Type_Code.In("30", "35") && Operation_Type == "O")
                    {
                        sql = $@"SELECT (CASE WHEN y.Bal_tk<0 THEN 1 ELSE 0 END) FROM Fe_lc_Open_pad x, cus_ac_1 y
		                        WHERE x.Accountno=y.accountno AND x.Accountno= '{C_accountno}'";
                        Fast_trn = db.getValue(sql).toInt32();
                    }

                    if (LC_Type_Code.In("60", "62", "63", "80", "90") && Operation_Type == "O")
                    {
                        sql = $@"SELECT (CASE WHEN y.Bal_tk<0 THEN 1 ELSE 0 END) FROM fe_lc_open_bill_loan x, cus_ac_1 y
		                                WHERE x.bill_no_acno=y.accountno AND x.bill_no_acno='{C_accountno}'";
                        Fast_trn = db.getValue(sql).toInt32();
                    }



                    //----Add by Asma Akter dt: 20Nov2021
                    if (LC_Type_Code == "901")
                    {
                        if(Customer.isNullOrEmpty())
                        {
                            Customer = "NA";
                        }
                    }



                    #region preparing value for insert into statement of Temposraty Transaction table. (CASE logics of insert into Query)

                    decimal AmountFC_Insert = 0;

                    if (C_charge_code == "007")
                    {
                        AmountFC_Insert = 0;
                    }
                    else
                    {
                        if (florabank_ID.In(5, 6) &&
                            LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59") &&
                            C_charge_code.In("053", "057") && mis_earning_fc > 0)
                        {
                            AmountFC_Insert = (Amount_FC - mis_earning_fc).toDecimal(4);
                        }
                        else
                        {
                            if (florabank_ID.In(5, 6) &&
                                LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59") &&
                                C_charge_code.In("041"))
                            {
                                AmountFC_Insert = margin_amt.toDecimal(4);
                            }
                            else
                            {
                                if (LC_Type_Code.In("20", "22", "60", "62", "70", "80", "63", "90") &&
                                    Operation_Type.In("SD", "EX", "RT") && C_charge_code.In("053", "056", "057"))
                                {
                                    AmountFC_Insert = (Trn_Amount / tt_od_rate).toDecimal(4);
                                }
                                else
                                {
                                    if (LC_Type_Code.In("30", "35") && Operation_Type.In("O", "OOBR") &&
                                        C_charge_code.In("053", "056", "057"))
                                    {
                                        AmountFC_Insert = (Trn_Amount / tt_od_rate).toDecimal(4);
                                    }
                                    else
                                    {
                                        if (LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57",
                                                "58", "59") && Operation_Type.In("PMF", "PML") &&
                                            C_charge_code.In("001", "053", "057"))
                                        {
                                            AmountFC_Insert = (Trn_Amount / tt_od_rate).toDecimal(4);
                                        }
                                        else
                                        {
                                            AmountFC_Insert = (Trn_Amount / C_fcrate).toDecimal(4);
                                        }
                                    }
                                }
                            }
                        }
                    }


                    decimal fcrate_Insert = 0;

                    if (C_charge_code == "007")
                    {
                        fcrate_Insert = 0;
                    }
                    else
                    {
                        if (C_curr_code == LocalCurrency)
                        {
                            fcrate_Insert = 1;
                        }
                        else
                        {
                            if (florabank_ID.In(5, 6) &&
                                LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59") &&
                                C_charge_code.In("041"))
                            {
                                fcrate_Insert = m_fcrate.toDecimal(4);
                            }
                            else
                            {
                                if (LC_Type_Code.In("20", "22", "60", "62", "70", "80", "63", "90") &&
                                    Operation_Type.In("SD", "EX", "RT") && C_charge_code.In("053", "056", "057"))
                                {
                                    fcrate_Insert = tt_od_rate.toDecimal(4);
                                }
                                else
                                {
                                    if (LC_Type_Code.In("30", "35") && Operation_Type.In("O", "OOBR") &&
                                        C_charge_code.In("053", "056", "057"))
                                    {
                                        fcrate_Insert = tt_od_rate.toDecimal(4);
                                    }
                                    else
                                    {
                                        if (LC_Type_Code.In("41", "42", "50", "51", "52", "53", "54", "55", "56", "57",
                                                "58", "59") && Operation_Type.In("PMF", "PML") &&
                                            C_charge_code.In("001", "053", "057"))
                                        {
                                            fcrate_Insert = tt_od_rate.toDecimal(4);
                                        }
                                        else
                                        {
                                            fcrate_Insert = C_fcrate.toDecimal(4);
                                        }
                                    }
                                }
                            }
                        }
                    }


                    string fc_bank_code_Insert = "";

                    if (string.IsNullOrWhiteSpace(CIBTOrginRespon) || C_charge_code.In("038", "039"))
                    {
                        fc_bank_code_Insert = "";
                    }
                    else
                    {
                        fc_bank_code_Insert = CIBTFCBankCode;
                    }



                    // Added by Zaman at 05-11-2020
                    if (LC_Type_Code.In("30", "35", "60", "62", "63", "80", "90") && Operation_Type == "O" && C_dr_cr == "DR")
                    {
                        //Ref_Date = Ref_Date
                    }
                    else
                    {
                        Ref_Date = Server_Date;
                    }



                    #endregion



                    sql = string.Format(
                        @"INPUT INTO Temporary_Transaction( traceno ,Branch_code ,customer ,user_code ,Module ,Sub_Module_Code ,Operation_Type ,accountno ,Reference_No ,Tdate ,
											refdate ,trn_code ,dr_cr ,amount_tk ,curr_code ,Amount_fc ,fcrate ,pass_yn ,remark ,batchno ,pass_user_id ,bank_code ,
											cibt_trn_code ,advice_no ,dd_no ,orgin_respon ,orgin_date ,fc_bank_code ,zone_code ,Charge_Code , Adjust_traceno ,
                                            bill_no ,edit_user_code ,GLAccountName ,trn_branch_code ,autotrn_yn , onlineYN ,base_curr ,reconciledYN,ACTION_TYPE
										) values({0},'{1}','{2}',{3},'{4}','{5}','{6}','{7}','{8}','{9}',
                                                '{10}','{11}','{12}',{13},'{14}',{15},{16},'{17}','{18}','{19}',{20},'{21}'
                                                ,'{22}','{23}','{24}','{25}',{26},'{27}','{28}','{29}',{30},
                                                '{31}',{32},'{33}','{34}','{35}','{36}','{37}','{38}')",
                        TraceNo, UserDefineBranchCode, Customer, User_Code, C_module, LC_Type_Code, Operation_Type,
                        C_accountno, ReferenceNo_New, Server_Date.ToString("dd-MMM-yyyy"),
                        Ref_Date.ToString("dd-MMM-yyyy"), trnCode, C_dr_cr, Trn_Amount.toDecimal(2), C_curr_code,
                        AmountFC_Insert, fcrate_Insert, "N", FinalRemark, BatchNo, 0, CIBTBankCode,
                        CIBTTrnCode, CIBTAdviceNo, "", CIBTOrginRespon,
                        CIBTOrginDate.Year < 2000 ? "NULL" : string.Format(@"'{0}'", CIBTOrginDate.ToString("dd-MMM-yyyy")),
                        fc_bank_code_Insert, CIBTZoneCode, C_charge_code, 0,
                        Bill_Ac_No, 0, C_account_name.RemoveSpecialCharacters(), Branch_Code, "N", "N", B_curr_code, "N", ActionType);

                    //dbTrn.ExecuteNonQuery(sql);

                    int x = db.executeNonQuery(sql);
                    if(x <= 0)
                    {
                        returnDt err = new returnDt();
                        err.Transaction_Status = "-3";
                        err.Transaction_Msg = $@"Failed to insert data to Temporary Transaction. Transaction Failed !!";
                        err.batchno = "";
                        rvDt_List.Add(err);
                        return rvDt_List.ToDataTable();

                    }



                    #endregion

                }//End cursor






                if (DR_Amount.toDecimal(2) != CR_Amount.toDecimal(2))
                {
                    Transaction_Status = -3;
                    Transaction_MSG = string.Format(@"Debit amount and Credit amount in the voucher set is not equal.");

                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = Transaction_MSG;
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();
                }


                sql = string.Format(
                    @"INPUT INTO Fe_lc_batchno_tracking (Lc_No, batchno, TmpAppYN, Branch_code, Sub_Module_Code, Operation_Type, bill_no, 
                                                            Rectified_voucherYN,tdate,control_no)
                                                        values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}'
                                                                ,'{7}','{8}','{9}')",
                    LC_Reference_No, BatchNo, 'N', Branch_Code, LC_Type_Code, Operation_Type, Bill_Ac_No, 'N',
                    Server_Date.ToString("dd-MMM-yyyy"), Ctrl_no);


                a = db.executeNonQuery(sql);
                if(a <= 0)
                {
                    returnDt err = new returnDt();
                    err.Transaction_Status = "-3";
                    err.Transaction_Msg = $@"Cannot add batch no. information";
                    err.batchno = "";
                    rvDt_List.Add(err);
                    return rvDt_List.ToDataTable();

                }



                sql = string.Format(
    @"DEL INTO TrnCodeMiddleTable WHERE userCode = {0} AND BranchCode = '{1}' AND ReferenceNo = '{2}' 
								AND OperationType = '{3}' AND lcBill_Type = '{4}'", User_Code, BranchCode, LC_Reference_No, Operation_Type, LC_Type_Code);
                a = db.executeNonQuery(sql);






                /*

IF @LC_Type_Code='901'
		BEGIN 
			IF @Customer IS NULL OR LEN(dbo.ALLTRIM(@Customer))=0
				BEGIN 
					SELECT @Customer='NA'
				END 
		END 




                 */



                returnDt rv1 = new returnDt();
                rv1.Transaction_Status = "1";
                rv1.Transaction_Msg = $@"Transaction successfull";
                rv1.batchno = BatchNo;
                rvDt_List.Add(rv1);
                return rvDt_List.ToDataTable();

            }
            catch (Exception ex)
            {
                //returnDt err = new returnDt();
                //err.Transaction_Status = "-1";
                //err.Transaction_Msg = ex.Message;
                //err.batchno = "";
                //rvDt_List.Add(err);
                //return rvDt_List.ToDataTable();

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
