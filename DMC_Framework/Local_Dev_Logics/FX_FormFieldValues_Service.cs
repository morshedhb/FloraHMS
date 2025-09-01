using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FB_DB_Query;
using FBUtility;
using Microsoft.Extensions.Configuration;
using Microsoft.SqlServer.Server;
using TF_Common_Logics;
using TFDataService;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
    public class FX_FormFieldValues_Service
    {
        string DMC_DB = "";
        string APP_DB = "";
        public FX_FormFieldValues_Service()
        {
            DMC_DB = FLUtil.getSettingsValue("DMC_DB");
            APP_DB = FLUtil.getSettingsValue("APP_DB");
        }
        public string GetAppSetttingsValueByKey(string KeyName)
        {
            return FLUtil.getSettingsValue(KeyName);
            /*
            var configurationBuilder = new ConfigurationBuilder();
            //var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            var path = Path.GetFullPath(Path.Combine(@"..\Shared", "sharedsettings.json"));
            if (path.isNullOrEmpty())
            {
                path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            }
            configurationBuilder.AddJsonFile(path, false);
            var root = configurationBuilder.Build();
            string connectionString = root.GetSection(KeyName).Value;
            return connectionString;
            */
        }


        public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
            string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
            string rv = "";

            string sql = "";

            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";

            try
            {
                string rid = fParameters.FirstOrDefault(x => x.RID == "FRM30").FieldValue;
                string formid = fParameters.FirstOrDefault(x => x.RID == "FRM31").FieldValue;


                sql = $@"SELECT RID FROM FX_FormFieldValues WHERE RID = '{rid}'";
                string chkrid = sql.getValue(DMC_DB);
                if (!string.IsNullOrEmpty(chkrid))
                {
                    rv = $@"0~Information Already Exists. Please find and update existing information.";
                    return rv;
                }


                sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
                dt = sql.ExecuteNonQuery(DMC_DB);
                if (dt.hasRow())
                {
                    vCode = dt.Rows[0]["vCode"].toString();
                    vMsg = dt.Rows[0]["vMsg"].toString();

                    rv = $@"{vCode}~{vMsg}.";
                }
                else
                {
                    rv = $@"0~Save operation does not return anything";
                    return rv;
                }

                fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

            }
            catch (Exception ex)
            {
                rv = ex.Message;
                return rv;
            }

            return rv;
        }

        public string DoUpdate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
           string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");

            string rv = "";

            string sql = "";

            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";
            try
            {

                string formid = fParameters.FirstOrDefault(x => x.RID == "FRM31").FieldValue;

                sql = $@"SELECT  FormID FROM fx_FormFieldValues WHERE FormID ='{formid}'";
                string exFormID = sql.getValue(DMC_DB);
                if (exFormID.isNullOrEmpty())
                {
                    sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
                }
                else
                {
                    string where_clause = $@"RID='{Edit_RID}'";
                    sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, fMaster.TblName, where_clause);
                    if (string.IsNullOrEmpty(sql))
                    {
                        rv = $@"0~No Update Found!";
                        return rv;
                    }
                }


                dt = sql.ExecuteNonQuery(DMC_DB);
                if (dt.hasRow())
                {
                    vCode = dt.Rows[0]["vCode"].toString();
                    vMsg = dt.Rows[0]["vMsg"].toString();
                    if (vCode == "1")
                    {
                        sql = $@"SELECT * FROM Form_DDFill_Parameters WHERE RID IN(SELECT RID FROM FormFieldValues WHERE FormID ='{formid}')";
                        dt = sql.getDataTable(DMC_DB);
                        if (dt.hasRow())
                        {
                            sql = $@"INPUT INTO FX_Form_DDFill_Parameters
						SELECT * FROM Form_DDFill_Parameters WHERE RID IN(SELECT RID FROM FormFieldValues WHERE FormID ='{formid}')";
                            dt = sql.ExecuteNonQuery(DMC_DB);
                            if (dt.hasRow())
                            {
                                if (dt.Rows[0]["vCode"].toString() != "1")
                                {
                                    rv = $@"0~Faield to insert drop down parameter tabale.";
                                    return rv;
                                }

                            }
                        }
                    }


                    rv = $@"{vCode}~{vMsg}";
                }
                else
                {
                    rv = $@"0~Update operation does not return anything";
                    return rv;
                }



                fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

            }
            catch (Exception ex)
            {
                rv = ex.Message;
                return rv;
            }

            return rv;
        }

        public string DoDelete(FormMaster fMaster, List<FormFields> fParameters, string Ref_RID, MySession mSession)
        {
            string rv = "";
            string sql = "";
            DataTable dt = new DataTable();
            FX_Common_Service fxCom = new FX_Common_Service();
            string vCode = "";
            string vMsg = "";
            try
            {

                sql = $@"DEL INTO FX_FormFieldValues WHERE RID = '{Ref_RID}'";
                dt = sql.ExecuteNonQuery(DMC_DB);
                if (dt.hasRow())
                {
                    vCode = dt.Rows[0]["vCode"].toString();
                    vMsg = dt.Rows[0]["vMsg"].toString();

                    if (vCode == "1")
                    {
                        rv = $@"1~Delete Successfully";
                    }
                    else
                    {
                        rv = $@"0~{vMsg}";
                    }
                }
                else
                {
                    rv = $@"0~nothing found for Delete";
                }

            }
            catch (Exception ex)
            {
                rv = ex.Message;
            }

            return rv;
        }


        public string DoValidate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
        {
            string rv = "";

            try
            {
                rv = "Success";
            }
            catch (Exception ex)
            {
                rv = ex.Message;
            }

            return rv;
        }
        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();

            FormFields p = new FormFields();
            // Do here form load event logics



            //rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = paramValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;
        }

        public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
            List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();

            #region RID No Find

            if (p.RID == "FRM30")
            {
                string FRID = p.FieldValue;
                if (!string.IsNullOrEmpty(FRID))
                {
                    if (mSession.appSettings.DatabaseType == "ORACLE")
                    {
                        sql = $@"SELECT * FROM {DMC_DB}.FormFieldValues WHERE RID ='{FRID}' ";
                    }
                    else
                    {
                        sql = $@"SELECT * FROM {DMC_DB}.dbo.FormFieldValues WHERE RID ='{FRID}' ";
                    }

                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        fList.FirstOrDefault(r => r.RID == "FRM30").FieldValue = dt.Rows[0]["RID"].toString();
                        fList.FirstOrDefault(r => r.RID == "FRM31").FieldValue = dt.Rows[0]["FormID"].toString();
                        fList.FirstOrDefault(r => r.RID == "FRM32").FieldValue = dt.Rows[0]["ValueSource"].toString();
                        fList.FirstOrDefault(r => r.RID == "FRM33").FieldValue = dt.Rows[0]["Value_Type"].toString();
                        fList.FirstOrDefault(r => r.RID == "FRM34").FieldValue = dt.Rows[0]["tSysDate"].toString();

                    }
                }
                else
                {
                    vCode = "0";
                    vMsg = "Please Input RID";
                }
            }

            #endregion



            rv.Fields = p;
            rv.Fields_List = fList;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;

        }

        protected DataTable geDataTable(string sql, SpExecute_Entity pObj)
        {
            string apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; //pObj.formSettings = fMaster.formSettings;
            DataTable dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025
            return dt;
        }

        public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
        {
            List<string> rvList = new List<string>();
            rvList.Add("");

            try
            {
                string sql = "";
                DataTable dt = new DataTable();


                sql = $@"SELECT * FROM FX_FormFieldValues WHERE RID='{findText}'";
                dt = sql.getDataTable(APP_DB);
                if (!dt.hasRow())
                {
                    sql = $@"SELECT * FROM FormFieldValues WHERE RID='{findText}'";
                    dt = sql.getDataTable(APP_DB);
                }
                if (dt.hasRow())
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        string colName = dc.ColumnName;
                        string fieldValue = dt.Rows[0][dc.ColumnName].toString();
                        var a = fParameters.FirstOrDefault(r => r.tbl_col_name.toUpper() == dc.ColumnName.toUpper());
                        if (a != null)
                        {
                            if (a.FieldDataType == "DATE" || a.FieldDataType.ToUpper() == "DATETIME")
                            {
                                a.FieldDateValue = fieldValue.toDateTime();
                            }
                            else
                            {
                                a.FieldValue = fieldValue;
                            }

                        }

                    }


                    rvList[0] = findText;

                }
                else
                {
                    rvList.Add("No record found. !!");
                }



            }
            catch (Exception ex)
            {
                rvList.Add(ex.Message);
            }


            return rvList;
        }



    }
}
