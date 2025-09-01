using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;
using TFDataService.Common;

namespace TFDataService.DatabaseService.Procedures.Limit
{
    public class wsp_get_Cus_Limit_lines
    {
        CommonDataService cd = new CommonDataService();

        string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];

        wsp_get_customer_limit_New limit_new = new wsp_get_customer_limit_New();
        public DataTable Execute(Dictionary<string, object> param)
        {

//@customerCode VARCHAR(20),
//@atype_code VARCHAR(10),
//@AccountNo VARCHAR(50),
//@Module VARCHAR(20)

            string customerCode = param["@customerCode"].toString();
            string atype_code = param["@atype_code"].toString();
            string AccountNo = param["@AccountNo"].toString();
            string Module = param["@Module"].toString();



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

                string outputOption = "";
                string CustomerNo = "";
                int FloraBank_ID = 0;
                string LimitCustomerLimitID = "";


                sql = string.Format(@"SELECT florabank_ID FROM parameter_mstr");
                FloraBank_ID = db.ExecuteScalar(sql).toInt32();

                if (FloraBank_ID == 6)
                {
                    if (atype_code == "102")
                    {
                        atype_code = "209";
                    }
                }


                string[] sArray = customerCode.Split('$');
                customerCode = sArray[0];
                if (sArray.Length > 1)
                {
                    outputOption = sArray[1];
                }

                if (outputOption.isNullOrEmpty())
                {
                    outputOption = "1";
                }

                List<customer_limit_info_DT> customer_limit_info = new List<customer_limit_info_DT>();

                string AmendmentOperation = "";
                int AmendmentNumber = 0;
                string BgNo = "";
                decimal AvailableLimitAdjustAmount = 0;


                sql = string.Format(
                    @"SELECT limit_id,customer,atype_code,ref_atype_code,main_atype_code,revolvingYN,customer_limit,expiry_date,0 balance,passYN,0 uses,0 isPorcessed
FROM loan_dp_limit_cust_line WHERE customer = '{0}' AND atype_code = '{1}' AND Status<>'CLOSED'", customerCode, atype_code);

                customer_limit_info = db.GetDataTable(sql).ToConvetList<customer_limit_info_DT>();

                List<customer_limit_DT> customer_limit = new List<customer_limit_DT>();
                decimal limitBalance = 0;

                string limitID = "";
                decimal Amount = 0;

                Dictionary<string,object> pDicInside = new Dictionary<string, object>();


                foreach (customer_limit_info_DT cl in customer_limit_info)
                {
                    limitID = "";
                    Amount = 0;

                    limitID = cl.limit_id;

                    customer_limit = new List<customer_limit_DT>();

                    pDicInside = new Dictionary<string, object>();
                    pDicInside.Add("@customerCode", customerCode);
                    pDicInside.Add("@atype_code", atype_code);
                    pDicInside.Add("@limitID", limitID);

                    //customer_limit = cd.GetDataTable("wsp_get_customer_limit_New", pDicInside).ToConvetList<customer_limit_DT>();

                    customer_limit = limit_new.Execute(customerCode, atype_code, limitID).ToConvetList<customer_limit_DT>();

                    limitBalance = customer_limit.FirstOrDefault().balance.toDecimal(2);

                    cl.balance = limitBalance;

                }


                int florabankId = 0;
                decimal ActualLimitBal = 0;
                string RevolvingYN = "";
                decimal ModifiedLimitBal = 0;
                string ModuleForLTR = "";
                decimal ProductLimit = 0;
                string LcNo = "";
                string BranchCode = "";
                string PAD_Ac = "";
                string LTR_Ac = "";
                decimal PAD_FC_Rate = 0;
                string TolaranceYN = "";

                decimal LC_fc_value = 0;
                decimal lc_tk_for_pad = 0;


                sql = string.Format(@"SELECT florabank_ID FROM parameter_mstr");
                florabankId = db.ExecuteScalar(sql).toInt32();

                if (Module.toUpper() == "PAD")
                {
                    sql = string.Format(@"SELECT lc_no, branch_code, BC_SELLING_Rate, toleranceYN 
		FROM Fe_lc_Open_pad WHERE Accountno = '{0}'", AccountNo);

                    dt = db.GetDataTable(sql);

                    LcNo = dt.Rows[0]["lc_no"].toString();
                    BranchCode = dt.Rows[0]["branch_code"].toString();
                    PAD_FC_Rate = dt.Rows[0]["BC_SELLING_Rate"].toDecimal(4);
                    TolaranceYN = dt.Rows[0]["toleranceYN"].toString();

                    if (TolaranceYN.isNullOrEmpty())
                    {
                        TolaranceYN = "N";
                    }

                }

                if (Module == "LTR")
                {
                    sql = string.Format(@"SELECT  lc_no, Branch_Code, Offset_loan_NO
                FROM Cus_Ac_Lim_Ltr_Sod WHERE Accountno = '{0}'", AccountNo);

                    dt = db.GetDataTable(sql);

                    LcNo = dt.Rows[0]["lc_no"].toString();
                    BranchCode = dt.Rows[0]["Branch_Code"].toString();
                    PAD_Ac = dt.Rows[0]["Offset_loan_NO"].toString();
                    ModuleForLTR = Module; //dt.Rows[0]["Module"].toString();



                }//124


                if (Module == "Other_Loan")
                {
                    sql = string.Format(@"SELECT  lc_no, Branch_Code, Offset_loan_NO 
                FROM Cus_Ac_Lim_Ltr_Sod WHERE Accountno = '{0}'", AccountNo);

                    dt = db.GetDataTable(sql);

                    LcNo = dt.Rows[0]["lc_no"].toString();
                    BranchCode = dt.Rows[0]["Branch_Code"].toString();
                    PAD_Ac = dt.Rows[0]["Offset_loan_NO"].toString();
                    ModuleForLTR = Module; //dt.Rows[0]["Module"].toString();

                }//132


                foreach (customer_limit_info_DT l in customer_limit_info)//143
                {
                    limitID = l.limit_id;

                    if (l.atype_code != l.ref_atype_code)//149
                    {
                        ActualLimitBal = l.balance;
                        RevolvingYN = l.revolvingYN;
                        ProductLimit = l.customer_limit;


                        if (Module == "PAD")//153
                        {
                            if (TolaranceYN == "Y")
                            {
                                sql = string.Format(@"select dbo.fn_lc_total_val_with_tolerance('{0}','{1}','FC') from dual", LcNo, BranchCode);
                                LC_fc_value = db.ExecuteScalar(sql).toDecimal(4);

                            }
                            else
                            {
                                sql = string.Format(@"select dbo.fn_lc_total_value('{0}','{1}','FC') from dual", LcNo, BranchCode);
                                LC_fc_value = db.ExecuteScalar(sql).toDecimal(4);
                            }

                            lc_tk_for_pad = LC_fc_value * PAD_FC_Rate;

                            sql = string.Format(@"select dbo.fn_totalFC_PAD_by_LC('{0}','{1}','{2}','{3}') from dual", LcNo, BranchCode, RevolvingYN, Module);
                            decimal totalFcPADByLC = db.ExecuteScalar(sql).toDecimal(4);

                            ModifiedLimitBal = (lc_tk_for_pad - totalFcPADByLC * PAD_FC_Rate).toDecimal(2);

                            l.balance = ModifiedLimitBal;

                        }//179

                        if (Module == "LTR") //180
                        {
                            sql = string.Format(@"select dbo.wfn_totalAmount_byLC('{0}','{1}','{2}') from dual", LcNo, BranchCode, ModuleForLTR);
                            decimal totalAmount_byLC = db.ExecuteScalar(sql).toDecimal(4);

                            ModifiedLimitBal = ProductLimit - totalAmount_byLC;

                            l.balance = ModifiedLimitBal;
                        }//193

                        if (Module == "Other_Loan") //194
                        {
                            sql = string.Format(@"select dbo.wfn_totalAmount_byLC('{0}','{1}','{2}') from dual", LcNo, BranchCode, ModuleForLTR);
                            decimal totalAmount_byLC = db.ExecuteScalar(sql).toDecimal(4);

                            ModifiedLimitBal = ProductLimit - totalAmount_byLC;

                            l.balance = ModifiedLimitBal;
                        }//201



                    }//213

                    l.isPorcessed = 0;

                }//227 end while



                decimal topProductLimitAmount = 0;
                string ThisProductLimitId = "";
                string TopProductLimitId = "";
                decimal ThisProductCalculatedBalance = 0;

                foreach (customer_limit_info_DT l in customer_limit_info) //244
                {
                    ThisProductLimitId = l.limit_id;
                    ThisProductCalculatedBalance = l.balance;

                    sql = string.Format(@"SELECT main_limit_id from loan_dp_limit_cust_line WHERE limit_id = '{0}'", ThisProductLimitId);
                    TopProductLimitId = db.ExecuteScalar(sql).toString();

                    sql = string.Format(@"SELECT customer_limit from loan_dp_limit_cust_line WHERE limit_id = '{0}'", TopProductLimitId);
                    topProductLimitAmount = db.ExecuteScalar(sql).toDecimal(2);

                    if (ThisProductCalculatedBalance > topProductLimitAmount)
                    {
                        l.balance = topProductLimitAmount;
                    }

                    l.isPorcessed = 1;
                }//259 End While

                foreach (var l in customer_limit_info)
                {
                    l.isPorcessed = 0;
                }


                DataTable BGLimTrnDT = new DataTable();
                BGLimTrnDT.Columns.Add("limit_id");
                BGLimTrnDT.Columns.Add("LimitInfo");

                if (Module == "BGLimTrn")
                {

                    foreach (customer_limit_info_DT l in customer_limit_info)
                    {

                        DataRow dr = BGLimTrnDT.NewRow();

                        dr["limit_id"] = l.limit_id;
                        dr["LimitInfo"] = string.Format(@"{0} >> {1} >> {2} >> {3}", l.limit_id,
                            l.expiry_date.toDateTime().ToString("dd-MMM-yyyy"), l.balance.toDecimal(2), l.revolvingYN);

                        BGLimTrnDT.Rows.Add(dr);
                    }

                    return BGLimTrnDT;
                }//282


                if (Module == "BGAMEND")
                {
                    string[] Str_Array = AccountNo.Split('$');

                    BgNo = Str_Array[0];
                    AmendmentNumber = Str_Array[1].toInt32();

                    sql = string.Format(
                        @"SELECT dbo.ALLTRIM(OperationType) FROM FX_BG_Amendment WHERE BG_no = '{0}' AND AmendmentNo = {1}", BgNo, AmendmentNumber);
                    AmendmentOperation = db.ExecuteScalar(sql).toString();

                }//292



                if (Module == "BG")
                {
                    BgNo = AccountNo;

                }//297



                if (Module.In("BG", "BGAMEND"))
                {

                    sql = string.Format(@"SELECT LimitCustomerLimitID FROM FE_bank_guarantee_issue_reg WHERE BG_no = '{0}'", BgNo);
                    LimitCustomerLimitID = db.ExecuteScalar(sql).toString();
                    
                    foreach (customer_limit_info_DT l in customer_limit_info)
                    {
                        if (l.limit_id == LimitCustomerLimitID)
                        {
                            rv = new rvDt();

                            rv.limit_id = l.limit_id;
                            rv.customer = l.customer;
                            rv.atype_code = l.atype_code;
                            rv.ref_atype_code = l.ref_atype_code;
                            rv.main_atype_code = l.main_atype_code;
                            rv.revolvingYN = l.revolvingYN;
                            rv.passYN = l.passYN;
                            rv.customer_limit = l.customer_limit;
                            rv.expiry_date = l.expiry_date;
                            rv.balance = l.balance;
                            rv.uses = l.uses;

                            rvList.Add(rv);
                        }
                    }

                    DataTable bgDT = rvList.ToDataTable();
                    return bgDT;


                }//313



                if (florabankId.In(10, 3))
                {//322

                    if (Module.In("PAD", "Other_Loan"))
                    {
                        string lcTypeCodeForLC = "";

                        sql = string.Format(@"SELECT dbo.ALLTRIM(lc_type) FROM fe_lc_open_cash WHERE lc_no = '{0}'", LcNo);
                        lcTypeCodeForLC = db.ExecuteScalar(sql).toString();

                        DataTable lclimitidstable = new DataTable();
                        //lclimitidstable.Columns.Add("LimitId");
                        DataTable padlimitidstable = new DataTable();
                        //padlimitidstable.Columns.Add("LimitId");


                        sql = string.Format(@"SELECT DISTINCT limit_id FROM Non_Fund_limit_acc_line WHERE accountno = '{0}'", LcNo);
                        lclimitidstable = db.GetDataTable(sql);

                        sql = string.Format(@"SELECT limit_id FROM loan_dp_limit_cust_line 
			WHERE atype_code = '{0}' AND ref_atype_code = '{1}' AND customer = '{2}'", atype_code, lcTypeCodeForLC, customerCode);
                        padlimitidstable = db.GetDataTable(sql);


                        if (padlimitidstable != null && padlimitidstable.Rows.Count > 0)
                        {
                            foreach (customer_limit_info_DT l in customer_limit_info)
                            {
                                if (padlimitidstable.Select(string.Format(@"limit_id = '{0}'", l.limit_id)).Length > 0
                                    
                                    || (l.atype_code == atype_code && l.ref_atype_code == atype_code &&
                                        l.main_atype_code == atype_code)

                                    )
                                {
                                    rv = new rvDt();

                                    rv.limit_id = l.limit_id;
                                    rv.customer = l.customer;
                                    rv.atype_code = l.atype_code;
                                    rv.ref_atype_code = l.ref_atype_code;
                                    rv.main_atype_code = l.main_atype_code;
                                    rv.revolvingYN = l.revolvingYN;
                                    rv.passYN = l.passYN;
                                    rv.customer_limit = l.customer_limit;
                                    rv.expiry_date = l.expiry_date;
                                    rv.balance = l.balance;
                                    rv.uses = l.uses;

                                    rvList.Add(rv);

                                }
                            }
                        }

                    }


                    DataTable PAD_DT = rvList.ToDataTable();
                    return PAD_DT;

                }//350



                foreach (customer_limit_info_DT l in customer_limit_info)
                {
                    rv = new rvDt();

                    rv.limit_id = l.limit_id;
                    rv.customer = l.customer;
                    rv.atype_code = l.atype_code;
                    rv.ref_atype_code = l.ref_atype_code;
                    rv.main_atype_code = l.main_atype_code;
                    rv.revolvingYN = l.revolvingYN;
                    rv.passYN = l.passYN;
                    rv.customer_limit = l.customer_limit;
                    rv.expiry_date = l.expiry_date;
                    rv.balance = l.balance;
                    rv.uses = l.uses;

                    rvList.Add(rv);
                }




                /*

		SELECT limit_id,customer,atype_code,ref_atype_code,main_atype_code,revolvingYN,passYN,customer_limit,expiry_date,balance,uses FROM @customer_limit_info
                 
                 */



            }
            catch (Exception ex)
            {
                if (dbTrnOpen > 0)
                {
                    dbTrn.RollBack();
                    dbTrnOpen = 0;
                }

                rvList = new List<rvDt>();
                //rv.vCode = -1;
                //rv.vMsg = ex.Message;
                rvList.Add(rv);

            }


            DataTable rvDtTable = rvList.ToDataTable();
            return rvDtTable;
        }

        private class rvDt
        {
//SELECT limit_id,customer,atype_code,ref_atype_code,main_atype_code,revolvingYN,passYN,customer_limit,expiry_date,balance,uses FROM @customer_limit_info

            public string limit_id { get; set; }
            public string customer { get; set; }
            public string atype_code { get; set; }
            public string ref_atype_code { get; set; }
            public string main_atype_code { get; set; }
            public string revolvingYN { get; set; }
            public string passYN { get; set; }
            public decimal customer_limit { get; set; }
            public DateTime expiry_date { get; set; }
            public decimal balance { get; set; }
            public decimal uses { get; set; }

        }

        private class customer_limit_info_DT
        {
//declare @customer_limit_info table (limit_id VARCHAR (50),customer VARCHAR(50),atype_code VARCHAR(10),ref_atype_code VARCHAR(10),main_atype_code VARCHAR(10),
//revolvingYN VARCHAR(10),customer_limit NUMERIC(18,2),expiry_date DATETIME,balance NUMERIC(18,2) ,passYN VARCHAR(10), uses numeric(18,2),isPorcessed int) 

            public string limit_id { get; set; }
            public string customer { get; set; }
            public string atype_code { get; set; }
            public string ref_atype_code { get; set; }
            public string main_atype_code { get; set; }
            public string revolvingYN { get; set; }
            public string passYN { get; set; }
            public decimal customer_limit { get; set; }
            public DateTime expiry_date { get; set; }
            public decimal balance { get; set; }
            public decimal uses { get; set; }
            public int isPorcessed { get; set; }


        }

        private class customer_limit_DT
        {
            //declare @customer_limit table (customer_limit NUMERIC(18,4),expire_date DATETIME,balance NUMERIC(18,4) ,passYN VARCHAR(1)) 

            public decimal customer_limit { get; set; }
            public DateTime expire_date { get; set; }
            public decimal balance { get; set; }
            public string passYN { get; set; }

        }


    }
}
