using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using FB_DB_Query;
using FBUtility;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
    public class FormFields_Service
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


        private DataTable getDataTable(string sql)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity();
            pObj.sp_name = sql;
            dt = apiUrl.PostAsync<DataTable>(pObj);


            return dt;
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


            if (p.FieldIndex == 0)
            {
                string rid = p.FieldValue;
                if (!string.IsNullOrEmpty(rid))
                {
                    sql = $@"SELECT * FROM FX_FormFields WHERE RID = '{rid}'";
                    dt = sql.getDataTable(DMC_DB);
                    if (dt.hasRow())
                    {
                        rv.Fields = p;
                        rv.Fields_List = fList;
                        rv.paramValuesList = ParamValuesList;
                        rv.fMaster = f;
                        rv.vCode = "0";
                        rv.vMsg = "This Field Already Modify, Please Find and Update This Field.";

                        return rv;
                    }


                    sql = $@"SELECT * FROM FormFields WHERE RID = '{rid}'";
                    dt = sql.getDataTable(DMC_DB);
                    if (dt.hasRow())
                    {
                        if (dt.hasRow())
                        {
                            foreach (DataColumn dc in dt.Columns)
                            {
                                if (fList.Any(r => r.ColName.ToUpper() == dc.ColumnName.ToUpper()))
                                {
                                    if (fList.FirstOrDefault(x => x.ColName.ToUpper() == dc.ColumnName.ToUpper()).FieldDataType.toUpper().In("DATE", "DATETIME", "TIME", "TIMESTAMP"))
                                    {
                                        fList.FirstOrDefault(x => x.ColName.ToUpper() == dc.ColumnName.ToUpper()).FieldDateValue = dt.Rows[0][dc.ColumnName].toDateTime();
                                    }
                                    else
                                    {
                                        fList.FirstOrDefault(x => x.ColName.ToUpper() == dc.ColumnName.ToUpper()).FieldValue = dt.Rows[0][dc.ColumnName].toString();
                                    }
                                }
                            }
                        }
                    }
                }





            }



            rv.Fields = p;
            rv.Fields_List = fList;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = f;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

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



            //loadPage_Event(p, fParameters, mSession);




            //rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = paramValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;
        }







    }



}


