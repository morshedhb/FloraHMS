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
    public class wsp_Check_Customer_Limit
    {
        public List<ReturnValue> Execute_Output(Dictionary<string, object> param)
        {
            List<ReturnValue> rvList = new List<ReturnValue>();
            string vMsg = "";

            DataTable dt = Execute(param);

            vMsg = dt.AsEnumerable().Select(r => r.Field<string>("vMsg")).FirstOrDefault().toString();

            ReturnValue rv = new ReturnValue();

            rv.rKey = "vMsg";
            rv.rValue = vMsg;
            rvList.Add(rv);

            return rvList;
        }

        public DataTable Execute(Dictionary<string, object> param)
        {

            string customerCode = param["@customerCode"].toString();
            string atype_code = param["@atype_code"].toString();
            int florabank_ID = param["@florabank_ID"].toInt32();
            DateTime serverDate = param["@serverDate"].toDateTime();


            string vMsg = param["@vMsg"].toString();





            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("vMsg", typeof(string));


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

                vMsg = "Success";

                decimal limitBalance = 0, customer_limit = 0;
                DateTime expire_date_Limit = DateTime.MinValue;
                string passYN = "";


                Dictionary<string,object> insidePara = new Dictionary<string, object>();
                insidePara.Add("@customerno", customerCode);
                insidePara.Add("@Vatype_code", atype_code);
                insidePara.Add("@tdate", serverDate);
                insidePara.Add("@Total_customer_limit", 0);
                insidePara.Add("@TotalBalance", 0);
                insidePara.Add("@MaxExpireDate", "");
                insidePara.Add("@passYN", "");

                dt = new wsp_fe_get_customer_limit().Execute(insidePara);


                customer_limit = dt.AsEnumerable().Select(r => r.Field<decimal>("Total_customer_limit"))
                    .FirstOrDefault().toDecimal(2);

                limitBalance = dt.AsEnumerable().Select(r => r.Field<decimal>("TotalBalance"))
                    .FirstOrDefault().toDecimal(2);

                expire_date_Limit = dt.AsEnumerable().Select(r => r.Field<DateTime>("MaxExpireDate"))
                    .FirstOrDefault().toDateTime();

                passYN = dt.AsEnumerable().Select(r => r.Field<string>("passYN"))
                    .FirstOrDefault().toString();

                if (expire_date_Limit < serverDate)
                {
                    string msg = string.Format(@"Customer limit expire date is over. Limit expired at {0}",
                        expire_date_Limit.ToString("dd-MMM-yyyy"));
                    
                    rvDt.Rows.Clear();
                    DataRow rvr = rvDt.NewRow();

                    rvr["vMsg"] = msg;
                    rvDt.Rows.Add(rvr);

                    return rvDt;
                }
                else if (limitBalance <= 0)
                {
                    string msg = string.Format(@"Limit balance is not available. Available limit balance is {0}",
                        limitBalance.toDecimal(2));

                    rvDt.Rows.Clear();
                    DataRow rvr = rvDt.NewRow();

                    rvr["vMsg"] = msg;
                    rvDt.Rows.Add(rvr);

                    return rvDt;
                }


                rvDt.Rows.Clear();
                DataRow rvrFinal = rvDt.NewRow();

                rvrFinal["vMsg"] = vMsg;
                rvDt.Rows.Add(rvrFinal);

                return rvDt;


            }

            catch (Exception ex)
            {
                string msg = string.Format(ex.Message);

                rvDt.Rows.Clear();
                DataRow rvr = rvDt.NewRow();

                rvr["vMsg"] = msg;
                rvDt.Rows.Add(rvr);

                return rvDt;
            }



            return rvDt;
        }
    }
}
