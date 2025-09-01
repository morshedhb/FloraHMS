using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;

namespace TFDataService.DatabaseService.Procedures.BID
{
    public class wsp_get_Data_Modify_OldValue
    {
        public DataTable Execute(Dictionary<string, object> param)
        {

            string module = param["1"].toString();
            string RefNo = param["2"].toString();
            string HeadNameFull = param["3"].toString();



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



                string[] HeadValue = HeadNameFull.Split("~");
                string HeadName = HeadValue[0];
                string TableName = HeadValue[1];
                string Pk_Col = HeadValue[2];





                // sp logic will goes here...


                if (module == "LCAMND")//for LC Amendment
                {
                    string lcNO = RefNo.Split('$')[0];
                    string AmendMentNO = RefNo.Split('$')[1];

                    sql = string.Format(@"select {0} from fe_lc_open_cash_amendment where lc_no = '{1}' and amendment_number_O26E = {2}", HeadName, lcNO, AmendMentNO);

                    dt = db.GetDataTable(sql);
                }
                else if (module == "BGAMND")
                {
                    string bgNO = RefNo.Split('$')[0];
                    string AmendMentNO = RefNo.Split('$')[1];
                    sql = string.Format(@"select {0} from FX_BG_Amendment where BG_no = '{1}' and AmendmentNo= {2}", HeadName, bgNO, AmendMentNO);

                    dt = db.GetDataTable(sql);
                }
                else if (module == "SCAMND")
                {
                    string SCNO = RefNo.Split('$')[0];
                    string AmendMentNO = RefNo.Split('$')[1];
                    sql = string.Format(@"select {0} from Fe_LC_Open_Sales_Amendment where sales_cont_no = '{1}' and Serial_No='{2}'", HeadName, SCNO, AmendMentNO);

                    dt = db.GetDataTable(sql);
                }
                else if (module == "MLCAMND")
                {
                    string MLCNO = RefNo.Split('$')[0];
                    string AmendMentNO = RefNo.Split('$')[1];
                    sql = string.Format(@"select {0} from Fe_LC_Open_master_Amendment where Master_lc_no = '{1}' and Serial_No='{2}'", HeadName, MLCNO, AmendMentNO);

                    dt = db.GetDataTable(sql);
                }
                else
                {
                    sql = string.Format(@"select {0} from {2} where {3} = '{1}'", HeadName, RefNo,TableName,Pk_Col);
                    dt = db.GetDataTable(sql);
                }



                /*

                if (module == "LC")
                {
                    sql = string.Format(@"select {0} from fe_lc_open_cash where lc_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }


                if (module == "PAD")
                {
                    sql = string.Format(@"select {0} from Fe_lc_Open_pad where Accountno = '{1}'", HeadName, RefNo);
                    dt = db.GetDataTable(sql);
                }
                if (module == "ABP")
                {
                    sql = string.Format(@"select {0} from Fe_lc_open_ABP where ABP_No = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "FDBC")
                {
                    sql = string.Format(@"select {0} from fe_lc_open_bill_common where bill_no_acno = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "LDBC")
                {
                    sql = string.Format(@"select {0} from fe_lc_open_bill_common where bill_no_acno = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "FDBP")
                {
                    sql = string.Format(@"select {0} from fe_lc_open_bill_loan where bill_no_acno = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "LDBP")
                {
                    sql = string.Format(@"select {0} from fe_lc_open_bill_loan where bill_no_acno = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "LCADVICE")
                {
                    sql = string.Format(@"select {0} from fe_lc_advise where advice_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "MLC")
                {
                    sql = string.Format(@"select {0} from Fe_LC_Open_master where Master_lc_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "LCTRNSF")
                {
                    sql = string.Format(@"select {0} from fe_master_lc_transfer where transfer_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "CONTROL")
                {
                    sql = string.Format(@"select {0} from fe_LC_open_control_no where control_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "SC")
                {
                    sql = string.Format(@"select {0} from fe_lc_open_sales_contract where sales_cont_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "SG")
                {
                    sql = string.Format(@"select {0} from Fe_lc_Open_Shipping_Guarantee where SG_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "LTR")
                {
                    sql = string.Format(@"select {0} from Cus_Ac_Lim_Ltr_Sod where Accountno = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "OTHRLOAN")
                {
                    sql = string.Format(@"select {0} from Cus_Ac_Lim_Ltr_Sod where Accountno = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "EDF")
                {
                    sql = string.Format(@"select {0} from FE_LC_OPEN_EDF where Accountno = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                if (module == "BG")
                {
                    sql = string.Format(@"select {0} from FE_bank_guarantee_issue_reg where BG_no = '{1}'", HeadName, RefNo);

                    dt = db.GetDataTable(sql);
                }
                */
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }

    }
}
