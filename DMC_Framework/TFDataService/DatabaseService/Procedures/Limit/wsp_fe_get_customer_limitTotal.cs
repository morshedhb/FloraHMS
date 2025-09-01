using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;

namespace TFDataService.DatabaseService.Procedures.Limit
{
    public class wsp_fe_get_customer_limitTotal
    {

        public DataTable Execute(Dictionary<string, object> param)
        {

            string customerno = param["@customerno"].toString();
            string Vatype_code = param["@Vatype_code"].toString();
            DateTime tdate = param["@tdate"].toDateTime();


            DataTable dt = new DataTable();

            DataTable rvDT = new DataTable();
            rvDT.Columns.Add("customer_limit", typeof(decimal));
            rvDT.Columns.Add("expire_date", typeof(DateTime));
            rvDT.Columns.Add("balance", typeof(decimal));
            rvDT.Columns.Add("passYN", typeof(string));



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

                Dictionary<string, object> para = new Dictionary<string, object>();

                foreach (KeyValuePair<string, object> p in param)
                {
                    para.Add(p.Key, p.Value);
                }

                para.Add("@Total_customer_limit", "");
                para.Add("@TotalBalance", "");
                para.Add("@MaxExpireDate", "");
                para.Add("@passYN", "");

                dt = new wsp_fe_get_customer_limit().Execute(para);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow rvr = rvDT.NewRow();

                    rvr["customer_limit"] = dt.Rows[0]["Total_customer_limit"].toDecimal(2);
                    rvr["expire_date"] = dt.Rows[0]["MaxExpireDate"].toDateTime();
                    rvr["balance"] = dt.Rows[0]["TotalBalance"].toDecimal(2);
                    rvr["passYN"] = dt.Rows[0]["passYN"].toString();
                    rvDT.Rows.Add(rvr);
                }


            }
            catch (Exception ex)
            {
                rvDT.Rows.Clear();
            }

            return rvDT;
        }



    }
}
