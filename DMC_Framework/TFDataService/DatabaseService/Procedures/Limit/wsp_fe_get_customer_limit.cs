using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;
using TFEntity;

namespace TFDataService.DatabaseService.Procedures.Limit
{
    public class wsp_fe_get_customer_limit
    {
        public List<ReturnValue> Execute_Output(Dictionary<string, object> param)
        {
            List<ReturnValue> rvList = new List<ReturnValue>();

            decimal Total_customer_limit = 0;
            decimal TotalBalance = 0;
            DateTime MaxExpireDate = "16-Dec-1971".toDateTime();
            string passYN = "";

            DataTable dt = Execute(param);

            if (dt != null && dt.Rows.Count > 0)
            {
                Total_customer_limit = dt.Rows[0]["Total_customer_limit"].toDecimal(2);
                TotalBalance = dt.Rows[0]["TotalBalance"].toDecimal(2);
                MaxExpireDate = dt.Rows[0]["MaxExpireDate"].toDateTime();
                passYN = dt.Rows[0]["passYN"].toString();

            }

            foreach (KeyValuePair<string, object> p in param)
            {
                if (p.Key.toString().Replace("@", "") == "Total_customer_limit")
                {
                    ReturnValue rv = new ReturnValue();
                    rv.rKey = p.Key.toString();
                    rv.rValue = Total_customer_limit.toString();
                    rvList.Add(rv);
                }
                if (p.Key.toString().Replace("@", "") == "TotalBalance")
                {
                    ReturnValue rv = new ReturnValue();
                    rv.rKey = p.Key.toString();
                    rv.rValue = TotalBalance.toString();
                    rvList.Add(rv);
                }
                if (p.Key.toString().Replace("@", "") == "MaxExpireDate")
                {
                    ReturnValue rv = new ReturnValue();
                    rv.rKey = p.Key.toString();
                    rv.rValue = MaxExpireDate.ToString("dd-MMM-yyyy");
                    rvList.Add(rv);
                }
                if (p.Key.toString().Replace("@", "") == "passYN")
                {
                    ReturnValue rv = new ReturnValue();
                    rv.rKey = p.Key.toString();
                    rv.rValue = passYN;
                    rvList.Add(rv);
                }

            }


            return rvList;
        }
        public DataTable Execute(Dictionary<string, object> param)
        {

            string customerno = param["@customerno"].toString();
            string Vatype_code = param["@Vatype_code"].toString();
            DateTime tdate = param["@tdate"].toDateTime();

            decimal Total_customer_limit = param["@Total_customer_limit"].toDecimal(2);
            decimal TotalBalance = param["@TotalBalance"].toDecimal(2);
            DateTime MaxExpireDate = param["@MaxExpireDate"].toDateTime();
            string passYN = param["@passYN"].toString();


            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("Total_customer_limit", typeof(decimal));
            rvDt.Columns.Add("TotalBalance", typeof(decimal));
            rvDt.Columns.Add("MaxExpireDate", typeof(DateTime));
            rvDt.Columns.Add("passYN", typeof(string));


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

                DataTable customer_limit = new DataTable();
                customer_limit.Columns.Add("customer_limit", typeof(decimal));
                customer_limit.Columns.Add("expire_date", typeof(DateTime));
                customer_limit.Columns.Add("balance", typeof(decimal));
                customer_limit.Columns.Add("passYN", typeof(string));

                DataTable limitids = new DataTable();
                limitids.Columns.Add("limit_id", typeof(string));
                limitids.Columns.Add("isProcessed", typeof(int));


                string limitId = "";


                sql = string.Format(
                    @"SELECT limit_id,0 isProcessed FROM loan_dp_limit_cust_line WHERE customer = '{0}' AND atype_code = '{1}'", customerno, Vatype_code);

                dt = db.GetDataTable(sql);

                foreach (DataRow dr in dt.Rows)
                {
                    DataRow r = limitids.NewRow();

                    r["limit_id"] = dr["limit_id"];
                    r["isProcessed"] = dr["isProcessed"];

                    limitids.Rows.Add(r);
                }



                foreach (DataRow dr in limitids.Rows)
                {
                    limitId = dr["limit_id"].toString();

                    dt = new wsp_get_customer_limit_New().Execute(customerno, Vatype_code, limitId);

                    foreach (DataRow dataRow in dt.Rows)
                    {
                        DataRow r = customer_limit.NewRow();

                        r["customer_limit"] = dataRow["customer_limit"];
                        r["expire_date"] = dataRow["expire_date"];
                        r["balance"] = dataRow["balance"];
                        r["passYN"] = dataRow["passYN"];

                        customer_limit.Rows.Add(r);
                    }

                }

                Total_customer_limit = 0;
                TotalBalance = 0;
                MaxExpireDate = "16-Dec-1971".toDateTime();
                passYN = "";

                foreach (DataRow dr in customer_limit.Rows)
                {
                    Total_customer_limit += dr["customer_limit"].toDecimal(2);
                    TotalBalance += dr["balance"].toDecimal(2);
                    if (dr["expire_date"].toDateTime() > MaxExpireDate)
                    {
                        MaxExpireDate = dr["expire_date"].toDateTime();
                    }

                    passYN = "Y";
                }


                DataRow rvDr = rvDt.NewRow();
                rvDr["Total_customer_limit"] = Total_customer_limit;
                rvDr["TotalBalance"] = TotalBalance;
                rvDr["MaxExpireDate"] = MaxExpireDate;
                rvDr["passYN"] = passYN;
                rvDt.Rows.Add(rvDr);

            }

            catch (Exception ex)
            {
                rvDt = new DataTable();
            }



            return rvDt;
        }

    }






}
