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
using TF_Common_Logics;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
    public class FX_FormFields_Service
    {
		string DMC_DB = "";
		string APP_DB = "";
		public FX_FormFields_Service()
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


		private DataTable getDataTable(string sql)
        {
			return sql.getDataTable();
            //DMC_All_Class rv = new DMC_All_Class();
            //string apiUrl = "";
            //SpExecute_Entity pObj = new SpExecute_Entity(); 
            //DataTable dt = new DataTable();


            //apiUrl = "TF_CommonApiUrl".getApiUrl();
            //apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            //pObj = new SpExecute_Entity(); 
            //pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
            //dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


            //return dt;
        }



		public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
			string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
			string rv = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";

			try
			{
				string rid = fParameters.FirstOrDefault(x => x.RID == "FRM20").FieldValue;
				if (mSession.appSettings.DatabaseType == "ORACLE")
				{
					sql = $@"SELECT RID FROM {DMC_DB}.FormFields WHERE RID ='{rid}' ";
				}
				else
				{
					sql = $@"SELECT RID FROM {DMC_DB}.dbo.FormFields WHERE RID ='{rid}' ";
				}

				string chkRid = sql.getValue();
				if (string.IsNullOrEmpty(chkRid))
				{
					rv = $@"0~Invalid RID. RID not Found.";
					return rv;

				}

				sql = $@"SELECT RID FROM FX_FormFields WHERE RID = '{rid}'";
				chkRid = sql.getValue();
				if (!string.IsNullOrEmpty(chkRid))
				{
					rv = $@"0~Information Already Exists. Please find and update existing information.";
					return rv;
				}

				sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
				dt = sql.ExecuteNonQuery(APP_DB);
				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

					if (vCode == "1")
					{
						rv = $@"1~{vMsg}";
					}
					else
					{
						rv = $@"0~{vMsg}";
					}
				}
				else
				{
					rv = $@"0~Save operation does not return anything";
				}

				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

			}
			catch (Exception ex)
			{
				rv = ex.Message;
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
				string rid = "";
				sql = $@"SELECT RID FROM FX_FormFields WHERE RID = '{Edit_RID}'";
				rid = sql.getValue();
				if(string.IsNullOrEmpty(rid))
				{
					rv = "0~Invalid RID";
					return rv;
				}

				int fieldIndex = fParameters.FirstOrDefault(x => x.RID == "FRM22").FieldValue.toInt32();
				if(fieldIndex>699)
				{
					rv = "0~Invalid RID. Local field modification is not allowed using this screen.";
					return rv;
				}

				string where_clause = $@"RID='{Edit_RID}'";

				sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, fMaster.TblName, where_clause);
				if (string.IsNullOrEmpty(sql))
				{
					rv = $@"0~No Update Found!";
					return rv;
				}
				dt = sql.ExecuteNonQuery(APP_DB);
				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

					if (vCode == "1")
					{
						rv = $@"1~{vMsg}";
					}
					else
					{
						rv = $@"0~{vMsg}";
					}
				}
				else
				{
					rv = $@"0~Update operation does not return anything";
				}




				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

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

        public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
            List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            if (p.FieldIndex == 0)
            {
                string rid = p.FieldValue;
                if(mSession.appSettings.DatabaseType=="ORACLE")
                {
                    dt = getDataTable($@"SELECT * FROM {DMC_DB}.FormFields WHERE RID = '{rid}'");
                }
                else
                {
                    dt = getDataTable($@"SELECT * FROM {DMC_DB}.dbo.FormFields WHERE RID = '{rid}'");
                }
                

                if(dt.hasRow())
                {
                    foreach(DataColumn dc in dt.Columns)
                    {
                        if(fList.Any(r=>r.ColName.ToUpper() == dc.ColumnName.ToUpper()))
                        {
                            if (fList.FirstOrDefault(x => x.ColName.ToUpper() == dc.ColumnName.ToUpper()).FieldDataType.toUpper().In("DATE","DATETIME","TIME","TIMESTAMP"))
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



            rv.Fields = p;
            rv.Fields_List = fList;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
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


		public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
		{
			List<string> rvList = new List<string>();
			rvList.Add("");

			try
			{
				string sql = "";
				DataTable dt = new DataTable();


				sql = $@"SELECT * FROM FX_FormFields WHERE RID = '{findText}' AND FieldIndex < 700";
				dt = sql.getDataTable(APP_DB);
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

                sql = $@"DEL INTO fx_FormFields WHERE RID = '{Ref_RID}'";
                dt = sql.ExecuteNonQuery();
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

    }



}


