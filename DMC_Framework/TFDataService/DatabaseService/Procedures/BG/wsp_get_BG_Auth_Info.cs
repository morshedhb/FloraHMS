using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;

namespace TFDataService.DatabaseService.Procedures.BG
{
    public class wsp_get_BG_Auth_Info
    {
        public DataTable Execute(Dictionary<string, object> param)
        {

            string Module = param["@Module"].toString();
            string bg_no = param["@bg_no"].toString();
            DateTime tDate = param["@tDate"].toDateTime();
            int UserCode = param["@UserCode"].toInt32();
            string BranchCode = param["@BranchCode"].toString();
            int ActionType = param["@ActionType"].toInt32();


            DataTable dt = new DataTable();
            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("Head");
            rvDt.Columns.Add("Value");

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

                if (Module == "BG")
                {
                    sql = string.Format(@"SELECT * FROM wv_FE_bank_guarantee_issue_reg WHERE BG_no = '{0}'", bg_no);
                    dt = db.GetDataTable(sql);
                }

                if (Module == "CBG")
                {
                    sql = string.Format(@"SELECT * FROM wv_fe_counter_guarantee WHERE CBG_No = '{0}'", bg_no);
                    dt = db.GetDataTable(sql);
                }
                if (Module == "BGAmend")
                {
                    string[] strs = bg_no.Split('$');

                    sql = string.Format(@"SELECT * FROM wv_FX_BG_Amendment WHERE BG_no = '{0}' and AmendmentNo = {1}", strs[0], strs[1]);
                    dt = db.GetDataTable(sql);
                }
                if (Module == "BgRenew")
                {
                    string[] strs = bg_no.Split('$');

                    sql = string.Format(@"SELECT * FROM wv_fe_bank_guarantee_Renew WHERE BG_no = '{0}' and No_of_Renew = {1}", strs[0], strs[1]);
                    dt = db.GetDataTable(sql);
                }


                if (dt.hasRow())
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        DataRow r = rvDt.NewRow();

                        r["Head"] = dc.ColumnName;
                        r["Value"] = dt.Rows[0][dc];

                        rvDt.Rows.Add(r);
                    }
                }



/*

                IF @Module = 'BG'
                BEGIN
                    SELECT GETDATE()
                END
                IF @Module = 'CBG'
                BEGIN
                    SELECT GETDATE()
                END
                IF @Module = 'BGAmend'
                BEGIN
                    SELECT GETDATE()
                END
                IF @Module = 'BgRenew'
                BEGIN
                    SELECT GETDATE()
                END

*/



            }

            catch (Exception ex)
            {
                throw ex;
            }


            rvDt.TableName = "ReturnDt";
            return rvDt;
        }

    }
}
