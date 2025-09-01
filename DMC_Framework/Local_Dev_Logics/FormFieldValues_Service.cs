using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FBUtility;
using Microsoft.Extensions.Configuration;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
    public class FormFieldValues_Service
    {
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
        public string DoSave(FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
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

        public string DoUpdate(FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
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

        public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster f,
            List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();

            string APP_DB = "APP_DB".getSettingsValue();
            string DMC_DB = "DMC_DB".getSettingsValue();
            string LOG_DB = "LOG_DB".getSettingsValue();
            if (DMC_DB.isNullOrEmpty())
            {
                //DMC_DB = "SeegmaHMS";
            }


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

                    dt = geDataTable(sql, pObj);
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
            rv.fMaster = f;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;

        }

        protected DataTable geDataTable(string sql, SpExecute_Entity pObj)
        {
            string apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity();
            pObj.sp_name = sql;
            DataTable dt = apiUrl.PostAsync<DataTable>(pObj);
            return dt;
        }
    }
}
