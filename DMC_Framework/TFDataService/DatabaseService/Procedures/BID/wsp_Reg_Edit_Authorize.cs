using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using FBUtility;
using TFDataService.Common;
using TFEntity.BID;

namespace TFDataService.DatabaseService.Procedures.BID
{
    public class wsp_Reg_Edit_Authorize
    {

        public DataTable Execute(Dictionary<string, object> param)
        {
            string passYN = "";
            string rid_str = param["1"].toString();

            string[] rid_str_array = rid_str.Split("~");
            
            if(rid_str_array.Length > 1)
            {
                passYN = rid_str_array[1];
            }


            int rid = rid_str_array[0].toInt32();
            string passUser = param["2"].toString();
            string branchCode = param["3"].toString();
            string tDate = param["4"].toString();


            string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];

            DataTable dt = new DataTable();
            DataTable rDt = new DataTable();

            List<rvDt_dt> rvDt = new List<rvDt_dt>();

            if (passYN.isNullOrEmpty())
            {
                passYN = "Y";
            }


            if (passYN == "Y")
            {
                int dbTrnOpen = 0;
                //var db = DBCon.GetCon("ConStr");

                var db = new CommonDataService();


                var dbTrn = DBCon.GetCon("ConStr");
                try
                {



                    //var mth = new StackTrace().GetFrame(1).GetMethod();
                    //var cls = mth.ReflectedType.Name;

                    //if (cls.toString() == "ReportWebService")
                    //{
                    //    db = DBCon.GetReportCon("ConStr");
                    //    dbTrn = DBCon.GetReportCon("ConStr");
                    //}
                    //else
                    //{
                    //    db = DBCon.GetCon("ConStr");
                    //    dbTrn = DBCon.GetCon("ConStr");
                    //}


                    string dataType = "";
                    string RefColDataType = "";

                    string sql = "";

                    sql = string.Format(@"SELECT * FROM FX_Reg_Edit_Log WHERE RID = {0}", rid);

                    //dt = db.GetDataTable(sql);

                    dt = db.ReturnDataTableBySQL(sql,"");

                    FX_Reg_Edit_Log log = dt.ToConvetList<FX_Reg_Edit_Log>().FirstOrDefault();

                    if (log.passYN == "N")
                    {
                        sql = string.Format(@"exec dwsp_DataModifyAuth_Validation {0},{1},'{2}','{3}'", rid, passUser, branchCode, tDate);


                        //dt = db.GetDataTable(sql);// commented by zaman at 03-10-2023 for make compatible with Oracle

                        dt = db.ReturnDataTableBySQL(sql, "");


                        if (dt.hasRow())
                        {
                            if (dt.Rows[0]["vCode"].toString() != "1")
                            {
                                rvDt = new List<rvDt_dt>();
                                rvDt_dt r = new rvDt_dt();
                                r.vCode = dt.Rows[0]["vCode"].toString();
                                r.vMsg = dt.Rows[0]["vMsg"].toString();
                                rvDt.Add(r);

                                rDt = rvDt.ToDataTable();
                                rDt.TableName = "rvTable";
                                return rDt;

                            }
                        }

                        if(DatabaseType == "ORACLE")
                        {
                            sql = string.Format(@"SELECT * FROM SYS.ALL_TAB_COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = '{1}' ",
                                log.Table_Name.toUpper(), log.head.toUpper());
                        }
                        else
                        {
                            sql = string.Format(@"SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = '{1}' ",
                                log.Table_Name.toUpper(), log.head.toUpper());
                        }

                        //dt = db.GetDataTable(sql);

                        dt = db.ReturnDataTableBySQL(sql, "");

                        if (dt.hasRow())
                        {
                            dataType = dt.Rows[0]["DATA_TYPE"].toString();
                        }

                        if (DatabaseType == "ORACLE")
                        {
                            sql = string.Format(@"SELECT * FROM SYS.ALL_TAB_COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = '{1}' ",
                            log.Table_Name.toUpper(), log.Table_Ref_Col_Name.toUpper());
                        }
                        else
                        {
                            sql = string.Format(@"SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = '{1}' ",
                            log.Table_Name.toUpper(), log.Table_Ref_Col_Name.toUpper());
                        }

                        //dt = db.GetDataTable(sql);
                        dt = db.ReturnDataTableBySQL(sql, "");


                        if (dt.hasRow())
                        {
                            RefColDataType = dt.Rows[0]["DATA_TYPE"].toString();
                        }

                        string refNo = "";
                        string AmendNo = "";
                        string isAendmentYN = "";

                        if (log.module.toUpper().In("LCAMND", "BGAMND", "MLCAMND", "SCAMND"))
                        {
                            refNo = log.ref_no.Split('$')[0];
                            AmendNo = log.ref_no.Split('$')[1];
                            isAendmentYN = "Y";
                        }


                        if (dataType.toUpper().In("INT", "NUMBER", "NUMERIC", "DECIMAL"))
                        {
                            if (RefColDataType.toUpper().In("INT", "NUMBER", "NUMERIC", "DECIMAL"))
                            {
                                if (log.module.toUpper().In("LCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = {4} and amendment_number_O26E = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else if (log.module.toUpper().In("BGAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = {4} and AmendmentNo = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else if (log.module.toUpper().In("MLCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = {4} and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else if (log.module.toUpper().In("SCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = {4} and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = {4}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, log.ref_no);
                                }
                            }
                            else
                            {
                                if (log.module.toUpper().In("LCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = '{4}' and amendment_number_O26E = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }

                                else if (log.module.toUpper().In("BGAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = '{4}' and AmendmentNo = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }

                                else if (log.module.toUpper().In("MLCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = '{4}' and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else if (log.module.toUpper().In("SCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = '{4}' and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = {2} where {3} = '{4}'", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, log.ref_no);
                                }
                            }

                        }
                        else
                        {
                            if (RefColDataType.toUpper().In("INT", "NUMBER", "NUMERIC", "DECIMAL"))
                            {
                                if (log.module.toUpper().In("LCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = {4}  and amendment_number_O26E = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }

                                else if (log.module.toUpper().In("BGAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = {4}  and AmendmentNo = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }

                                else if (log.module.toUpper().In("MLCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = {4}  and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else if (log.module.toUpper().In("SCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = {4}  and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = {4}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, log.ref_no);
                                }
                            }
                            else
                            {
                                if (log.module.toUpper().In("LCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = '{4}' and amendment_number_O26E = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else if (log.module.toUpper().In("BGAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = '{4}' and AmendmentNo = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }

                                else if (log.module.toUpper().In("MLCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = '{4}' and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else if (log.module.toUpper().In("SCAMND"))
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = '{4}' and Serial_No = {5}", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, refNo, AmendNo);
                                }
                                else
                                {
                                    sql = string.Format(@"UPD INTO {0} set {1} = '{2}' where {3} = '{4}'", log.Table_Name, log.head,
                                        log.value, log.Table_Ref_Col_Name, log.ref_no);
                                }
                            }
                        }

                        dbTrnOpen = 1;
                        dbTrn.BeginTransaction();


                        int count = dbTrn.ExecuteNonQueryReturnNoOfRow(sql);
                        if (count > 0)
                        {


                            sql = string.Format(
                                "UPD INTO FX_Reg_Edit_Log set passYN = 'Y', passUser = {0}, passSysDate = '{1}' where RID = {2} ",
                                passUser, DateTime.Now.ToString("dd-MMM-yyyy"), rid);


                            count = dbTrn.ExecuteNonQueryReturnNoOfRow(sql);

                            if (count > 0)
                            {
                                rvDt = new List<rvDt_dt>();
                                rvDt_dt r = new rvDt_dt();
                                r.vCode = "1";
                                r.vMsg = "Operation Successfull";
                                rvDt.Add(r);
                            }

                        }


                        if (dbTrnOpen > 0)
                        {
                            dbTrn.CommitTransaction();
                            dbTrnOpen = 0;
                        }
                    }
                    else
                    {
                        rvDt = new List<rvDt_dt>();
                        rvDt_dt r = new rvDt_dt();
                        r.vCode = "0";
                        r.vMsg = "Already authorized or rejected.";
                        rvDt.Add(r);

                    }
                }
                catch (Exception ex)
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }

                    rvDt = new List<rvDt_dt>();
                    rvDt_dt r = new rvDt_dt();
                    r.vCode = "-1";
                    r.vMsg = ex.Message;
                    rvDt.Add(r);

                }

            }
            else if(passYN == "R")
            {
                var db = DBCon.GetCon("ConStr");

                string sql = string.Format(@"SELECT * FROM FX_Reg_Edit_Log WHERE RID = {0}", rid);
                dt = db.GetDataTable(sql);
                FX_Reg_Edit_Log log = dt.ToConvetList<FX_Reg_Edit_Log>().FirstOrDefault();

                if (log.passYN == "N")
                {
                    sql = $@"UPD INTO FX_Reg_Edit_Log set passYN = 'R', passUser = {passUser}, passSysDate = '{DateTime.Now.ToString("dd-MMM-yyyy")}' where RID = {rid}";

                    int count = db.ExecuteNonQueryReturnNoOfRow(sql);

                    if (count > 0)
                    {
                        rvDt = new List<rvDt_dt>();
                        rvDt_dt r = new rvDt_dt();
                        r.vCode = "1";
                        r.vMsg = "Operation Successfull";
                        rvDt.Add(r);
                    }
                }
                else
                {
                    rvDt = new List<rvDt_dt>();
                    rvDt_dt r = new rvDt_dt();
                    r.vCode = "0";
                    r.vMsg = "Already authorized or rejected.";
                    rvDt.Add(r);
                }
            }

            rDt = rvDt.ToDataTable();
            rDt.TableName = "rvTable";
            return rDt;
        }

        private class rvDt_dt
        {
            public string vCode { get; set; }
            public string vMsg { get; set; }

        }

    }


}
