using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using BR.Common.DataService;
using FBUtility;
using TFDataService.Common;
using TFEntity;

namespace TFDataService.DatabaseService.Procedures.Limit
{
    public class wsp_Chk_Cus_Limit_MultiLine
    {


        CommonDataService cd = new CommonDataService();

        string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];


        public List<ReturnValue> Execute_Output(Dictionary<string, object> param)
        {
            List<ReturnValue> rvList = new List<ReturnValue>();

            DataTable dt = Execute(param);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ReturnValue rv = new ReturnValue();

                    rv.rKey = dr["vCode"].toString();
                    rv.rValue = dr["vMsg"].toString();

                    rvList.Add(rv);
                }
            }


            return rvList;
        }

        public DataTable Execute_WithTrn(Dictionary<string, object> param,DbAgent dbTrn)
        {

            //@customerCode VARCHAR(10),
            //@atype_code VARCHAR(10),
            //@florabank_ID INT,
            //@serverDate DATETIME,
            //@limit_ids VARCHAR(500),  -- commented due to implement Table Type DataType
            //@AccountNo VARCHAR(50),
            //@Module VARCHAR(20),

            //@vMsg VARCHAR(MAX) OUTPUT,
            //@vCode INT OUTPUT

            string customerCode = param["@customerCode"].toString();
            string atype_code = param["@atype_code"].toString();
            int florabank_ID = param["@florabank_ID"].toInt32();
            DateTime serverDate = param["@serverDate"].toDateTime();
            string limit_ids = param["@limit_ids"].toString();
            string AccountNo = param["@AccountNo"].toString();
            string Module = param["@Module"].toString();
            string vMsg = param["@vMsg"].toString();
            int vCode = param["@vCode"].toInt32();



            DataTable dt = new DataTable();

            List<rvDt> rvList = new List<rvDt>();
            rvDt rv = new rvDt();


            try
            {
                string sql = "";

                rv.vMsg = "Success";
                rv.vCode = 1;
                int cust_count = 0;
                string Cus_Account_Authorization = "";


                List<customer_limit_info_DT> customer_limit_info = new List<customer_limit_info_DT>();


                sql = string.Format(@"SELECT limit_id,customer,atype_code,ref_atype_code,main_atype_code,revolvingYN,
                                            customer_limit,expiry_date,0 balance,passYN,0 uses,0 isPorcessed
                                FROM loan_dp_limit_cust_line WHERE customer = '{0}' AND atype_code = '{1}' AND Status<>'CLOSED'", customerCode, atype_code);
                customer_limit_info = dbTrn.GetDataTable(sql).ToConvetList<customer_limit_info_DT>();



                List<customer_limit_DT> customer_limit = new List<customer_limit_DT>();
                decimal limitbalance = 0;


                string limitID = "";
                decimal Amount = 0;

                foreach (customer_limit_info_DT c in customer_limit_info)
                {
                    limitID = c.limit_id;
                    customer_limit = new List<customer_limit_DT>();

                    DataTable dttt = new wsp_get_customer_limit_New().Execute(customerCode, atype_code, limitID);
                    customer_limit = dttt.ToConvetList<customer_limit_DT>();

                    limitbalance = customer_limit.Select(p => p.balance).FirstOrDefault();

                    c.balance = limitbalance;
                }


                int florabankId = 0;
                decimal ActualLimitBal = 0;
                string RevolvingYN = "";
                decimal ModifiedLimitBal = 0;
                string ModuleForLTR = "";
                decimal ProductLimit = 0;
                string LcNo = "", BranchCode = "", PAD_Ac = "", LTR_Ac = "";
                decimal PAD_FC_Rate = 0;
                string TolaranceYN = "";


                florabankId = florabank_ID;

                if (Module == "PAD")
                {
                    sql = string.Format(@"SELECT  lc_no, branch_code, BC_SELLING_Rate, toleranceYN
		                                    FROM Fe_lc_Open_pad WHERE Accountno = '{0}'", AccountNo);
                    dt = dbTrn.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        LcNo = dt.Rows[0]["lc_no"].toString().Trim();
                        BranchCode = dt.Rows[0]["branch_code"].toString().Trim();
                        PAD_FC_Rate = dt.Rows[0]["BC_SELLING_Rate"].toDecimal(4);
                        TolaranceYN = dt.Rows[0]["toleranceYN"].toString().Trim().isNullOrEmpty()?"N":dt.Rows[0]["toleranceYN"].toString().Trim();
                    }
                }

                if (Module == "LTR")
                {
                    sql = string.Format(@"SELECT  lc_no, Branch_Code, Offset_loan_NO 
                                            FROM Cus_Ac_Lim_Ltr_Sod WHERE Accountno = '{0}'", AccountNo);
                    dt = dbTrn.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        LcNo = dt.Rows[0]["lc_no"].toString().Trim();
                        BranchCode = dt.Rows[0]["Branch_Code"].toString().Trim();
                        PAD_Ac = dt.Rows[0]["Offset_loan_NO"].toString().Trim();
                        ModuleForLTR = Module;
                    }
                }

                if (Module == "Other_Loan")
                {
                    sql = string.Format(@"SELECT  lc_no, Branch_Code, Offset_loan_NO 
                                            FROM Cus_Ac_Lim_Ltr_Sod WHERE Accountno = '{0}'", AccountNo);
                    dt = dbTrn.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        LcNo = dt.Rows[0]["lc_no"].toString().Trim();
                        BranchCode = dt.Rows[0]["Branch_Code"].toString().Trim();
                        PAD_Ac = dt.Rows[0]["Offset_loan_NO"].toString().Trim();
                        ModuleForLTR = Module;
                    }
                }



                foreach (customer_limit_info_DT c in customer_limit_info)
                {
                    limitID = c.limit_id;

                    if (customer_limit_info.Exists(p => p.limit_id == limitID && p.atype_code != p.ref_atype_code))
                    {
                        ActualLimitBal = customer_limit_info.Single(p => p.limit_id == limitID).balance;
                        RevolvingYN = customer_limit_info.Single(p => p.limit_id == limitID).revolvingYN;
                        ProductLimit = customer_limit_info.Single(p => p.limit_id == limitID).customer_limit;

                        if (Module == "PAD")
                        {
                            decimal LC_fc_value = 0, lc_tk_for_pad = 0;
                            if (TolaranceYN == "Y")
                            {
                                sql = string.Format(@"SELECT dbo.fn_lc_total_val_with_tolerance('{0}','{1}','FC') from dual", LcNo, BranchCode);
                                LC_fc_value = dbTrn.ExecuteScalar(sql).toDecimal(4);
                            }
                            else
                            {
                                sql = string.Format(@"SELECT dbo.fn_lc_total_value('{0}','{1}','FC') from dual", LcNo, BranchCode);
                                LC_fc_value = dbTrn.ExecuteScalar(sql).toDecimal(4);
                            }

                            lc_tk_for_pad = LC_fc_value * PAD_FC_Rate;

                            sql = string.Format(@"select dbo.fn_totalFC_PAD_by_LC('{0}','{1}','{2}','{3}') from dual", LcNo, BranchCode, RevolvingYN, Module);
                            decimal fc1 = dbTrn.ExecuteScalar(sql).toDecimal(4);

                            ModifiedLimitBal = (lc_tk_for_pad - fc1 * PAD_FC_Rate);

                            c.balance = ModifiedLimitBal.toDecimal(2);

                        }//155 //if (Module == "PAD")

                        if (Module == "LTR")
                        {
                            sql = string.Format(@"select dbo.wfn_totalAmount_byLC('{0}','{1}','{2}') from dual", LcNo, BranchCode, ModuleForLTR);
                            decimal amt1 = dbTrn.ExecuteScalar(sql).toDecimal(2);

                            ModifiedLimitBal = ProductLimit - amt1;
                            c.balance = ModifiedLimitBal.toDecimal(2);
                        }
                        if (Module == "Other_Loan")
                        {
                            sql = string.Format(@"select dbo.wfn_totalAmount_byLC('{0}','{1}','{2}') from dual", LcNo, BranchCode, ModuleForLTR);
                            decimal amt1 = dbTrn.ExecuteScalar(sql).toDecimal(2);

                            ModifiedLimitBal = ProductLimit - amt1;
                            c.balance = ModifiedLimitBal.toDecimal(2);
                        }
                    }//188

                }//191



                decimal limitOutstanding = 0;
                DateTime expire_date = DateTime.MinValue;
                string passYN = "";


                List<selectedlimitids_DT> selectedlimitids = new List<selectedlimitids_DT>();

                if (DatabaseType == "ORACLE")
                {
                    sql = string.Format(@"SELECT Col1 LimitId,Col2 Amount,0 isPorcessed FROM fn_InnerSplitString('{0}','~','#')", limit_ids);
                }
                else
                {
                    sql = string.Format(@"SELECT Col1 Data,Col2 Amount,0 isPorcessed FROM dbo.fn_InnerSplitString('{0}','~','#')", limit_ids);
                }

                selectedlimitids = dbTrn.GetDataTable(sql).ToConvetList<selectedlimitids_DT>();

                if (selectedlimitids.Count <= 0)
                {
                    rvList = new List<rvDt>();
                    rv.vCode = -2;
                    rv.vMsg = "Customer limit information not found";
                    rvList.Add(rv);
                    return rvList.ToDataTable();
                }

                string SelectedlimitID = "";
                decimal InputedAmount = 0;


                foreach (selectedlimitids_DT s in selectedlimitids)
                {
                    SelectedlimitID = s.Data;
                    InputedAmount = s.Amount;

                    limitOutstanding = customer_limit_info.Single(p => p.limit_id == SelectedlimitID).balance;
                    expire_date = customer_limit_info.Single(p => p.limit_id == SelectedlimitID).expiry_date;
                    passYN = customer_limit_info.Single(p => p.limit_id == SelectedlimitID).passYN;

                    if (passYN == "N")
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -2;
                        rv.vMsg = "Customer limit does not authorized!";
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }
                    else if (expire_date < serverDate)
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -3;
                        rv.vMsg = string.Format(
                            @"Customer limit ( {0} ) Expire Date is over! current expire date is ( {1} )  ",
                            SelectedlimitID, expire_date.ToString("dd-MMM-yyyy"));
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }
                    else if (limitOutstanding <= 0)
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -4;
                        rv.vMsg = string.Format(
                            @"Customer limit ( {0} ) balance is not available! current balance is ( {1} )  ",
                            SelectedlimitID, limitOutstanding);
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }
                    else if (InputedAmount > limitOutstanding)
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -5;
                        rv.vMsg = string.Format(
                            @"Customer limit ( {0} ) can not be Exceed! current balance is ( {1} )  ",
                            SelectedlimitID, limitOutstanding);
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }


                }//277 end loop



            }
            catch (Exception ex)
            {
                rvList = new List<rvDt>();
                rv.vCode = -1;
                rv.vMsg = ex.Message;
                rvList.Add(rv);

            }

            param["@vCode"] = rv.vCode;
            param["@vMsg"] = rv.vMsg;

            return rvList.ToDataTable();
        }

        public DataTable Execute(Dictionary<string, object> param)
        {

            //@customerCode VARCHAR(10),
            //@atype_code VARCHAR(10),
            //@florabank_ID INT,
            //@serverDate DATETIME,
            //@limit_ids VARCHAR(500),  -- commented due to implement Table Type DataType
            //@AccountNo VARCHAR(50),
            //@Module VARCHAR(20),

            //@vMsg VARCHAR(MAX) OUTPUT,
            //@vCode INT OUTPUT

            string customerCode = param["@customerCode"].toString();
            string atype_code = param["@atype_code"].toString();
            int florabank_ID = param["@florabank_ID"].toInt32();
            DateTime serverDate = param["@serverDate"].toDateTime();
            string limit_ids = param["@limit_ids"].toString();
            string AccountNo = param["@AccountNo"].toString();
            string Module = param["@Module"].toString();
            string vMsg = param["@vMsg"].toString();
            int vCode = param["@vCode"].toInt32();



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

                rv.vMsg = "Success";
                rv.vCode = 1;
                rvList.Add(rv);

                int cust_count = 0;
                string Cus_Account_Authorization = "";


                List<customer_limit_info_DT> customer_limit_info = new List<customer_limit_info_DT>();


                sql = string.Format(@"SELECT limit_id,customer,atype_code,ref_atype_code,main_atype_code,revolvingYN,
                                            customer_limit,expiry_date,0 balance,passYN,0 uses,0 isPorcessed
                                FROM loan_dp_limit_cust_line WHERE customer = '{0}' AND atype_code = '{1}' AND Status<>'CLOSED'", customerCode, atype_code);
                customer_limit_info = db.GetDataTable(sql).ToConvetList<customer_limit_info_DT>();



                List<customer_limit_DT> customer_limit = new List<customer_limit_DT>();
                decimal limitbalance = 0;


                string limitID = "";
                decimal Amount = 0;

                foreach (customer_limit_info_DT c in customer_limit_info)
                {
                    limitID = c.limit_id;
                    customer_limit = new List<customer_limit_DT>();

                    DataTable dttt = new wsp_get_customer_limit_New().Execute(customerCode, atype_code, limitID);
                    customer_limit = dttt.ToConvetList<customer_limit_DT>();

                    limitbalance = customer_limit.Select(p => p.balance).FirstOrDefault();

                    c.balance = limitbalance;
                }


                int florabankId = 0;
                decimal ActualLimitBal = 0;
                string RevolvingYN = "";
                decimal ModifiedLimitBal = 0;
                string ModuleForLTR = "";
                decimal ProductLimit = 0;
                string LcNo = "", BranchCode = "", PAD_Ac = "", LTR_Ac = "";
                decimal PAD_FC_Rate = 0;
                string TolaranceYN = "";


                florabankId = florabank_ID;

                if (Module == "PAD")
                {
                    sql = string.Format(@"SELECT  lc_no, branch_code, BC_SELLING_Rate, toleranceYN
		                                    FROM Fe_lc_Open_pad WHERE Accountno = '{0}'", AccountNo);
                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        LcNo = dt.Rows[0]["lc_no"].toString().Trim();
                        BranchCode = dt.Rows[0]["branch_code"].toString().Trim();
                        PAD_FC_Rate = dt.Rows[0]["BC_SELLING_Rate"].toDecimal(4);
                        TolaranceYN = dt.Rows[0]["toleranceYN"].toString().Trim().isNullOrEmpty()?"N":dt.Rows[0]["toleranceYN"].toString().Trim();
                    }
                }

                if (Module == "LTR")
                {
                    sql = string.Format(@"SELECT  lc_no, Branch_Code, Offset_loan_NO 
                                            FROM Cus_Ac_Lim_Ltr_Sod WHERE Accountno = '{0}'", AccountNo);
                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        LcNo = dt.Rows[0]["lc_no"].toString().Trim();
                        BranchCode = dt.Rows[0]["Branch_Code"].toString().Trim();
                        PAD_Ac = dt.Rows[0]["Offset_loan_NO"].toString().Trim();
                        ModuleForLTR = Module;
                    }
                }

                if (Module == "Other_Loan")
                {
                    sql = string.Format(@"SELECT  lc_no, Branch_Code, Offset_loan_NO 
                                            FROM Cus_Ac_Lim_Ltr_Sod WHERE Accountno = '{0}'", AccountNo);
                    dt = db.GetDataTable(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        LcNo = dt.Rows[0]["lc_no"].toString().Trim();
                        BranchCode = dt.Rows[0]["Branch_Code"].toString().Trim();
                        PAD_Ac = dt.Rows[0]["Offset_loan_NO"].toString().Trim();
                        ModuleForLTR = Module;
                    }
                }



                foreach (customer_limit_info_DT c in customer_limit_info)
                {
                    limitID = c.limit_id;

                    if (customer_limit_info.Exists(p => p.limit_id == limitID && p.atype_code != p.ref_atype_code))
                    {
                        ActualLimitBal = customer_limit_info.Single(p => p.limit_id == limitID).balance;
                        RevolvingYN = customer_limit_info.Single(p => p.limit_id == limitID).revolvingYN;
                        ProductLimit = customer_limit_info.Single(p => p.limit_id == limitID).customer_limit;

                        if (Module == "PAD")
                        {
                            decimal LC_fc_value = 0, lc_tk_for_pad = 0;
                            if (TolaranceYN == "Y")
                            {
                                sql = string.Format(@"SELECT dbo.fn_lc_total_val_with_tolerance('{0}','{1}','FC') from dual", LcNo, BranchCode);
                                LC_fc_value = db.ExecuteScalar(sql).toDecimal(4);
                            }
                            else
                            {
                                sql = string.Format(@"SELECT dbo.fn_lc_total_value('{0}','{1}','FC') from dual", LcNo, BranchCode);
                                LC_fc_value = db.ExecuteScalar(sql).toDecimal(4);
                            }

                            lc_tk_for_pad = LC_fc_value * PAD_FC_Rate;

                            sql = string.Format(@"select dbo.fn_totalFC_PAD_by_LC('{0}','{1}','{2}','{3}') from dual", LcNo, BranchCode, RevolvingYN, Module);
                            decimal fc1 = db.ExecuteScalar(sql).toDecimal(4);

                            ModifiedLimitBal = (lc_tk_for_pad - fc1 * PAD_FC_Rate);

                            c.balance = ModifiedLimitBal.toDecimal(2);

                        }//155 //if (Module == "PAD")

                        if (Module == "LTR")
                        {
                            sql = string.Format(@"select dbo.wfn_totalAmount_byLC('{0}','{1}','{2}') from dual", LcNo, BranchCode, ModuleForLTR);
                            decimal amt1 = db.ExecuteScalar(sql).toDecimal(2);

                            ModifiedLimitBal = ProductLimit - amt1;
                            c.balance = ModifiedLimitBal.toDecimal(2);
                        }
                        if (Module == "Other_Loan")
                        {
                            sql = string.Format(@"select dbo.wfn_totalAmount_byLC('{0}','{1}','{2}') from dual", LcNo, BranchCode, ModuleForLTR);
                            decimal amt1 = db.ExecuteScalar(sql).toDecimal(2);

                            ModifiedLimitBal = ProductLimit - amt1;
                            c.balance = ModifiedLimitBal.toDecimal(2);
                        }
                    }//188

                }//191



                decimal limitOutstanding = 0;
                DateTime expire_date = DateTime.MinValue;
                string passYN = "";


                List<selectedlimitids_DT> selectedlimitids = new List<selectedlimitids_DT>();

                if (DatabaseType == "ORACLE")
                {
                    sql = string.Format(@"SELECT Col1 Data,Col2 Amount,0 isPorcessed FROM fn_InnerSplitString('{0}','~','#')", limit_ids);
                }
                else
                {
                    sql = string.Format(@"SELECT Col1 Data,Col2 Amount,0 isPorcessed FROM dbo.fn_InnerSplitString('{0}','~','#')", limit_ids);
                }

                selectedlimitids = db.GetDataTable(sql).ToConvetList<selectedlimitids_DT>();

                if (selectedlimitids.Count <= 0)
                {
                    rvList = new List<rvDt>();
                    rv.vCode = -2;
                    rv.vMsg = "Customer limit information not found";
                    rvList.Add(rv);
                    return rvList.ToDataTable();
                }

                string SelectedlimitID = "";
                decimal InputedAmount = 0;


                foreach (selectedlimitids_DT s in selectedlimitids)
                {
                    SelectedlimitID = s.Data;
                    InputedAmount = s.Amount;

                    limitOutstanding = customer_limit_info.Single(p => p.limit_id == SelectedlimitID).balance;
                    expire_date = customer_limit_info.Single(p => p.limit_id == SelectedlimitID).expiry_date;
                    passYN = customer_limit_info.Single(p => p.limit_id == SelectedlimitID).passYN;

                    if (passYN == "N")
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -2;
                        rv.vMsg = "Customer limit does not authorized!";
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }
                    else if (expire_date < serverDate)
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -3;
                        rv.vMsg = string.Format(
                            @"Customer limit ( {0} ) Expire Date is over! current expire date is ( {1} )  ",
                            SelectedlimitID, expire_date.ToString("dd-MMM-yyyy"));
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }
                    else if (limitOutstanding <= 0)
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -4;
                        rv.vMsg = string.Format(
                            @"Customer limit ( {0} ) balance is not available! current balance is ( {1} )  ",
                            SelectedlimitID, limitOutstanding);
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }
                    else if (InputedAmount > limitOutstanding)
                    {
                        rvList = new List<rvDt>();
                        rv.vCode = -5;
                        rv.vMsg = string.Format(
                            @"Customer limit ( {0} ) can not be Exceed! current balance is ( {1} )  ",
                            SelectedlimitID, limitOutstanding);
                        rvList.Add(rv);
                        return rvList.ToDataTable();
                    }


                }//277 end loop



            }
            catch (Exception ex)
            {
                if (dbTrnOpen > 0)
                {
                    dbTrn.RollBack();
                    dbTrnOpen = 0;
                }

                rvList = new List<rvDt>();
                rv.vCode = -1;
                rv.vMsg = ex.Message;
                rvList.Add(rv);

            }

            param["@vCode"] = rv.vCode;
            param["@vMsg"] = rv.vMsg;

            return rvList.ToDataTable();
        }


        private class selectedlimitids_DT
        {
            public string Data { get; set; }
            public decimal Amount { get; set; }
            public int isPorcessed { get; set; }

            //DECLARE @selectedlimitids TABLE(Data VARCHAR(50),Amount DECIMAL(18,2),isPorcessed int)

        }

        private class rvDt
        {
            public string vMsg { get; set; }
            public int vCode { get; set; }
        }
        private class customer_limit_DT
        {
            public decimal customer_limit { get; set; }
            public DateTime expire_date { get; set; }
            public decimal balance { get; set; }
            public string passYN { get; set; }

            //declare @customer_limit table (customer_limit NUMERIC(18,4),expire_date DATETIME,balance NUMERIC(18,4) ,passYN VARCHAR(1)) 
        }


        private class customer_limit_info_DT
        {
            public string limit_id { get; set; }
            public string customer { get; set; }
            public string atype_code { get; set; }
            public string ref_atype_code { get; set; }
            public string main_atype_code { get; set; }
            public string revolvingYN { get; set; }
            public decimal customer_limit { get; set; }
            public DateTime expiry_date { get; set; }
            public decimal balance { get; set; }
            public string passYN { get; set; }
            public decimal uses { get; set; }
            public int isPorcessed { get; set; }


        }




    }
}
