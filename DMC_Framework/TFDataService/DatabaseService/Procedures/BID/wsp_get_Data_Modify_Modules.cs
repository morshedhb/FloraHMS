using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;

namespace TFDataService.DatabaseService.Procedures.BID
{
    public class wsp_get_Data_Modify_Modules
    {

        public DataTable Execute(Dictionary<string, object> param)
        {

            int userCode = param["@userCode"].toInt32();
            string branchCode = param["@branchCode"].toString();
            DateTime tDate = param["@tDate"].toDateTime();
            int florabank_id = param["@florabank_id"].toInt32();


            DataTable dt = new DataTable();

            DataTable rvDt = new DataTable();
            rvDt.Columns.Add("DataText");
            rvDt.Columns.Add("DataValue");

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


                // sp logic will goes here...


                DataRow dr1 = rvDt.NewRow();
                dr1["DataText"] = "LC";
                dr1["DataValue"] = "LC";
                rvDt.Rows.Add(dr1);


                DataRow dr2 = rvDt.NewRow();
                dr2["DataText"] = "PAD";
                dr2["DataValue"] = "PAD";
                rvDt.Rows.Add(dr2);

                DataRow dr3 = rvDt.NewRow();
                dr3["DataText"] = "ABP";
                dr3["DataValue"] = "ABP";
                rvDt.Rows.Add(dr3);

                DataRow dr4 = rvDt.NewRow();
                dr3["DataText"] = "FDBC";
                dr3["DataValue"] = "FDBC";
                rvDt.Rows.Add(dr4);

                DataRow dr5 = rvDt.NewRow();
                dr3["DataText"] = "LDBC";
                dr3["DataValue"] = "LDBC";
                rvDt.Rows.Add(dr5);

                DataRow dr6 = rvDt.NewRow();
                dr3["DataText"] = "FDBP";
                dr3["DataValue"] = "FDBP";
                rvDt.Rows.Add(dr6);

                DataRow dr7 = rvDt.NewRow();
                dr3["DataText"] = "LDBP";
                dr3["DataValue"] = "LDBP";
                rvDt.Rows.Add(dr7);

                DataRow dr8 = rvDt.NewRow();
                dr3["DataText"] = "LCADVICE";
                dr3["DataValue"] = "LCADVICE";
                rvDt.Rows.Add(dr8);

                DataRow dr9 = rvDt.NewRow();
                dr3["DataText"] = "MASTERLC";
                dr3["DataValue"] = "MLC";
                rvDt.Rows.Add(dr9);

                DataRow dr10= rvDt.NewRow();
                dr3["DataText"] = "LCAMENDMENT";
                dr3["DataValue"] = "LCAMND";
                rvDt.Rows.Add(dr10);

                DataRow dr11 = rvDt.NewRow();
                dr3["DataText"] = "LC TRANSFER";
                dr3["DataValue"] = "LCTRNSF";
                rvDt.Rows.Add(dr11);

                DataRow dr12 = rvDt.NewRow();
                dr3["DataText"] = "CONTROL NO";
                dr3["DataValue"] = "CONTROL";
                rvDt.Rows.Add(dr12);

                DataRow dr13 = rvDt.NewRow();
                dr3["DataText"] = "SALES CONTRACT";
                dr3["DataValue"] = "SC";
                rvDt.Rows.Add(dr13);

                DataRow dr14 = rvDt.NewRow();
                dr3["DataText"] = "SALES CONTRACT AMENDMENT";
                dr3["DataValue"] = "SCAMND";
                rvDt.Rows.Add(dr14);

                DataRow dr15 = rvDt.NewRow();
                dr3["DataText"] = "MASTER LC AMENDMENT";
                dr3["DataValue"] = "MLCAMND";
                rvDt.Rows.Add(dr15);

                DataRow dr16 = rvDt.NewRow();
                dr3["DataText"] = "SHIPPING GAURANTEE";
                dr3["DataValue"] = "SG";
                rvDt.Rows.Add(dr16);

                DataRow dr17 = rvDt.NewRow();
                dr3["DataText"] = "LTR";
                dr3["DataValue"] = "LTR";
                rvDt.Rows.Add(dr17);

                DataRow dr18 = rvDt.NewRow();
                dr3["DataText"] = "EDF";
                dr3["DataValue"] = "EDF";
                rvDt.Rows.Add(dr18);

                DataRow dr19 = rvDt.NewRow();
                dr3["DataText"] = "BG";
                dr3["DataValue"] = "BG";
                rvDt.Rows.Add(dr19);

                DataRow dr20 = rvDt.NewRow();
                dr3["DataText"] = "BG AMENDMENT";
                dr3["DataValue"] = "BGAMND";
                rvDt.Rows.Add(dr20);

                return rvDt;
            }
            catch (Exception ex)
            {
                rvDt = new DataTable();
            }

            return rvDt;
        }

    }
}
