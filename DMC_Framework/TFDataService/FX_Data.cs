using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
//using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BR.Common.DataService;
using FBUtility;
using TFDataService.Common;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;
using FB_DB_Query;


namespace TFDataService
{
    public class FX_Data
    {
        public FormSettings formSettings { get; set; } = new FormSettings();

        public FX_Data() { }
        public FX_Data(FormSettings _formSettings)
        {
			formSettings = _formSettings;
		}


        public DataTable getDt(DbAgent db, string sql)
        {
            DataTable dt = new DataTable();
            string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

            CommonDataService comData = new CommonDataService();
            string app_db_name = db.objSqlConnection.Database;
            try
            {
                //sql = sql.ToUpper();


                if (DatabaseType == "ORACLE")
                {
                    if (sql.Split(" ")[0].toUpper() == "EXEC")
                    {
                        string spName = comData.getSpName(sql);
                        Dictionary<string, object> pDic = comData.getParamForSPFromSQL_ORACLE(sql);


                        //List<SQLParam> param = comData.getParamForInlineSP(db, spName, pDic);
                        List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, app_db_name);

                        //db.BeginTransaction(); this line will execute from call method
                        dt = db.GetDataTable(spName, param);
                        //db.CommitTransaction();

                        if (dt.hasRow())
                        {

                        }
                        else
                        {
                            if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
                            {
                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        string colName = p.Name;
                                        if (colName.StartsWith("V_"))
                                        {
                                            colName = colName.Remove(0, 2);
                                        }
                                        dt.Columns.Add(colName);
                                    }
                                }

                                DataRow dr = dt.NewRow();

                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        string colName = p.Name;
                                        if (colName.StartsWith("V_"))
                                        {
                                            colName = colName.Remove(0, 2);
                                        }
                                        dr[colName] = p.Value;
                                    }
                                }

                                dt.Rows.Add(dr);
                            }
                        }



                    }
                    else
                    {
                        sql = sql.Replace("^", ",");
                        dt = db.GetDataTable(sql);
                    }
                }
                else
                {
                    if (sql.Split(" ")[0].toUpper() == "EXEC")
                    {
                        string spName = comData.getSpName(sql);
                        Dictionary<string, object> pDic = comData.getParamForSPFromSQL_SQL(sql);




                        string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());
                        var db_1 = DBCon.GetCon("ConStr", formSettings);
                        DataTable tDt = db_1.GetDataTable(tsql);
                        if (tDt != null && tDt.Rows.Count > 0)
                        {
                            dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
                            return dt;
                        }






                        //List<SQLParam> param = getParamForInlineSP(db, spName, pDic);
                        List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, app_db_name);

                        dt = db.GetDataTable(spName, param);

                        if (dt.hasRow())
                        {

                        }
                        else
                        {
                            if (param.Count(p => p.Direction == ParameterDirection.InputOutput ||
                                     p.Direction == ParameterDirection.Output) > 0)
                            {
                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dt.Columns.Add(p.Name.Replace("@", ""));
                                    }
                                }

                                DataRow dr = dt.NewRow();

                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dr[p.Name.Replace("@", "")] = p.Value.toString();
                                    }
                                }

                                dt.Rows.Add(dr);
                            }
                        }

                    }
                    else
                    {
                        sql = sql.Replace("^", ",");
                        dt = db.GetDataTable(sql);
                    }
                }


            }
            catch (Exception ex)
            {
                dt = new DataTable();
                throw ex;
            }
            return dt;
        }

        public DataTable getDt(string sql)
        {
            #region commented at 17-10-2022
            /*
            CommonDataService comData = new CommonDataService();

            var db = DBCon.GetCon("ConStr");

            DataTable dt = new DataTable();
            string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");


            try
            {
                //sql = sql.ToUpper();

                if (DatabaseType == "ORACLE")
                {
                    if (sql.Split(" ")[0].toUpper() == "EXEC")
                    {
                        string spName = comData.getSpName(sql);
                        Dictionary<string, object> pDic = comData.getParamForSPFromSQL_ORACLE(sql);


                        //List<SQLParam> param = comData.getParamForInlineSP(db, spName, pDic);
                        List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, "SeegmaHMS");

                        db.BeginTransaction(); //this line will execute from call method
                        dt = db.GetDataTable(spName, param);
                        db.CommitTransaction();

                        if (dt.hasRow())
                        {

                        }
                        else
                        {
                            if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
                            {
                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dt.Columns.Add(p.Name);
                                    }
                                }

                                DataRow dr = dt.NewRow();

                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dr[p.Name] = p.Value;
                                    }
                                }

                                dt.Rows.Add(dr);
                            }
                        }



                    }
                    else
                    {
                        sql = sql.Replace("^", ",");
                        dt = db.GetDataTable(sql);
                    }
                }
                else
                {
                    if (sql.Split(" ")[0].toUpper() == "EXEC")
                    {
                        string spName = comData.getSpName(sql);
                        Dictionary<string, object> pDic = comData.getParamForSPFromSQL_SQL(sql);


                        string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                        DataTable tDt = db.GetDataTable(tsql);
                        if (tDt != null && tDt.Rows.Count > 0)
                        {
                            dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
                            return dt;
                        }


                        //List<SQLParam> param = comData.getParamForInlineSP(db, spName, pDic);
                        List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, "SeegmaHMS");

                        dt = db.GetDataTable(spName, param);

                        if (dt.hasRow())
                        {

                        }
                        else
                        {
                            if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
                            {
                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dt.Columns.Add(p.Name.Replace("@", ""));
                                    }
                                }

                                DataRow dr = dt.NewRow();

                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dr[p.Name.Replace("@", "")] = p.Value;
                                    }
                                }

                                dt.Rows.Add(dr);
                            }
                        }

                    }
                    else
                    {
                        sql = sql.Replace("^", ",");
                        dt = db.GetDataTable(sql);
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
            */
            #endregion


            DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            pObj.formSettings = formSettings;
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = "APP_DB".getSettingsValue();
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

            return dt;


        }





        public DataTable getDt(string sql, string app_db_name)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = app_db_name;
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

            return dt;

            //CommonDataService comData = new CommonDataService();

            //var db = DBCon.GetCon("ConStr");

            //DataTable dt = new DataTable();
            //string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");


            //try
            //{
            //    //sql = sql.ToUpper();

            //    if (DatabaseType == "ORACLE")
            //    {
            //        if (sql.Split(" ")[0].toUpper() == "EXEC")
            //        {
            //            string spName = comData.getSpName(sql);
            //            Dictionary<string, object> pDic = comData.getParamForSPFromSQL_ORACLE(sql);


            //            //List<SQLParam> param = comData.getParamForInlineSP(db, spName, pDic);
            //            List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, app_db_name);

            //            db.BeginTransaction(); //this line will execute from call method
            //            dt = db.GetDataTable(spName, param);
            //            db.CommitTransaction();

            //            if (dt.hasRow())
            //            {

            //            }
            //            else
            //            {
            //                if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
            //                {
            //                    foreach (SQLParam p in param)
            //                    {
            //                        if (p.Direction == ParameterDirection.InputOutput ||
            //                            p.Direction == ParameterDirection.Output)
            //                        {
            //                            dt.Columns.Add(p.Name);
            //                        }
            //                    }

            //                    DataRow dr = dt.NewRow();

            //                    foreach (SQLParam p in param)
            //                    {
            //                        if (p.Direction == ParameterDirection.InputOutput ||
            //                            p.Direction == ParameterDirection.Output)
            //                        {
            //                            dr[p.Name] = p.Value;
            //                        }
            //                    }

            //                    dt.Rows.Add(dr);
            //                }
            //            }



            //        }
            //        else
            //        {
            //            sql = sql.Replace("^", ",");
            //            dt = db.GetDataTable(sql);
            //        }
            //    }
            //    else
            //    {
            //        if (sql.Split(" ")[0].toUpper() == "EXEC")
            //        {
            //            string spName = comData.getSpName(sql);
            //            Dictionary<string, object> pDic = comData.getParamForSPFromSQL_SQL(sql);


            //            string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

            //            DataTable tDt = db.GetDataTable(tsql);
            //            if (tDt != null && tDt.Rows.Count > 0)
            //            {
            //                dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
            //                return dt;
            //            }


            //            //List<SQLParam> param = comData.getParamForInlineSP(db, spName, pDic);
            //            List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, app_db_name);

            //            dt = db.GetDataTable(spName, param);

            //            if (dt.hasRow())
            //            {

            //            }
            //            else
            //            {
            //                if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
            //                {
            //                    foreach (SQLParam p in param)
            //                    {
            //                        if (p.Direction == ParameterDirection.InputOutput ||
            //                            p.Direction == ParameterDirection.Output)
            //                        {
            //                            dt.Columns.Add(p.Name.Replace("@", ""));
            //                        }
            //                    }

            //                    DataRow dr = dt.NewRow();

            //                    foreach (SQLParam p in param)
            //                    {
            //                        if (p.Direction == ParameterDirection.InputOutput ||
            //                            p.Direction == ParameterDirection.Output)
            //                        {
            //                            dr[p.Name.Replace("@", "")] = p.Value;
            //                        }
            //                    }

            //                    dt.Rows.Add(dr);
            //                }
            //            }

            //        }
            //        else
            //        {
            //            sql = sql.Replace("^", ",");
            //            dt = db.GetDataTable(sql);
            //        }
            //    }


            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //return dt;
        }

        public DataTable getDt_for_LocalJob(DbAgent db, string sql)
        {
            DataTable dt = new DataTable();
            string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

            string app_db_name = db.objSqlConnection.Database;

            CommonDataService comData = new CommonDataService();

            try
            {
                //sql = sql.ToUpper();

                if (DatabaseType == "ORACLE")
                {
                    if (sql.Split(" ")[0].toUpper() == "EXEC")
                    {
                        string spName = comData.getSpName(sql);
                        Dictionary<string, object> pDic = comData.getParamForSPFromSQL_ORACLE(sql);


                        //List<SQLParam> param = comData.getParamForInlineSP(db, spName, pDic);
                        List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, app_db_name);

                        //db.BeginTransaction(); this line will execute from call method
                        dt = db.GetDataTable(spName, param);
                        //db.CommitTransaction();

                        if (dt.hasRow())
                        {

                        }
                        else
                        {
                            if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
                            {
                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dt.Columns.Add(p.Name);
                                    }
                                }

                                DataRow dr = dt.NewRow();

                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dr[p.Name] = p.Value;
                                    }
                                }

                                dt.Rows.Add(dr);
                            }
                        }



                    }
                    else
                    {
                        sql = sql.Replace("^", ",");
                        dt = db.GetDataTable(sql);
                    }
                }
                else
                {
                    if (sql.Split(" ")[0].toUpper() == "EXEC")
                    {
                        string spName = comData.getSpName(sql);
                        Dictionary<string, object> pDic = comData.getParamForSPFromSQL_SQL(sql);

                        string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());
                        var db_1 = DBCon.GetCon("ConStr", formSettings);
                        DataTable tDt = db_1.GetDataTable(tsql);
                        if (tDt != null && tDt.Rows.Count > 0)
                        {
                            dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
                            return dt;
                        }

                        List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, app_db_name);

                        dt = db.GetDataTable(spName, param);

                        if (dt.hasRow())
                        {

                        }
                        else
                        {
                            if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
                            {
                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dt.Columns.Add(p.Name.Replace("@", ""));
                                    }
                                }

                                DataRow dr = dt.NewRow();

                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dr[p.Name.Replace("@", "")] = p.Value;
                                    }
                                }

                                dt.Rows.Add(dr);
                            }
                        }

                    }
                    else
                    {
                        sql = sql.Replace("^", ",");
                        dt = db.GetDataTable(sql);
                    }
                }


            }
            catch (Exception ex)
            {
                dt.Columns.Add("ErrorMessage");
                DataRow dr = dt.NewRow();
                dr["ErrorMessage"] = ex.Message;
                dt.Rows.Add(dr);
            }
            return dt;
        }


        public object getValue(string sql)
        {
            string rv = "";

            try
            {
                //sql = sql.ToUpper();
                DataTable dt = getDt(sql);
                if (dt.hasRow())
                {
                    rv = dt.Rows[0][0].toString();
                }
                else
                {
                    rv = "";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rv;
        }
        public object getValue(DbAgent db, string sql)
        {
            string rv = "";

            try
            {
                //sql = sql.ToUpper();

                DataTable dt = getDt(db, sql);
                if (dt.hasRow())
                {
                    rv = dt.Rows[0][0].toString();
                }
                else
                {
                    rv = "";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rv;
        }


        public int executeNonQuery(string sql)
        {
            int rv = 0;

            try
            {
                //sql = sql.ToUpper();

                //var db = DBCon.GetCon("ConStr");

                //rv = db.ExecuteNonQueryReturnNoOfRow(sql);



                DataTable dt = getDt(sql);
                if (dt.hasRow())
                {
                    rv = dt.Rows[0]["No_of_Rows"].toInt32();
                }
                else
                {
                    rv = 0;
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }


            return rv;
        }

        public int executeNonQuery(DbAgent db, string sql)
        {
            int rv = 0;

            try
            {
                //sql = sql.ToUpper();
                sql = sql.Replace("^", ",");

                rv = db.ExecuteNonQueryReturnNoOfRow(sql);
            }
            catch (Exception ex)
            {
                throw ex;
            }


            return rv;
        }



        #region Local Job 
        public string ExecuteLocalJob(string vRef_Id, DbAgent db, FormMaster fMaster, string fOperation, MySession mSession)
        {
            string vMsg = "";
            try
            {
                string jobSql = "";

                if (!string.IsNullOrWhiteSpace(fMaster.FormID))
                {
                    string sql = "";

                    //string tableName = fMaster.TblName;

                    sql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = '{1}'", fMaster.FormID, fOperation);

                    DataTable jobList_DT = getDt(sql);

                    if (jobList_DT.hasRow())
                    {
                        foreach (DataRow dr in jobList_DT.Rows)
                        {
                            vMsg = "1";

                            string spName = "";
                            spName = dr["sp_name"].toString();
                            string jobId = dr["job_id"].toString();
                            string form_id = dr["FormID"].toString();


                            jobSql = $@"exec {spName} '{vRef_Id}'";


                            DataTable rvDT = getDt_for_LocalJob(db, jobSql);

                            if (rvDT.hasRow())
                            {
                                if (rvDT.Columns.Contains("ErrorMessage"))
                                {
                                    //vMsg = rvDT.Rows[0]["ErrorMessage"].toString();
                                    vMsg = $@"Job ID({jobId}), Form ID({form_id}) SP Name({spName}) return error ({rvDT.Rows[0]["ErrorMessage"].toString()}).";
                                    return vMsg;
                                }
                                else
                                {
                                    if (rvDT.Columns.Contains("VCODE") || rvDT.Columns.Contains("vCode") || rvDT.Columns.Contains("V_VCODE") || rvDT.Columns.Contains("V_vCode"))
                                    {
                                        string sCode = rvDT.Rows[0][0].toString();
                                        string sMsg = rvDT.Rows[0][1].toString();

                                        if (sCode == "1")
                                        {
                                            vMsg = $@"{sCode}~{sMsg}";
                                        }
                                        else
                                        {
                                            vMsg = $@"Job ID({jobId}), Form ID({form_id}) SP Name({spName}) return Code as ({sCode}) and message as ({sMsg}).";
                                            return vMsg;
                                        }
                                    }
                                    else
                                    {
                                        vMsg = $@"Job ID({jobId}), Form ID({form_id}) SP Name({spName}) does not return any vCode or vMsg.";
                                        return vMsg;
                                    }

                                }
                            } // rvDT.hasRow()
                            else
                            {
                                vMsg = $@"Job ID({jobId}), Form ID({form_id}) SP Name({spName}) does not return anything.";
                                return vMsg;
                            }







                        }//foreach (DataRow dr in jobList_DT.Rows)


                    }//if (jobList_DT.hasRow())
                }
            }
            catch (Exception ex)
            {
                vMsg = ex.Message;
            }


            return vMsg;
        }

        public string ExecuteLocalJob(string vRef_Id, DbAgent db, FormMaster fMaster, string fOperation, MySession mSession, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo)
        {
            //string queryValue = getSPValues("dwsp_Save_LC_Validation", fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);

            string vMsg = "";
            try
            {
                string jobSql = "";
                string sql = "";

                #region Local Job Operation

                if (!string.IsNullOrWhiteSpace(fMaster.FormID))
                {

                    //string tableName = fMaster.TblName;

                    //Below query table ( FX_Form_Operation_Jobs ) contain only Sql Routine
                    sql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = '{1}'", fMaster.FormID, fOperation);

                    DataTable jobList_DT = getDt(sql);

                    if (jobList_DT.hasRow())
                    {
                        foreach (DataRow dr in jobList_DT.Rows)
                        {
                            vMsg = "1";

                            string spName = "";
                            spName = dr["sp_name"].toString();
                            string jobId = dr["job_id"].toString();
                            string form_id = dr["FormID"].toString();



                            string queryValue = getSPValues(vRef_Id, fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);



                            //jobSql = $@"exec {spName} '{vRef_Id}'";
                            jobSql = $@"exec {spName} {queryValue}";







                            DataTable rvDT = getDt_for_LocalJob(db, jobSql);

                            if (rvDT.hasRow())
                            {
                                if (rvDT.Columns.Contains("ErrorMessage"))
                                {
                                    //vMsg = rvDT.Rows[0]["ErrorMessage"].toString();
                                    vMsg = $@"Job ID({jobId}), Form ID({form_id}) SP Name({spName}) return error ({rvDT.Rows[0]["ErrorMessage"].toString()}).";
                                    return vMsg;
                                }
                                else
                                {
                                    if (rvDT.Columns.Contains("VCODE") || rvDT.Columns.Contains("vCode") || rvDT.Columns.Contains("V_VCODE") || rvDT.Columns.Contains("V_vCode"))
                                    {
                                        string sCode = rvDT.Rows[0][0].toString();
                                        string sMsg = rvDT.Rows[0][1].toString();

                                        if (sCode == "1")
                                        {
                                            vMsg = $@"{sCode}~{sMsg}";
                                        }
                                        else
                                        {
                                            vMsg = $@"0~Job ID({jobId}), Form ID({form_id}) SP Name({spName}) return Code as ({sCode}) and message as ({sMsg}).";
                                            return vMsg;
                                        }
                                    }
                                    else
                                    {
                                        vMsg = $@"0~Job ID({jobId}), Form ID({form_id}) SP Name({spName}) does not return any vCode or vMsg.";
                                        return vMsg;
                                    }

                                }
                            } // rvDT.hasRow()
                            else
                            {
                                vMsg = $@"0~Job ID({jobId}), Form ID({form_id}) SP Name({spName}) does not return anything.";
                                return vMsg;
                            }

                        }//foreach (DataRow dr in jobList_DT.Rows)


                    }//if (jobList_DT.hasRow())
                }

                #endregion Local Job Operation


                #region Local Field Value
                /* Perfectly working but commented due to new column added to main table. 
                 * This feature need to implement through SQL sub routeen(Local Job Operation) >> FX_Form_Operation_Jobs
                 * 
                string localValues = "";

                var local_fieldList = fParameters.Where(r => r.CoreFieldYN == "N").ToList();
                if (local_fieldList.Count > 0)
                {
                    foreach (var v in local_fieldList)
                    {
                        if (localValues.isNullOrEmpty())
                        {
                            localValues = $@"{v.RID}#{v.FieldValue}";
                        }
                        else
                        {
                            localValues = $@"{localValues}~{v.RID}#{v.FieldValue}";
                        }
                    }


                    sql = $@"exec dwsp_save_local_values '{vRef_Id}','{fMaster.FormID}','{localValues.Replace(",", "^")}'";
                    DataTable dt_localValue = getDt_for_LocalJob(db, sql);

                    if (dt_localValue.hasRow())
                    {
                        if (dt_localValue.Columns.Contains("ErrorMessage"))
                        {
                            //vMsg = rvDT.Rows[0]["ErrorMessage"].toString();
                            vMsg = $@"Local Value Save function retruns error({dt_localValue.Rows[0]["ErrorMessage"].toString()})";
                            return vMsg;
                        }
                        else
                        {
                            if (dt_localValue.Columns.Contains("VCODE") || dt_localValue.Columns.Contains("vCode"))
                            {
                                string sCode = dt_localValue.Rows[0][0].toString();
                                string sMsg = dt_localValue.Rows[0][1].toString();

                                vMsg = $@"{sCode}~{sMsg}";
                            }
                            else
                            {
                                vMsg = $@"Local Value Save function (dwsp_save_local_values) does not return any vCode or vMsg.";
                                return vMsg;
                            }

                        }
                    } // rvDT.hasRow()
                    else
                    {
                        vMsg = $@"Local Value Save function (dwsp_save_local_values) does not return anything.";
                        return vMsg;
                    }
                }
                */
                #endregion Local Field Value


            }
            catch (Exception ex)
            {
                vMsg = $@"-1~{ex.Message}";
            }


            if (vMsg.isNullOrEmpty())
            {
                vMsg = "1~success";
            }

            return vMsg;
        }

        public string getSPValues(string vRef_Id, FormMaster fMaster, List<FormFields> fParameters, string sp_Name, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
        {
            fMaster.AddConsoleLog($@"Start preparing SP Values");
            string rv = "";
            string apiUrl = "";

            string ref_id = vRef_Id;
            string ActionType = "LOCAL_JOB_SP";

            //if (!Ext_Value_List.isNullOrEmpty())
            //{
            //    string[] a_array = Ext_Value_List.Split("~");
            //    if (a_array.Length > 1)
            //    {
            //        ActionType = a_array[0].toString();
            //        ref_id = a_array[1].toString();
            //    }
            //}


            string sql = string.Format(@"SELECT OBJECT_NAME,ARGUMENT_NAME,DATA_TYPE,POSITION,IN_OUT FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{0}' ORDER BY POSITION ", sp_Name.toUpper());
            fMaster.AddConsoleLog($@"Executing Query as ");
            fMaster.AddConsoleLog(sql.DoEncrypt_Log());


            DataTable spInfoDT = getDt(sql);

            fMaster.AddConsoleLog($@"Query executed without error. ");


            #region commented
            /*
            fMaster.AddConsoleLog($@"getting all fields 4 input ");
            //DataTable FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);
            DataTable FormParameterDT = fParameters.ToDataTable();



            List<FormFields> ffList = new List<FormFields>();
            ffList = FormParameterDT.ToConvetList<FormFields>();
            fMaster.AddConsoleLog($@"starting loop for setting default values and session values for allFields4input ");

            //string allScreeningRefID = getRefIDs(fMaster, fParameters);

            foreach (FormFields p in ffList)
            {
                FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();

                if (a != null && !a.FieldValue.isNullOrEmpty())
                {
                    //bid09112021>>a.FieldValue = a.FieldValue.Replace("'", "");

                    if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
                    {
                        p.FieldDateValue = a.FieldDateValue.ToLocalTime();
                    }
                    else
                    {
                        if (a.FieldValue.isNullOrEmpty())
                        {
                            p.FieldValue = a.FieldValue;
                        }
                        else
                        {
                            p.FieldValue = a.FieldValue.Replace(",", "^");
                        }
                    }
                }

                else if (!p.SessionValueToken.toString().isNullOrEmpty())
                {
                    string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
                    if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
                    {
                        p.FieldDateValue = value.toDateTime().ToLocalTime();
                    }
                    else
                    {
                        p.FieldValue = value;
                    }
                }
                // Added by zaman at 26-01-2021
                else if (!p.DefaultValues.isNullOrEmpty())
                {
                    if (p.DefaultValues == "tSysDate")
                    {
                        if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
                        {
                            p.FieldDateValue = DateTime.Now;
                        }
                        else
                        {
                            p.FieldValue = DateTime.Now.toString();
                        }
                    }
                    else
                    {
                        p.FieldValue = p.DefaultValues;
                    }
                }
                else
                {
                    //FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();
                    if (a != null && !a.FieldValue.isNullOrEmpty())
                    {
                        //bid09112021>>a.FieldValue = a.FieldValue.Replace("'", "");
                    }

                    if (a != null)
                    {
                        if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
                        {
                            p.FieldDateValue = a.FieldDateValue.ToLocalTime();
                        }
                        else
                        {
                            if (a.FieldValue.isNullOrEmpty())
                            {
                                p.FieldValue = a.FieldValue;
                            }
                            else
                            {
                                p.FieldValue = a.FieldValue.Replace(",", "^");
                            }
                        }
                    }
                }

            }

            */
            #endregion

            /* Working code commented at 19-02-2024 for resolving single Quatation issue of SP parameters
            if (spInfoDT.hasRow())
            {
                foreach (DataRow dr in spInfoDT.Rows)
                {
                    string pValue = "";
                    string pName = dr["ARGUMENT_NAME"].toString();
                    string colName = pName.Replace("@", "");
                    string In_Out = dr["IN_OUT"].toString();
                    string positon = dr["POSITION"].toString();

                    if (positon == "1")
                    {
                        pValue = ref_id;
                    }
                    else if (colName.toUpper() == "CHARGEVOUCHERINFO" || colName.toUpper() == "V_CHARGEVOUCHERINFO")
                    {
                        pValue = ChargeVoucherInfo;
                    }
                    else if (colName.toUpper() == "MARGINVOUCHERINFO" || colName.toUpper() == "V_MARGINVOUCHERINFO")
                    {
                        pValue = MarginVoucherInfo;
                    }
                    else if (colName.toUpper() == "VOUCHERDATA" || colName.toUpper() == "V_VOUCHERDATA")
                    {
                        //string tStr = $@"{CommonVoucherInfo}${fMaster.charge_voucher_opType}";
                        pValue = CommonVoucherInfo;
                    }
                    //else if (colName.toUpper() == "SCREENING_REF_IDS")
                    //{
                    //    pValue = allScreeningRefID;
                    //}
                    else if (colName.toUpper() == "AUTHORIZEKEY" || colName.toUpper() == "V_AUTHORIZEKEY")
                    {
                        pValue = $"'{ChargeVoucherInfo}'";
                    }
                    else//if sp parameter is not for voucher related
                    {
                        if (In_Out == "IN")
                        {

                            //FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();
                            //FormFields p = fParameters.Where(r =>
                            //    r.ColName.toUpper() == colName.toUpper() ||
                            //    r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();

                            FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();

                            if (p != null)
                            {
                                if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
                                {
                                    if (p.FieldDateValue == DateTime.MinValue)
                                    {
                                        if (p.SessionValueToken.isNullOrEmpty())
                                        {
                                            pValue = "NULL";
                                        }
                                        else
                                        {
                                            pValue = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
                                        }
                                    }
                                    else
                                    {
                                        pValue = string.Format(@"'{0}'", p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy"));
                                    }
                                }
                                else if (p.FieldDataType.toUpper()
                                    .In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
                                {
                                    if (p.FieldValue.isNullOrEmpty())
                                    {
                                        //pValue = "NULL";
                                        if (p.SessionValueToken.isNullOrEmpty())
                                        {
                                            pValue = "NULL";
                                        }
                                        else
                                        {
                                            pValue = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
                                        }

                                    }
                                    else
                                    {
                                        pValue = string.Format(@"{0}", p.FieldValue.toString());
                                    }
                                }
                                else
                                {
                                    if (p.FieldValue.isNullOrEmpty())
                                    {
                                        //pValue = "NULL";
                                        if (p.SessionValueToken.isNullOrEmpty())
                                        {
                                            pValue = "NULL";
                                        }
                                        else
                                        {
                                            pValue = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
                                        }

                                    }
                                    else
                                    {
                                        pValue = string.Format(@"'{0}'", p.FieldValue.Replace(",", "^"));
                                    }
                                }





                            }
                            else
                            {
                                pValue = "NULL";
                            }



                        }
                        else
                        {
                            pValue = "NULL";
                        }
                    }

                    if (pValue.isNullOrEmpty())
                    {
                        pValue = "NULL";
                    }

                    if (rv.isNullOrEmpty())
                    {
                        rv = pValue;
                    }
                    else
                    {
                        rv = string.Format(@"{0},{1}", rv, pValue);
                    }
                }
            }
            */


            if (spInfoDT.hasRow())
            {
                foreach (DataRow dr in spInfoDT.Rows)
                {
                    string pValue = "";
                    string pName = dr["ARGUMENT_NAME"].toString();
                    string colName = pName.Replace("@", "");
                    string In_Out = dr["IN_OUT"].toString();
                    string positon = dr["POSITION"].toString();

                    if (ActionType == "LOCAL_JOB_SP")
                    {
                        if (positon == "1")
                        {
                            //pValue = ref_id; //commented at 19-02-2024 by Zaman
                            pValue = $@"'{ref_id.Replace(",", "^")}'";
                        }
                        else if (colName.toUpper() == "CHARGEVOUCHERINFO" || colName.toUpper() == "V_CHARGEVOUCHERINFO")
                        {
                            //pValue = ChargeVoucherInfo;//commented at 19-02-2024 by Zaman
                            pValue = $@"'{ChargeVoucherInfo.Replace(",", "^")}'";
                        }
                        else if (colName.toUpper() == "MARGINVOUCHERINFO" || colName.toUpper() == "V_MARGINVOUCHERINFO")
                        {
                            //pValue = MarginVoucherInfo;//commented at 19-02-2024 by Zaman
                            pValue = $@"'{MarginVoucherInfo.Replace(",", "^")}'";
                        }
                        else if (colName.toUpper() == "VOUCHERDATA" || colName.toUpper() == "V_VOUCHERDATA")
                        {
                            //string tStr = $@"{CommonVoucherInfo}${fMaster.charge_voucher_opType}";
                            //pValue = CommonVoucherInfo;//commented at 19-02-2024 by Zaman
                            pValue = $@"'{CommonVoucherInfo.Replace(",", "^")}'";
                        }
                        //else if (colName.toUpper() == "SCREENING_REF_IDS" || colName.toUpper() == "V_SCREENING_REF_IDS")
                        //{
                        //    //pValue = allScreeningRefID;//commented at 19-02-2024 by Zaman
                        //    pValue = $@"'{allScreeningRefID.Replace(",", "^")}'";
                        //}
                        else if (colName.toUpper() == "AUTHORIZEKEY" || colName.toUpper() == "V_AUTHORIZEKEY")
                        {
                            pValue = $"'{ChargeVoucherInfo}'";
                        }
						else if (colName.toUpper().Contains("DMC_TXTCONTENT_"))//below code added at 26-Aug-2024
						{
							string[] rid_of_spArray = colName.Split("_");
							if (rid_of_spArray != null && rid_of_spArray.Length == 3)
							{
								string rid_of_sp = rid_of_spArray[2];
								FormFields p = fParameters.Where(r => r.RID == rid_of_sp).FirstOrDefault();
								if (p != null)
								{
									pValue = $"'{p.getTextContent()}'";
								}
							}


						}
						else//if sp parameter is not for voucher related
                        {
                            if (In_Out == "IN")
                            {

                                //FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();
                                //FormFields p = ffList.Where(r =>
                                //    r.ColName.toUpper() == colName.toUpper() ||
                                //    r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();

                                FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();

                                if (p != null)
                                {
                                    if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
                                    {
                                        if (p.FieldDateValue == DateTime.MinValue)
                                        {
                                            pValue = "NULL";
                                        }
                                        else
                                        {
                                            pValue = string.Format(@"'{0}'", p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy"));
                                        }
                                    }
                                    else if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
                                    {
                                        if (p.FieldValue.isNullOrEmpty())
                                        {
                                            pValue = "NULL";
                                        }
                                        else
                                        {
                                            if (p.Control_Type == "DD")
                                            {
                                                if (p.FieldValue.toString() == "-1")
                                                {
                                                    pValue = $@"NULL";
                                                }
                                                else
                                                {
                                                    pValue = string.Format(@"{0}", p.FieldValue.toString());
                                                }

                                            }
                                            else
                                            {
                                                pValue = string.Format(@"{0}", p.FieldValue.toString());
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (p.FieldValue.isNullOrEmpty())
                                        {
                                            pValue = "NULL";
                                        }
                                        else
                                        {
                                            if (p.Control_Type == "DD")
                                            {
                                                if (p.FieldValue.toString() == "-1")
                                                {
                                                    pValue = $@"NULL";
                                                }
                                                else
                                                {
                                                    pValue = string.Format(@"'{0}'", p.FieldValue.Replace(",", "^"));
                                                }

                                            }
                                            else
                                            {
                                                pValue = string.Format(@"'{0}'", p.FieldValue.Replace(",", "^"));
                                            }

                                        }
                                    }
                                }
                                else
                                {
                                    pValue = "NULL";
                                }
                            }
                            else
                            {
                                pValue = "NULL";
                            }
                        }
                    }//End Local Job

                    if (pValue.isNullOrEmpty())
                    {
                        pValue = "NULL";
                    }
                    else
                    {
                        pValue = pValue.Replace(",", "^");
                    }

                    if (rv.isNullOrEmpty())
                    {
                        rv = pValue;
                    }
                    else
                    {
                        rv = string.Format(@"{0},{1}", rv, pValue);
                    }
                }
            }





            return rv;
        }


        #endregion Local Job



        //private string getSpName(string sql)
        //{
        //    string[] p = sql.Split(",");

        //    string[] p1 = p[0].Split(" ");

        //    string s = p1[1].Trim();
        //    s = s.Replace("'", "");

        //    return s;
        //}
        //private Dictionary<string, object> getParamForSPFromSQL_ORACLE(string sql)
        //{

        //    Dictionary<string, object> rv = new Dictionary<string, object>();
        //    string[] p = sql.Split(",");


        //    for (int i = 0; i < p.Length; i++)
        //    {
        //        if (i == 0)
        //        {
        //            string[] p1 = p[i].Split(" ");


        //            string firstValue = "";

        //            for (int x = 0; x < p1.Length; x++)
        //            {
        //                if (x > 1)
        //                {
        //                    firstValue = $@"{firstValue}{p1[x]}";
        //                }
        //            }


        //            //string s = p1[p1.Length - 1].Trim();
        //            string s = firstValue.Trim();
        //            //bid09112021>>s = s.Replace("'", "''");
        //            if (s.Length > 2)
        //            {
        //                if (s[0].toString() == "'")
        //                {
        //                    s = s.Substring(1, s.Length - 2);
        //                }
        //            }
        //            s = s.Replace("^", ",");
        //            rv.Add((i + 1).toString(), s);
        //            continue;
        //        }

        //        string str = p[i].Trim().Trim();
        //        //bid09112021>>str = str.Replace("'", "''");
        //        if (str.Length > 2)
        //        {
        //            if (str[0].toString() == "'")
        //            {
        //                str = str.Substring(1, str.Length - 2);
        //            }
        //        }
        //        str = str.Replace("^", ",");
        //        rv.Add((i + 1).toString(), str);
        //    }


        //    return rv;
        //}
        //private Dictionary<string, object> getParamForSPFromSQL_SQL(string sql)
        //{

        //    Dictionary<string, object> rv = new Dictionary<string, object>();
        //    string[] p = sql.Split(",");


        //    for (int i = 0; i < p.Length; i++)
        //    {
        //        if (i == 0)
        //        {
        //            string[] p1 = p[i].Split(" ");


        //            string firstValue = "";

        //            for (int x = 0; x < p1.Length; x++)
        //            {
        //                if (x > 1)
        //                {
        //                    if (firstValue.isNullOrEmpty())
        //                    {
        //                        firstValue = $@"{firstValue}{p1[x]}";
        //                    }
        //                    else
        //                    {
        //                        firstValue = $@"{firstValue} {p1[x]}";
        //                    }
        //                }
        //            }


        //            //string s = p1[p1.Length - 1].Trim();
        //            string s = firstValue.Trim();
        //            //bid09112021>>s = s.Replace("'", "''");
        //            if (s.Length > 2)
        //            {
        //                if (s[0].toString() == "'")
        //                {
        //                    s = s.Substring(1, s.Length - 2);
        //                }
        //            }
        //            s = s.Replace("^", ",");
        //            rv.Add((i + 1).toString(), s);
        //            continue;
        //        }

        //        string str = p[i].Trim().Trim();
        //        //bid09112021>>str = str.Replace("'", "''");
        //        if (str.Length > 2)
        //        {
        //            if (str[0].toString() == "'")
        //            {
        //                str = str.Substring(1, str.Length - 2);
        //            }
        //        }
        //        else if (str == "''")// BID 03-01-2022
        //        {
        //            str = "";
        //        }
        //        str = str.Replace("^", ",");
        //        rv.Add((i + 1).toString(), str);
        //    }


        //    return rv;
        //}





        //private List<SQLParam> getParamForInlineSP(DbAgent db, string spName, Dictionary<string, object> parems)//for passing table type value in sp
        //{
        //    spName = spName.Trim();
        //    List<SQLParam> ParamList = new List<SQLParam>();
        //    DataTable dt = new DataTable();

        //    string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

        //    #region oracle

        //    if (DatabaseType == "ORACLE")
        //    {
        //        dt = db.GetDataTable(
        //            string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
        //                spName));

        //        if (dt == null || dt.Rows.Count <= 0)
        //        {
        //            dt = db.GetDataTable(
        //                string.Format(
        //                    @"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
        //                    spName.toUpper()));
        //        }



        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            foreach (DataRow dr in dt.Rows)
        //            {
        //                string SpParameterName = dr["ARGUMENT_NAME"].toString();
        //                string SpParameterDirection = dr["IN_OUT"].toString().ToUpper() == "IN" ? "I" : "O";
        //                string SpParameterDataType = dr["PLS_TYPE"].toString();
        //                string SpParameterPosition = dr["POSITION"].toString();
        //                ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
        //                SqlDbType pDbType = getOracleParameterDataType(SpParameterDataType);


        //                foreach (KeyValuePair<string, object> p in parems)
        //                {
        //                    string ParamPosition = p.Key.toUpper();
        //                    if (ParamPosition == SpParameterPosition)
        //                    {
        //                        string pKey = SpParameterName;

        //                        //var pValue = getValueWithTableType(pDbType, p.Value);

        //                        object pValue = new object();
        //                        if (pDirection == ParameterDirection.Output || pDirection == ParameterDirection.Output)
        //                        {
        //                            pValue = ".";
        //                        }
        //                        else
        //                        {
        //                            pValue = getValueWithTableType(pDbType, p.Value);
        //                        }

        //                        ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));

        //                        break;
        //                    }
        //                }

        //            }
        //        }
        //    }

        //    #endregion

        //    #region SQL

        //    if (DatabaseType == "SQL")
        //    {
        //        dt = db.GetDataTable(
        //            string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
        //                spName));

        //        if (dt == null || dt.Rows.Count <= 0)
        //        {
        //            dt = db.GetDataTable(
        //                string.Format(
        //                    @"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
        //                    spName.toUpper()));
        //        }



        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            foreach (DataRow dr in dt.Rows)
        //            {
        //                string SpParameterName = dr["ARGUMENT_NAME"].toString();
        //                string SpParameterDirection = dr["IN_OUT"].toString().ToUpper() == "IN" ? "I" : "O";
        //                string SpParameterDataType = dr["DATA_TYPE"].toString();
        //                string SpParameterPosition = dr["POSITION"].toString();
        //                ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
        //                SqlDbType pDbType = getParameterDataType(SpParameterDataType);


        //                foreach (KeyValuePair<string, object> p in parems)
        //                {
        //                    string ParamPosition = p.Key.toUpper();
        //                    if (ParamPosition == SpParameterPosition)
        //                    {
        //                        string pKey = SpParameterName;

        //                        var pValue = getValueWithTableType(pDbType, p.Value);

        //                        ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));

        //                        break;
        //                    }
        //                }

        //            }
        //        }
        //    }

        //    #endregion


        //    return ParamList;
        //}

        //private ParameterDirection getParameterDirection(string SpParameterDirection)
        //{
        //    ParameterDirection rv = ParameterDirection.Input;
        //    if (SpParameterDirection == "I")
        //    {
        //        rv = ParameterDirection.Input;
        //    }
        //    else if (SpParameterDirection == "O")
        //        rv = ParameterDirection.Output;
        //    else
        //    {
        //        rv = ParameterDirection.InputOutput;
        //    }
        //    return rv;
        //}

        //private SqlDbType getOracleParameterDataType(string SpParameterDataType)
        //{
        //    SqlDbType rv = SqlDbType.VarChar;

        //    if (SpParameterDataType.ToUpper() == "VARCHAR2" || SpParameterDataType.ToUpper() == "CHAR" ||
        //        SpParameterDataType.ToUpper() == "NVARCHAR2" || SpParameterDataType.ToUpper() == "TEXT" ||
        //        SpParameterDataType.ToUpper() == "NTEXT" || SpParameterDataType.ToUpper() == "NCHAR")
        //    {
        //        rv = SqlDbType.VarChar;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "NUMERIC" || SpParameterDataType.ToUpper() == "FLOAT" ||
        //             SpParameterDataType.ToUpper() == "DECIMAL" || SpParameterDataType.ToUpper() == "NUMBER")
        //    {
        //        rv = SqlDbType.Decimal;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "INT" || SpParameterDataType.ToUpper() == "BIGINT" ||
        //             SpParameterDataType.ToUpper() == "SMALLINT" || SpParameterDataType.ToUpper() == "TINYINT" ||
        //             SpParameterDataType.ToUpper() == "INTEGER")
        //    {
        //        rv = SqlDbType.Int;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "DATE" || SpParameterDataType.ToUpper() == "DATETIME")
        //    {
        //        rv = SqlDbType.DateTime;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "TABLE TYPE")
        //    {
        //        rv = SqlDbType.Structured;
        //    }
        //    else
        //    {
        //        rv = SqlDbType.VarChar;
        //    }


        //    return rv;
        //}

        //private object getValueWithTableType(SqlDbType pDbType, object p)//for passing table type value in sp
        //{
        //    object rv = new object();
        //    if (p == null)
        //    {
        //        rv = DBNull.Value;
        //    }
        //    else
        //    {
        //        if (pDbType == SqlDbType.DateTime)
        //        {
        //            if (p.toDateTime() == DateTime.MinValue)
        //            {
        //                rv = DBNull.Value;
        //            }
        //            else
        //            {
        //                rv = p.toDateTime().ToString("dd-MMM-yyyy").toDateTime();
        //            }
        //        }
        //        else if (pDbType == SqlDbType.Int || pDbType == SqlDbType.Decimal)
        //        {
        //            if (p.toString().Trim().isNullOrEmpty())
        //            {
        //                rv = DBNull.Value;
        //            }
        //            else
        //            {
        //                rv = p;
        //            }
        //        }
        //        else
        //        {
        //            rv = p;
        //        }
        //    }

        //    return rv;
        //}

        //private SqlDbType getParameterDataType(string SpParameterDataType)
        //{
        //    SqlDbType rv = SqlDbType.VarChar;

        //    if (SpParameterDataType.ToUpper() == "VARCHAR" || SpParameterDataType.ToUpper() == "CHAR" ||
        //        SpParameterDataType.ToUpper() == "NVARCHAR" || SpParameterDataType.ToUpper() == "TEXT" ||
        //        SpParameterDataType.ToUpper() == "NTEXT" || SpParameterDataType.ToUpper() == "NCHAR")
        //    {
        //        rv = SqlDbType.VarChar;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "NUMERIC" || SpParameterDataType.ToUpper() == "FLOAT" ||
        //             SpParameterDataType.ToUpper() == "DECIMAL")
        //    {
        //        rv = SqlDbType.Decimal;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "INT" || SpParameterDataType.ToUpper() == "BIGINT" ||
        //             SpParameterDataType.ToUpper() == "SMALLINT" || SpParameterDataType.ToUpper() == "TINYINT")
        //    {
        //        rv = SqlDbType.Int;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "DATE" || SpParameterDataType.ToUpper() == "DATETIME")
        //    {
        //        rv = SqlDbType.DateTime;
        //    }
        //    else if (SpParameterDataType.ToUpper() == "TABLE TYPE")
        //    {
        //        rv = SqlDbType.Structured;
        //    }
        //    else
        //    {
        //        rv = SqlDbType.VarChar;
        //    }


        //    return rv;
        //}


        public DataTable getDt_DB_Console(string sql, string app_db_name)
        {
            CommonDataService comData = new CommonDataService();

            var db = DBCon.GetCon("ConStr", formSettings);

            DataTable dt = new DataTable();
            string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");


            try
            {
                //sql = sql.ToUpper();

                if (DatabaseType == "ORACLE")
                {
                    if (sql.Split(" ")[0].toUpper() == "EXEC")
                    {
                        string spName = comData.getSpName(sql);
                        Dictionary<string, object> pDic = comData.getParamForSPFromSQL_ORACLE(sql);


                        //List<SQLParam> param = comData.getParamForInlineSP(db, spName, pDic);
                        List<SQLParam> param = comData.getParamForInlineSP(spName, pDic, app_db_name);

                        db.BeginTransaction(); //this line will execute from call method
                        dt = db.GetDataTable(spName, param);
                        db.CommitTransaction();

                        if (dt.hasRow())
                        {

                        }
                        else
                        {
                            if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
                            {
                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dt.Columns.Add(p.Name);
                                    }
                                }

                                DataRow dr = dt.NewRow();

                                foreach (SQLParam p in param)
                                {
                                    if (p.Direction == ParameterDirection.InputOutput ||
                                        p.Direction == ParameterDirection.Output)
                                    {
                                        dr[p.Name] = p.Value;
                                    }
                                }

                                dt.Rows.Add(dr);
                            }
                        }



                    }
                    else
                    {
                        sql = sql.Replace("^", ",");
                        dt = db.GetDataTable(sql);
                    }
                }
                else
                {
                    //sql = sql.Replace("^", ",");
                    dt = db.GetDataTable_DB_Console(sql);
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        public int executeNonQuery_DB_Console(string sql)
        {
            int rv = 0;

            try
            {
                //sql = sql.ToUpper();

                var db = DBCon.GetCon("ConStr", formSettings);

                rv = db.ExecuteNonQueryReturnNoOfRow_DB_Console(sql);
            }
            catch (Exception ex)
            {
                throw ex;
            }


            return rv;
        }


    }//end class


}
