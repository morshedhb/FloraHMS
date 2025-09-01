using FBUtility;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using TFEntity;
using TFEntity.DMC;
using TFEntity.DataService;
using TFEntity.DMC.Voucher;
using TFEntity.SessionEntity.Voucher;
using DB_Objects.SP;
using System.Net.Sockets;
using Microsoft.SqlServer.Server;
using System.Collections;
using static OfficeOpenXml.ExcelErrorValue;
using System.Security.Cryptography;
using System.Xml.Linq;
using TFDataService;
//using Unity.Interception.PolicyInjection.MatchingRules;
using Newtonsoft.Json.Linq;
using DB_Objects;
using FB_DB_Query;
using System.Drawing;
using System.Reflection.Metadata;
using System.Net;
using TFDataService.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Utility;
using System.Numerics;
using TFEntity.Common;
using Flora.Common;
using TFEntity.AppSettings;

namespace TF_Common_Logics
{
	public class DMC_Service
	{
		public FormSettings formSettings { get; set; } = new FormSettings();

		string DMC_DB = "";
		string APP_DB = "";
		string LOG_DB = "";

		string FormMstr_CacheYN = "N";
		string FormFields_CacheYN = "N";
		string form_innerForms_CacheYN = "N";
		string FormFieldValues_CacheYN = "N";
		string Form_Operation_CacheYN = "N";
		string FX_Form_Operation_CacheYN = "N";

		//DMC_CacheYN_Entity dmcCache = new DMC_CacheYN_Entity();
		public DMC_Service()
		{
			try
			{
				doConstructorMethod();
			}
			catch (Exception ex)
			{

			}
		}

		public void doConstructorMethod()
		{
			DMC_DB = "DMC_DB".getSettingsValue();
			APP_DB = "APP_DB".getSettingsValue();
			LOG_DB = "LOG_DB".getSettingsValue();
			if (DMC_DB.isNullOrEmpty())
			{
				DMC_DB = "SeegmaHMS";
			}

			//dmcCache.FormMstr_CacheYN = "FormMstr_CacheYN".getSettingsValue();
			//dmcCache.FormFields_CacheYN = "FormFields_CacheYN".getSettingsValue();
			//dmcCache.form_innerForms_CacheYN = "form_innerForms_CacheYN".getSettingsValue();
			//dmcCache.FormFieldValues_CacheYN = "FormFieldValues".getSettingsValue();
			//dmcCache.Form_Operation_CacheYN = "Form_Operation_CacheYN".getSettingsValue();
			//dmcCache.FX_Form_Operation_CacheYN = "FX_Form_Operation_CacheYN".getSettingsValue();
			//dmcCache.FX_Form_TempFile_Name_RID_CacheYN = "FX_Form_TempFile_Name_RID_CacheYN".getSettingsValue();
			//dmcCache.Form_Meta_Info_CacheYN = "Form_Meta_Info_CacheYN".getSettingsValue();
		}


		public DMC_Service(FormSettings _formSettings)
		{
			try
			{
				formSettings = _formSettings;
				doConstructorMethod();
			}
			catch (Exception ex)
			{

			}

		}





		public string GetAppSetttingsValueByKey(string KeyName)
		{
			return KeyName.getSettingsValue();
		}
		public string GetApiUrl()
		{
			return "dmcApiUrl".getSettingsValue();
		}
		public string GetApiUrl_2ndCon()
		{
			return "TF_2ndConApiUrl".getSettingsValue();

		}

		public DataTable getDataTable_Ext(string sql, FormMaster fMaster)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();
			DataTable dt = new DataTable();


			apiUrl = "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
			pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
			if (fMaster.app_db_name.isNullOrEmpty())
			{
				pObj.app_db_name = GetAppSetttingsValueByKey("APP_DB");
			}
			else
			{
				pObj.app_db_name = fMaster.app_db_name;
			}
			dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


			return dt;
		}
		public DMC_All_Class GetApiResponse_SAVE(DMC_All_Class formInputObj)
		{
			return formInputObj.getApiResponse("DoSave");
		}
		public DMC_All_Class GetApiResponse_DoVoucher(DMC_All_Class formInputObj)
		{
			return formInputObj.getApiResponse("DoVoucher");

		}
		public DMC_All_Class GetApiResponse_General(DMC_All_Class formInputObj, string MethodName)
		{
			return formInputObj.getApiResponse(MethodName);
		}
		public DataTable GetApiResponse_AUTH(DMC_All_Class formInputObj)
		{
			return formInputObj.getApiResponse_dt("DoAuth");
		}
		public DMC_All_Class GetApiResponse_LossFocus(DMC_All_Class formInputObj)
		{
			return formInputObj.getApiResponse("DoLossFocus");
		}
		public DMC_All_Class GetApiResponse_MODIFY(DMC_All_Class formInputObj)
		{
			return formInputObj.getApiResponse("DoModifyApply");
		}

		public DataTable getDataTable_Ext(string sql)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();
			DataTable dt = new DataTable();


			apiUrl = "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
			pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			pObj.app_db_name = GetAppSetttingsValueByKey("APP_DB");
			dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


			return dt;
		}
		public DataTable getDataTable_Ext(string sql, string app_db_name)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();
			DataTable dt = new DataTable();


			apiUrl = "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
			pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			if (app_db_name.isNullOrEmpty())
			{
				pObj.app_db_name = GetAppSetttingsValueByKey("APP_DB");
			}
			else
			{
				pObj.app_db_name = app_db_name;
			}
			dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


			return dt;
		}


		public DataTable getDataTable(string Query, string app_db_name)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string apiUrl = GetApiUrl();
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				SpExecute_Entity pObj = new SpExecute_Entity();
				pObj.formSettings = formSettings;
				pObj.sp_name = Query;

				if (app_db_name.isNullOrEmpty())
				{
					pObj.app_db_name = GetAppSetttingsValueByKey("APP_DB");
				}
				else
				{
					pObj.app_db_name = app_db_name;
				}

				//rvDt = apiUrl.PostAsync<DataTable>(pObj); // this is DMC api
				rvDt = pObj.getDataTable_DMC();

			}
			catch (Exception ex)
			{
				rvDt = new DataTable();
			}

			return rvDt;
		}
		public DataTable getDataTable(string Query)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string apiUrl = GetApiUrl();
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				SpExecute_Entity pObj = new SpExecute_Entity();
				pObj.formSettings = formSettings;
				pObj.sp_name = Query;

				//rvDt = apiUrl.PostAsync<DataTable>(pObj); // this is DMC api
				rvDt = pObj.getDataTable_DMC();

			}
			catch (Exception ex)
			{
				rvDt = new DataTable();
			}

			return rvDt;
		}

		public string getScalerValue(string Query, string app_db_name)
		{
			DataTable rvDt = new DataTable();
			string rv = "";
			try
			{
				rvDt = getDataTable_Ext(Query, app_db_name);
				if (rvDt.hasRow())
				{
					rv = rvDt.Rows[0][0].toString();
				}
				else
				{
					rv = "";
				}
			}
			catch (Exception ex)
			{
				//rv = "";
				throw ex;
			}

			return rv;
		}
		public DataTable getDataTable_Ext_2ndCon(string Query, FormMaster fMaster)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string apiUrl = GetApiUrl_2ndCon();
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
				SpExecute_Entity pObj = new SpExecute_Entity();
				pObj.formSettings = formSettings;
				pObj.sp_name = Query;
				if (fMaster.app_db_name.isNullOrEmpty())
				{
					pObj.app_db_name = GetAppSetttingsValueByKey("APP_DB");
				}
				else
				{
					pObj.app_db_name = fMaster.app_db_name;
				}

				rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getDataTable_Ext_2ndCon Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				rvDt = new DataTable();
			}

			return rvDt;
		}

		public List<FormFields> GetAllFieldsWithDefaultValues(FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
		{
			List<FormFields> ffList = new List<FormFields>();
			try
			{

				#region Get Data From DMC API
				string apiUrl = "";

				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				//var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				apiUrl = root.GetSection("dmcApiUrl").Value;




				apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input",
					fMaster.FormID, mSession.CurrentUser.user_code);
				//DataTable FormParameterDT = Get<DataTable>(apiUrl);
				DataTable FormParameterDT = new DataTable();


				using (var client = new HttpClient())
				{
					client.BaseAddress = new Uri(apiUrl);
					client.DefaultRequestHeaders.Accept.Clear();
					client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

					var response = client.GetAsync(apiUrl);
					if (response.Result.IsSuccessStatusCode)
					{
						var data = response.Result.Content.ReadAsStringAsync();
						//var result = JsonConvert.DeserializeObject<T>(data.Result);
						FormParameterDT = JsonConvert.DeserializeObject<DataTable>(data.Result);

					}
				}

				#endregion



				ffList = FormParameterDT.ToConvetList<FormFields>();
				foreach (FormFields p in ffList)
				{
					if (!p.SessionValueToken.toString().isNullOrEmpty())
					{
						string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
						if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
						{
							p.FieldDateValue = value.toDateTime();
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
							//p.FieldValue = p.DefaultValues;//Commented at 28-Sep-2024
							p.FieldValue = p.DefaultValues.toGetDefaultValue();
						}
					}
					else
					{
						FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();
						if (a != null)
						{
							if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
							{
								p.FieldDateValue = a.FieldDateValue;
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



				ffList = defaultValueRemapping(ffList, fMaster.FormID, fMaster.QueryString, fMaster);


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service GetAllFieldsWithDefaultValues Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				ffList = new List<FormFields>();
			}

			return ffList;
		}


		public List<FormFields> defaultValueRemapping(List<FormFields> fParameters, string FormID, string QueryStr, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"starting Execute Method defaultValueRemapping ");
			List<FormFields> rvList = fParameters;

			/* commented by 30-10-2022
            if (!QueryStr.isNullOrEmpty())
            {
                string Qsql = $@"exec dwsp_defaultValueRemapping '{FormID}','{QueryStr}'";
                DataTable Qdt = getDataTable_Ext(Qsql, fMaster);
                if (Qdt.hasRow())
                {
                    foreach (DataRow dr in Qdt.Rows)
                    {
                        foreach (FormFields f in rvList)
                        {
                            if (f.RID == dr["RID"].toString())
                            {
                                f.FieldValue = dr["value"].toString();
                                f.enableYN = "N";
                            }
                        }
                    }
                }
            }
            */


			string Qsql = $@"exec dwsp_defaultValueRemapping '{fMaster.FormID}','{fMaster.QueryString.Replace(",", "^")}'";
			fMaster.AddConsoleLog($@"Starting Execute For Defaul Value Remapping");
			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{Qsql.DoEncrypt_Log()}'");
			DataTable Qdt = getDataTable_Ext(Qsql, fMaster);
			fMaster.AddConsoleLog($@"Successfully Execute For Defaul Value Remapping");
			if (Qdt.hasRow())
			{
				foreach (DataRow dr in Qdt.Rows)
				{
					if (dr["RID"].toString() == "FMSTR_TYPE")
					{
						fMaster.lc_type_code = dr["value"].toString();
					}
					foreach (FormFields f in rvList)
					{
						if (f.RID == dr["RID"].toString())
						{
							f.FieldValue = dr["value"].toString();
							if (Qdt.Columns.Contains("ENABLEYN"))
							{
								if (dr["value"].toString() == "Y")
								{
									f.enableYN = "Y";
								}
								else
								{
									f.enableYN = "N";
								}
							}
							else
							{
								f.enableYN = "N";
							}
						}
					}
				}
			}


			fMaster.AddConsoleLog($@"Successfully Execute Method defaultValueRemapping ");
			return rvList;
		}



		public async Task<DataTable> _getFilterResult(List<DMC_FindToolbarModalEntity> findParameterList, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg)
		{
			fMaster.AddConsoleLog($@"starting Execute Method _getFilterResult");

			fMaster.mSession.appSettings.DatabaseType = "DatabaseType".getSettingsValue();

			DataTable rvDt = new DataTable();

			try
			{
				string filter_sql = "";
				string sql = "";

				//string whereClause = $@"1=1 and ";
				string whereClause = "";
				string tableName = "";


				List<string> tableList = findParameterList.Select(x => x.tableName).Distinct().ToList();

				string col_data_type = "";
				string Advance_Find_Delimited_Text = "";
				sql = $@"SELECT * FROM Form_Meta_Info WHERE Status = 1 and Meta_Key = 'ADV_FIND_COL' AND Meta_ID = '{fMaster.FormID}'";
				//DataTable dt = getDataTable($@"SELECT * FROM Form_Meta_Info WHERE Status = 1 and Meta_Key = 'ADV_FIND_COL' AND Meta_ID = '{fMaster.FormID}'", DMC_DB);
				fMaster.AddConsoleLog($@"Starting Execute Meta Info");
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
				DataTable dt = getDataTable(sql, DMC_DB);
				fMaster.AddConsoleLog($@"Successfully Execute Meta Info");
				if (dt.hasRow())
				{
					//(accountno + '~' + curr_code) RID

					foreach (DataRow dr in dt.Rows)
					{
						string tbl_col_name = dr["Meta_Value"].toString().toUpper();

						foreach (string tblnameString in tableList)
						{
							//sql = $@"SELECT DATA_TYPE FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{tblnameString}' AND COLUMN_NAME = '{tbl_col_name}'";
							sql = $@"SELECT DATA_TYPE FROM ALL_TAB_COLUMNS WHERE OWNER = '{APP_DB.toUpper()}' AND TABLE_NAME = '{tblnameString}' AND COLUMN_NAME = '{tbl_col_name}'";
							fMaster.AddConsoleLog($@"Starting Execute All Table Column with Table {tblnameString}");
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
							DataTable dt_table_col_info = sql.getDataTable();
							fMaster.AddConsoleLog($@"Successfully Execute All Table Column");
							if (dt_table_col_info.hasRow())
							{
								col_data_type = dt_table_col_info.Rows[0]["DATA_TYPE"].toString().toUpper();
								break;
							}
						}


						if (!col_data_type.isNullOrEmpty())
						{
							if (Advance_Find_Delimited_Text.isNullOrEmpty())
							{
								//Advance_Find_Delimited_Text = $@"{dr["Meta_Value"].toString()}";
								if (fMaster.mSession.appSettings.DatabaseType == "SQL")
								{
									if (col_data_type.toUpper() == "NUMBER")
									{
										Advance_Find_Delimited_Text = $@"{APP_DB}.dbo.FBTOCHAR({dr["Meta_Value"].toString()})";
									}
									else
									{
										Advance_Find_Delimited_Text = $@"{dr["Meta_Value"].toString().toUpper()}";
									}
								}
								else
								{
									if (col_data_type.toUpper() == "NUMBER")
									{
										Advance_Find_Delimited_Text = $@"{APP_DB}.FBTOCHAR({dr["Meta_Value"].toString()})";
									}
									else
									{
										Advance_Find_Delimited_Text = $@"{dr["Meta_Value"].toString().toUpper()}";
									}
								}
							}
							else
							{
								if (fMaster.mSession.appSettings.DatabaseType == "SQL")
								{
									if (col_data_type.toUpper() == "NUMBER")
									{
										Advance_Find_Delimited_Text = $@"{Advance_Find_Delimited_Text} + '$' + {APP_DB}.dbo.FBTOCHAR({dr["Meta_Value"].toString()})";
									}
									else
									{
										Advance_Find_Delimited_Text = $@"{Advance_Find_Delimited_Text} + '$' + {dr["Meta_Value"].toString().toUpper()}";
									}
								}
								else
								{
									if (col_data_type.toUpper() == "NUMBER")
									{
										Advance_Find_Delimited_Text = $@"{Advance_Find_Delimited_Text} || '$' || {APP_DB}.FBTOCHAR({dr["Meta_Value"].toString()})";
									}
									else
									{
										Advance_Find_Delimited_Text = $@"{Advance_Find_Delimited_Text} || '$' || {dr["Meta_Value"].toString().toUpper()}";
									}
								}
							}
						}
					}
				}



				foreach (DMC_FindToolbarModalEntity f in findParameterList)
				{
					if (tableName.isNullOrEmpty())
					{
						tableName = f.tableName;
					}
					else
					{
						string[] tb = tableName.Split(",");
						if (!tb.Contains(f.tableName))
						{
							tableName = $@"{tableName},{f.tableName}";
						}
					}

					if (filter_sql.isNullOrEmpty())
					{
						if (fMaster.mSession.appSettings.DatabaseType == "ORACLE")
						{
							filter_sql = $"select ({Advance_Find_Delimited_Text.toUpper()}) RID, {f.tableName.toUpper()}.{f.colName.toUpper()} \"{f.HeadText.toUpper().Replace("'", "")}\"";
							//filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'","")}'";
						}
						else
						{
							filter_sql = $"select top 100 ({Advance_Find_Delimited_Text.toUpper()}) RID, {f.tableName.toUpper()}.{f.colName.toUpper()} '{f.HeadText.Replace("'", "")}'";
							//filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'","")}'";
						}
					}
					else
					{
						filter_sql = $"{filter_sql}, {f.tableName.toUpper()}.{f.colName.toUpper()} \"{f.HeadText.toUpper().Replace("'", "")}\"";
					}

					if (!f.InputedValue.isNullOrEmpty())
					{
						string tmpWhereClase = "";
						string operatorSign = "=";
						operatorSign = get_operatorSign(f.LogicalOperator);

						if (f.col_datatype.toUpper().In("INT", "DECIMAL", "NUMERIC", "NUMBER"))
						{
							if (f.InputedValue.isValidNumber())
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} {f.InputedValue}";
							}
							else
							{
								whereClause = "";
								filter_sql = "";
								tableName = "";
								vCode = "0";
								vMsg = $@"Not a valid number for head ({f.HeadText.toTitleCase().Replace("_", " ")})";
								break;
							}
						}
						else if (f.col_datatype.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
						{
							if (f.InputedValue.isValidInputDate())
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '{f.InputedValue}'";
							}
							else
							{
								whereClause = "";
								filter_sql = "";
								tableName = "";
								vCode = "0";
								vMsg = $@"Not a valid date for head ({f.HeadText.toTitleCase().Replace("_", " ")})";
								break;
							}
						}
						else
						{
							if (f.LogicalOperator == "_LIKE")
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '%{f.InputedValue.toUpper()}'";
							}
							else if (f.LogicalOperator == "LIKE_")
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '{f.InputedValue.toUpper()}%'";
							}
							else if (f.LogicalOperator == "_LIKE_")
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '%{f.InputedValue.toUpper()}%'";
							}
							else
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '{f.InputedValue.toUpper()}'";
							}
						}




						if (whereClause.isNullOrEmpty())
						{
							whereClause = $@"({tmpWhereClase})";
						}
						else
						{
							whereClause = $@"{whereClause} and ({tmpWhereClase})";
						}
					}

				}

				string fullSql = "";

				string tableCheckSql = $@"SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{tableName}' AND COLUMN_NAME = 'form_id'";
				fMaster.AddConsoleLog($@"Starting Execute All Table Column with Table {tableName}");
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{tableCheckSql.DoEncrypt_Log()}'");
				DataTable tableCol_Dt = getDataTable_Ext(tableCheckSql, fMaster);
				fMaster.AddConsoleLog($@"Successfully Execute All Table Column");
				if (tableCol_Dt.hasRow())
				{
					fullSql = $@"{filter_sql} from {tableName} where form_id = '{fMaster.mSession.FormId}' and {whereClause}";
				}
				else
				{
					fullSql = $@"{filter_sql} from {tableName} where {whereClause}";
				}
				if (fMaster.mSession.appSettings.DatabaseType == "ORACLE")//Added at 05-12-2024
				{
					fullSql = $@"{fullSql} fetch FIRST 100 rows only";
				}
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{fullSql.DoEncrypt_Log()}'");
				//rvDt = getDataTable_Ext(fullSql, fMaster);
				if (whereClause.isNullOrEmpty())
				{
					vCode = "-1";
					vMsg = "Invalid Filter Parameter";
					fMaster.AddConsoleLog($@"_getFilterResult() Error : {vMsg}");
					rvDt = new DataTable();
				}
				else
				{
					rvDt = getDataTable_Ext(fullSql, fMaster);
				}

				fMaster.AddConsoleLog($@"Query Execute Completed.");

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service _getFilterResult Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				vCode = "-1";
				vMsg = ex.Message;
				fMaster.AddConsoleLog($@"_getFilterResult() Error : {vMsg}");
				rvDt = new DataTable();
				throw ex;
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method _getFilterResult");
			rvDt.TableName = "rvTable";
			return rvDt;
		}

		private string get_operatorSign(string logicalOperator)
		{
			string rv = "=";
			//< option value = "EQLTO" > Equal To </ option >
			//< option value = "GT" > Greter Then </ option >
			//< option value = "LT" > Less Then </ option >
			//< option value = "_LIKE_" > Contains </ option >
			//< option value = "LIKE_" > Start With </ option >
			//< option value = "_LIKE" > Ends With </ option >

			if (logicalOperator == "EQLTO")
			{
				rv = "=";
			}
			if (logicalOperator == "NOTEQL")
			{
				rv = "!=";
			}
			else if (logicalOperator == "GT")
			{
				rv = ">";
			}
			else if (logicalOperator == "LT")
			{
				rv = "<";
			}
			else if (logicalOperator.In("_LIKE_", "LIKE_", "_LIKE"))
			{
				rv = "LIKE";
			}

			return rv;
		}
















		#region private Class

		private class rvDt
		{
			public string RID { get; set; }
			public string ReportHasParameterYN { get; set; } = "X";
			public string FormID { get; set; }
			public string DeveloperID { get; set; }
			public int FieldIndex { get; set; }
			public string FieldCaption { get; set; }
			public string FieldDataType { get; set; }
			public int FieldDataTypeLength { get; set; }
			public int LengthAfterDecimal { get; set; }
			public string enableYN { get; set; }
			public string SessionValueToken { get; set; }
			public string CheckValueYN { get; set; }
			public string ColName { get; set; }
			public string VisibleYN { get; set; }
			public string DefaultValues { get; set; }
			public string UniqueYN { get; set; }
			public string NullYN { get; set; }
			public string FindYN { get; set; }
			public string AutoCompleteTable { get; set; }
			public string AutoCompleteColumn { get; set; }
			public string AutoCompleteMultiSelectYN { get; set; }
			public string AutoCompleteEnableFilterYN { get; set; }
			public string EncryptYN { get; set; }
			public string ShowReportYN { get; set; }
			public string AutoFillTriggerYN { get; set; }
			public string Ref_Field_YN { get; set; } = "N";
			public string SortOrder { get; set; }
			public string TabID { get; set; }
			public string AutoCompleteQuery { get; set; }
			public string Change_Event_YN { get; set; }
			public string Update_Col_YN { get; set; }
			public string TBL_NAME { get; set; }
			public string FieldCaption_Islamic { get; set; }
			public string TabName { get; set; }
			public string Find_Query { get; set; }
			public DateTime tSysDate { get; set; }
			public string Left_Right { get; set; }
			public string Control_Type { get; set; }
			public string btn_excelYN { get; set; }
			public string ScreeningYN { get; set; }


		}

		private class looptable_Dt
		{
			public int FieldIndex { get; set; }
			public string SessionValueToken { get; set; }
			public int isProcessed { get; set; }

		}

		#endregion






		public string getConString()
		{
			string rv = "";

			string apiUrl = getSessionUrl();
			rv = apiUrl.Get<string>();


			return rv;

		}

		public string getSessionUrl()
		{
			string rv = "";
			try
			{
				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				string apiUrl = root.GetSection("dmcApiUrl").Value;

				rv = string.Format(@"{0}/{1}", apiUrl, "SessionConnectionString");
			}
			catch (Exception ex)
			{
				rv = "";
			}
			return rv;
		}

		public int getDelayDuration()
		{
			int rv = 0;
			string settingValue = "ValueBindDelay".getSettingsValue();

			rv = settingValue.toInt32();

			return rv;
		}


		#region CommonMethods


		public List<FormFields> wsp_getFormParameters(FormMaster fMaster, MySession mSession)
		{
			List<FormFields> rvList = new List<FormFields>();
			fMaster.AddConsoleLog($@"starting Execute Method of wsp_getFormParameters");

			try
			{
				DataTable dt = new DataTable();
				string apiUrl = GetApiUrl();
				apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters", fMaster.FormID, mSession.CurrentUser.user_code);


				if (FormFields_CacheYN == "Y")
				{
					//rvList = getAllFields(fMaster.FormID);
				}
				else
				{
					dt = Get<DataTable>(apiUrl);
					//DataTable dt = wsp_getFormParameters_dt(fMaster, mSession);
					if (dt.hasRow())
					{
						rvList = dt.ToConvetList<FormFields>();
					}
					else
					{

						rvList = new List<FormFields>();
						return rvList;
					}
				}



				List<FormFields> UploadFieldList = rvList.Where(r => r.Control_Type != null && (r.Control_Type.Contains(">>") || r.Control_Type.Contains("UPLOAD"))).ToList().DeepCopy();
				foreach (FormFields a in UploadFieldList)
				{
					string value = a.Control_Type;
					string[] valueTokens = value.Split(">>");
					if (valueTokens[0] == "UPLOAD")// Added at 08-01-2025 for avoiding control type DD/TA/PA etc..
					{
						rvList.FirstOrDefault(r => r.RID == a.RID).Control_Type = valueTokens[0];

						if (valueTokens.Length > 1)
						{
							rvList.FirstOrDefault(r => r.RID == a.RID).control_extention = valueTokens[1];
						}
					}
				}








				#region Added at 03-12-2023
				//Added at 03-12-2023

				string Qsql = $@"exec dwsp_defaultValueRemapping '{fMaster.FormID}','{fMaster.QueryString.Replace(",", "^")}'";
				fMaster.AddConsoleLog($@"Starting Execute Default Value Remapping");
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{Qsql.DoEncrypt_Log()}'");
				DataTable Qdt = getDataTable_Ext(Qsql, fMaster);
				fMaster.AddConsoleLog($@"Successfully Execute Default Value Remapping");


				// For Synchronize and Upload button show/hide 
				DataTable SyncDt = new DataTable();
				try
				{
					string sql = $@"exec dwsp_SyncBtnRemapping '{fMaster.FormID}'";
					fMaster.AddConsoleLog($@"Starting Execute Synchronize Button");
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
					SyncDt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog($@"Successfully Execute Synchronize Button SP");

				}
				catch (Exception ex)
				{
					QueryExecution.InsertError2DB("", ex.Message, $"DMC Service wsp_getFormParameters Method Synchronize Button SP FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
					fMaster.AddConsoleLog($@"wsp_getFormParameters() Error : {ex.Message}");
				}



				if (Qdt.hasRow())
				{
					foreach (DataRow dr in Qdt.Rows)
					{
						if (dr["RID"].toString() == "FMSTR_TYPE")
						{
							fMaster.lc_type_code = dr["value"].toString();
							break;
						}
					}
				}

				foreach (FormFields p in rvList)
				{
					if (p.Left_Right.isNullOrEmpty())
					{
						p.Left_Right = "L";
					}

					#region SessionToken

					if (!p.SessionValueToken.toString().isNullOrEmpty())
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

					#endregion SessionToken


					// Added by zaman at 26-01-2021
					#region Default Value

					else if (!p.DefaultValues.isNullOrEmpty())
					{
						if (!p.DefaultValues.isNullOrEmpty() && p.DefaultValues.toUpper() == "TSYSDATE")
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

					#endregion Default Value

					#region Default Value Remapping

					if (Qdt.hasRow())
					{
						DataRow[] drs = Qdt.Select($@"RID = '{p.RID}'");

						if (drs != null && drs.Length > 0)
						{
							foreach (DataRow dr in drs)
							{
								p.FieldValue = dr["value"].toString();
								if (Qdt.Columns.Contains("ENABLEYN"))
								{
									//if (dr["value"].toString() == "Y")
									if (dr["EnableYN"].toString() == "Y")
									{
										p.enableYN = "Y";
									}
									else
									{
										p.enableYN = "N";
									}
								}
								else
								{
									p.enableYN = "N";
								}
							}
						}
						fMaster.AddConsoleLog($@"Successfully Execute Method Of defaultValueRemapping ");
					}

					#endregion Default Value Remapping

					#region SyncBtnRemapping

					if (SyncDt.hasRow())
					{
						DataRow[] Sync_drs = SyncDt.Select($@"RID = '{p.RID}'");

						if (Sync_drs != null && Sync_drs.Length > 0)
						{
							foreach (DataRow dr in Sync_drs)
							{
								if (p.RID == dr["RID"].toString())
								{
									if (dr["value"].toString() == "UPLOAD")
									{
										p.UploadBtnYN = "Y";
										p.SyncBtnYN = "N";
									}
									else
									{
										p.UploadBtnYN = "N";
										p.SyncBtnYN = dr["value"].toString();
									}
								}
							}
						}
					}

					#endregion SyncBtnRemapping


				}

				#endregion Added at 03-12-2023


				/* commented at 03-12-2023 implemented above within this method for avoiding miltiple loop
                rvList = SettingSessionValue(rvList, mSession);

                rvList = defaultValueRemapping(rvList, fMaster);
                */






				/* commented at 03-12-2023 implemented above within this method for avoiding miltiple loop

                // For Synchronize and Upload button show/hide 
                try
                {
                    string sql = $@"exec dwsp_SyncBtnRemapping '{fMaster.FormID}'";
                    fMaster.AddConsoleLog($@"Starting Execute Synchronize Button");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    DataTable SyncDt = getDataTable_Ext(sql, fMaster);
                    fMaster.AddConsoleLog($@"Successfully Execute Synchronize Button");

                    if (SyncDt.hasRow())
                    {
                        foreach (DataRow dr in SyncDt.Rows)
                        {
                            foreach (FormFields f in rvList)
                            {
                                if (f.RID == dr["RID"].toString())
                                {
                                    if (dr["value"].toString() == "UPLOAD")
                                    {
                                        f.UploadBtnYN = "Y";
                                        f.SyncBtnYN = "N";
                                    }
                                    else
                                    {
                                        f.UploadBtnYN = "N";
                                        f.SyncBtnYN = dr["value"].toString();
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    QueryExecution.InsertError2DB("", ex.Message, "DMC Service wsp_getFormParameters Method");
                    fMaster.AddConsoleLog($@"wsp_getFormParameters() Error : {ex.Message}");
                }

                */


				fMaster.AddConsoleLog($@"Successfully Execute Method Of wsp_getFormParameters");

				// End For Synchronize button show/hide 
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service wsp_getFormParameters Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"wsp_getFormParameters Error : {ex.Message}");
				rvList = new List<FormFields>();
			}




			fMaster.AddConsoleLog($@"Successfully Execute Method of wsp_getFormParameters");
			return rvList;
		}

		//public List<FormFields> getAllFields(string FormID)
		//{
		//	List<FormFields> rvList = new List<FormFields>();


		//	try
		//	{
		//		string APPID = "APPID".getSettingsValue();
		//		bool ax = APPID.doCache_FormFields();
		//		bool bx = APPID.doCache_FormTabs();
		//		bool cx = APPID.doCache_FX_Common_parameter();
		//		bool d = APPID.doCache_FX_FormFields();
		//		bool e = APPID.doCache_FieldValues();
		//		bool fx = APPID.doCache_FX_FormFieldValues();

		//		//List<FormFields> coreField_List = FormID.getFormFields();

		//		rvList = FormID.getAllFieldList();
		//		foreach (FormFields f in rvList)
		//		{
		//			f.CoreFieldYN = "Y";
		//			f.TabName = f.TabID.getFormTabs().TabName;
		//			f.tab_col_no = f.TabID.getFormTabs().tab_col_no;

		//			var para_screening = $@"{f.RID}_SCREENING".getFX_Common_parameter();
		//			if (para_screening != null)
		//			{
		//				f.ScreeningYN = para_screening.para_value.isNullOrEmpty() ? "N" : para_screening.para_value;
		//			}

		//			var para_COPYCLEAR = $@"{f.RID}_COPYCLEAR".getFX_Common_parameter();
		//			if (para_COPYCLEAR != null)
		//			{
		//				f.ClearValueWhileCopyYN = para_COPYCLEAR.para_value.isNullOrEmpty() ? "N" : para_COPYCLEAR.para_value;
		//			}

		//			var para_2NDCON = $@"{f.RID}_2NDCON".getFX_Common_parameter();
		//			if (para_2NDCON != null)
		//			{
		//				f.SecondConnectionYN = para_2NDCON.para_value.isNullOrEmpty() ? "N" : para_2NDCON.para_value;
		//			}
		//		}


		//		List<FX_FormFields> FX_Field_List = FormID.getFX_FormFields();
		//		//foreach (FX_FormFields f in FX_Field_List)
		//		//{
		//		//	f.CoreFieldYN = "Y";
		//		//	f.TabName = f.TabID.getFormTabs().TabName;
		//		//	f.tab_col_no = f.TabID.getFormTabs().tab_col_no;

		//		//	var para_screening = $@"{f.RID}_SCREENING".getFX_Common_parameter();
		//		//	if (para_screening != null)
		//		//	{
		//		//		f.ScreeningYN = para_screening.para_value.isNullOrEmpty() ? "N" : para_screening.para_value;
		//		//	}

		//		//	var para_COPYCLEAR = $@"{f.RID}_COPYCLEAR".getFX_Common_parameter();
		//		//	if (para_COPYCLEAR != null)
		//		//	{
		//		//		f.ClearValueWhileCopyYN = para_COPYCLEAR.para_value.isNullOrEmpty() ? "N" : para_COPYCLEAR.para_value;
		//		//	}

		//		//	var para_2NDCON = $@"{f.RID}_2NDCON".getFX_Common_parameter();
		//		//	if (para_2NDCON != null)
		//		//	{
		//		//		f.SecondConnectionYN = para_2NDCON.para_value.isNullOrEmpty() ? "N" : para_2NDCON.para_value;
		//		//	}
		//		//}




		//		DataTable dt = rvList.ToDataTable();
		//		DataTable dt_ext = FX_Field_List.ToDataTable();
		//		//foreach (DataColumn dc in dt.Columns)
		//		//{
		//		//	dc.ReadOnly = false;
		//		//}
		//		//foreach (DataColumn dc in dt_ext.Columns)
		//		//{
		//		//	dc.ReadOnly = false;
		//		//}
		//		if (dt.hasRow())
		//		{
		//			if (dt_ext.hasRow())
		//			{
		//				foreach (DataRow dr in dt_ext.Rows)
		//				{
		//					string rid = dr["RID"].toString();
		//					DataRow[] rowArray = dt.Select($@"RID = '{rid}'");

		//					if (rowArray.Length > 0)
		//					{
		//						if (rowArray[0]["CheckValueYN"].toString() != "R")
		//						{
		//							foreach (DataColumn dc in dt_ext.Columns)
		//							{
		//								//Modifying Core Fields
		//								rowArray[0][dc.ColumnName] = dr[dc.ColumnName];
		//							}
		//						}
		//						rowArray[0]["CoreFieldYN"] = "Y";
		//					}
		//					else
		//					{
		//						//Adding Local Field
		//						DataRow r = dt.NewRow();

		//						foreach (DataColumn dc in dt_ext.Columns)
		//						{
		//							r[dc.ColumnName] = dr[dc.ColumnName];
		//						}
		//						r["CoreFieldYN"] = "N";
		//						dt.Rows.Add(r);
		//					}
		//				}
		//			}
		//		}
		//		else
		//		{
		//			dt = dt_ext;
		//		}











		//		try
		//		{
		//			rvList = dt.ToConvetList<FormFields>();

		//			rvList.Where(r => r.Ref_Field_YN.isNullOrEmpty()).ForEach(e => e.Ref_Field_YN = "N");

		//			//foreach (FormFields rv in rvList)
		//			//{
		//			//	if (rv.Ref_Field_YN.isNullOrEmpty())
		//			//	{
		//			//		rv.Ref_Field_YN = "N";
		//			//	}
		//			//}

		//		}
		//		catch (Exception exxx)
		//		{
		//			Console.WriteLine(exxx);
		//			throw;
		//		}


		//		//if (rvList.Count > 0)
		//		//{
		//		//	foreach (FormFields rv in rvList)
		//		//	{
		//		//		rv.ReportHasParameterYN = "Y";
		//		//	}
		//		//}
		//		//else
		//		//{
		//		//	rvDt rv = new rvDt();

		//		//	rv.ReportHasParameterYN = "N";
		//		//	rv.FormID = FormID;

		//		//	rvList.Add(rv);
		//		//}



		//		//if (rvList.Count <= 0)
		//		//{
		//		//	FormFields rv = new FormFields();

		//		//	rv.ReportHasParameterYN = "X";
		//		//	rv.FormID = FormID;

		//		//	rvList.Add(rv);
		//		//}

		//		/*
		//              sql = string.Format(@"SELECT * FROM FormFieldAutoFill WHERE FormID = '{0}'", FormID);
		//              dt = db.getDataTable(sql,fMaster);

		//              if (dt.hasRow())
		//              {
		//                  foreach (DataRow dr in dt.Rows)
		//                  {
		//                      string AutoFillFormID = dr["FormID"].toString();
		//                      int AutoFillParameterIndex = dr["FieldIndex"].toInt32();

		//                      foreach (rvDt rv in rvList)
		//                      {
		//                          if (rv.FormID == AutoFillFormID && rv.FieldIndex == AutoFillParameterIndex)
		//                          {
		//                              rv.AutoFillTriggerYN = "Y";
		//                          }
		//                      }
		//                  }
		//              }
		//              */





		//		//db = TFDataService.DBCon.GetCon_DMC("ConStr");
		//		//sql = string.Format(@"SELECT * FROM wv_FormFieldValues WHERE FormID = '{0}' ", FormID);
		//		//DataTable dd_dt = db.getDataTable(sql,fMaster);

		//		List<FieldValues> ddValueList = FormID.getFieldValues();



		//		//if (dd_dt.hasRow())
		//		//{
		//		//	foreach (DataRow dr in dd_dt.Rows)
		//		//	{
		//		//		string rid = dr["RID"].toString();

		//		//		if (rvList.Any(r => r.RID == rid))
		//		//		{
		//		//			rvList.FirstOrDefault(r => r.RID == rid).Control_Type = "DD";
		//		//		}
		//		//	}
		//		//}


		//		//users.ToList().ForEach(u => u.MyProp = false);
		//		//ListA.Where(a => ListX.Any(x => x.b == a.b))
		//		rvList.Where(a => ddValueList.Any(x => x.RID == a.RID)).ForEach(r => r.Control_Type = "DD");







		//		//dbApp = TFDataService.DBCon.GetCon("ConStr");
		//		//sql = string.Format(@"SELECT * FROM FX_FormFieldValues WHERE FormID = '{0}' ", FormID);
		//		//DataTable dd_dt_ext = dbApp.getDataTable(sql,fMaster);
		//		//if (dd_dt_ext.hasRow())
		//		//{
		//		//	foreach (DataRow dr in dd_dt_ext.Rows)
		//		//	{
		//		//		string rid = dr["RID"].toString();

		//		//		if (rvList.Any(r => r.RID == rid))
		//		//		{
		//		//			rvList.FirstOrDefault(r => r.RID == rid).Control_Type = "DD";
		//		//		}
		//		//	}
		//		//}

		//		List<FX_FormFieldValues> FX_ddValueList = FormID.getFX_FormFieldValues();
		//		rvList.Where(a => FX_ddValueList.Any(x => x.RID == a.RID)).ForEach(r => r.Control_Type = "DD");





		//		//rvDt = rvList.ToDataTable();








		//	}
		//	catch (Exception ex)
		//	{
		//		throw ex;
		//	}


		//	//return rvDt;
		//	return rvList;
		//}






		public DataTable wsp_getFormParameters_dt(FormMaster fMaster, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Form Paramters DataTable");

			DataTable rvDt = new DataTable();

			string sql = "";

			sql = $@"SELECT a.RID ,
a.FormID ,a.FieldIndex ,a.FieldCaption ,a.FieldDataType ,a.FieldDataTypeLength ,a.LengthAfterDecimal ,a.enableYN ,a.SessionValueToken ,
a.CheckValueYN ,a.ColName ,a.VisibleYN ,a.DefaultValues ,a.UniqueYN ,a.NullYN ,a.FindYN ,a.AutoCompleteTable ,a.AutoCompleteColumn ,
a.AutoCompleteMultiSelectYN ,a.AutoCompleteEnableFilterYN ,a.EncryptYN ,a.ShowReportYN ,a.Ref_Field_YN ,a.SortOrder ,a.TabID ,a.AutoCompleteQuery ,
a.Change_Event_YN ,a.Update_Col_YN ,a.TBL_NAME ,a.FieldCaption_Islamic,b.TabName,a.Find_Query,a.DeveloperID,a.tSysDate,a.Left_Right,a.Control_Type,
a.btn_excelYN,
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM FX_Common_parameter 
        WHERE para_id = a.RID+'_SCREENING' AND para_group = 'SCREENING'),'N') ScreeningYN
FROM wv_FormFields a,wv_FormTabs b WHERE a.TabID = b.TabID AND a.FormID = '{fMaster.FormID}' order by a.FieldIndex";

			fMaster.AddConsoleLog("executing Query as");
			fMaster.AddConsoleLog(sql.DoEncrypt_Log());
			DataTable dt = getDataTable(sql);
			fMaster.AddConsoleLog("Query execute Successfully");

			sql = $@"SELECT a.RID ,
a.FormID ,a.FieldIndex ,a.FieldCaption ,a.FieldDataType ,a.FieldDataTypeLength ,a.LengthAfterDecimal ,a.enableYN ,a.SessionValueToken ,
a.CheckValueYN ,a.ColName ,a.VisibleYN ,a.DefaultValues ,a.UniqueYN ,a.NullYN ,a.FindYN ,a.AutoCompleteTable ,a.AutoCompleteColumn ,
a.AutoCompleteMultiSelectYN ,a.AutoCompleteEnableFilterYN ,a.EncryptYN ,a.ShowReportYN ,a.Ref_Field_YN ,a.SortOrder ,a.TabID ,a.AutoCompleteQuery ,
a.Change_Event_YN ,a.Update_Col_YN ,a.TBL_NAME ,a.FieldCaption_Islamic,b.TabName,a.Find_Query,a.DeveloperID,a.tSysDate,a.Left_Right,a.Control_Type,
a.btn_excelYN, 
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM FX_Common_parameter 
        WHERE para_id = a.RID+'_SCREENING' AND para_group = 'SCREENING'),'N') ScreeningYN
FROM FX_FormFields a, FX_FormTabs b WHERE a.TabID = b.TabID AND a.FormID = '{fMaster.FormID}' order by a.FieldIndex";

			fMaster.AddConsoleLog("executing Query as");
			fMaster.AddConsoleLog(sql.DoEncrypt_Log());
			DataTable dt_ext = getDataTable_Ext(sql, fMaster);
			fMaster.AddConsoleLog("Query execute Successfully");

			if (dt.hasRow())
			{
				if (dt_ext.hasRow())
				{
					foreach (DataRow dr in dt_ext.Rows)
					{
						string rid = dr["RID"].toString();
						DataRow[] rowArray = dt.Select($@"RID = '{rid}'");

						if (rowArray.Length > 0)
						{
							foreach (DataColumn dc in dt_ext.Columns)
							{
								rowArray[0][dc.ColumnName] = dr[dc.ColumnName];
							}

						}
						else
						{
							DataRow r = dt.NewRow();

							foreach (DataColumn dc in dt_ext.Columns)
							{
								r[dc.ColumnName] = dr[dc.ColumnName];
							}
							dt.Rows.Add(r);
						}
					}
				}
			}
			else
			{
				dt = dt_ext;
			}





			rvDt = dt;
			rvDt.TableName = "ReturnTable";

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Form Paramters DataTable");

			return rvDt;
		}



		public List<FormFields> defaultValueRemapping(List<FormFields> fParameters, FormMaster fMaster)
		{
			List<FormFields> rvList = fParameters;
			fMaster.AddConsoleLog($@"starting Execute Method Of defaultValueRemapping");
			/* commented at 28-10-2022 for calling allways. QueryString is null or has value. setting default value while page load
            if (!fMaster.QueryString.isNullOrEmpty())
            {
            string Qsql = $@"exec dwsp_defaultValueRemapping '{fMaster.FormID}','{fMaster.QueryString}'";
            DataTable Qdt = getDataTable_Ext(Qsql, fMaster);
            if (Qdt.hasRow())
            {
                foreach (DataRow dr in Qdt.Rows)
                {
                    if (dr["RID"].toString() == "FMSTR_TYPE")
                    {
                        fMaster.lc_type_code = dr["value"].toString();
                    }
                    foreach (FormFields f in rvList)
                    {
                        if (f.RID == dr["RID"].toString())
                        {
                            f.FieldValue = dr["value"].toString();
                            f.enableYN = "N";
                        }
                    }
                }
            }
            }
            */

			foreach (FormFields f in rvList)
			{
				if (!f.DefaultValues.isNullOrEmpty())
				{
					if (f.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
					{
						//if(f.DefaultValues == "TSYSDATE")
						//{
						//    f.FieldDateValue = DateTime.Now
						//}
					}
					else
					{
						f.FieldValue = f.DefaultValues;
					}
				}
			}

			string Qsql = $@"exec dwsp_defaultValueRemapping '{fMaster.FormID}','{fMaster.QueryString.Replace(",", "^")}'";
			fMaster.AddConsoleLog($@"Starting Execute Default Value Remapping");
			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{Qsql.DoEncrypt_Log()}'");
			DataTable Qdt = getDataTable_Ext(Qsql, fMaster);
			fMaster.AddConsoleLog($@"Successfully Execute Default Value Remapping");
			if (Qdt.hasRow())
			{
				foreach (DataRow dr in Qdt.Rows)
				{
					if (dr["RID"].toString() == "FMSTR_TYPE")
					{
						fMaster.lc_type_code = dr["value"].toString();
					}


					#region commented at 16-02-2023 for performance optiomation >>  removing unnecery loop
					/* commented at 16-02-2023 
                    foreach (FormFields f in rvList)
                    {
                        if (f.RID == dr["RID"].toString())
                        {
                            f.FieldValue = dr["value"].toString();
                            if (Qdt.Columns.Contains("ENABLEYN"))
                            {
                                //if (dr["value"].toString() == "Y")
                                if (dr["EnableYN"].toString() == "Y")
                                {
                                    f.enableYN = "Y";
                                }
                                else
                                {
                                    f.enableYN = "N";
                                }
                            }
                            else
                            {
                                f.enableYN = "N";
                            }
                        }
                    }
                    */
					#endregion

					FormFields f = fParameters.FirstOrDefault(r => r.RID == dr["RID"].toString());
					if (f != null)
					{
						f.FieldValue = dr["value"].toString();
						if (Qdt.Columns.Contains("ENABLEYN"))
						{
							//if (dr["value"].toString() == "Y")
							if (dr["EnableYN"].toString() == "Y")
							{
								f.enableYN = "Y";
							}
							else
							{
								f.enableYN = "N";
							}
						}
						else
						{
							f.enableYN = "N";
						}
					}


				}
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of defaultValueRemapping ");

			return rvList;
		}

		public List<FormFields> SettingSessionValue(List<FormFields> fParameters, MySession mSession)
		{
			List<FormFields> rvList = new List<FormFields>();
			rvList = fParameters;

			#region Setting Session Value

			foreach (FormFields p in rvList)
			{
				if (p.Left_Right.isNullOrEmpty())
				{
					p.Left_Right = "L";
				}
				if (!p.SessionValueToken.toString().isNullOrEmpty())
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
					if (!p.DefaultValues.isNullOrEmpty() && p.DefaultValues.toUpper() == "TSYSDATE")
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


			}


			#endregion


			return rvList;
		}


		public DataTable wsp_getFormParameters4Input(FormMaster fMaster, MySession mSession)
		{
			fMaster.AddConsoleLog($@"starting Execute Method Of wsp_getFormParameters4Input");
			DataTable dt = new DataTable();
			if (!fMaster.FormID.isNullOrEmpty())
			{
				string apiUrl = GetApiUrl();
				apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, mSession.CurrentUser.user_code);
				dt = Get<DataTable>(apiUrl);

				List<FormFields> rvList = dt.ToConvetList<FormFields>();


				#region Added at 03-12-2023
				//Added at 03-12-2023

				string Qsql = $@"exec dwsp_defaultValueRemapping '{fMaster.FormID}','{fMaster.QueryString.Replace(",", "^")}'";
				fMaster.AddConsoleLog($@"Starting Execute Default Value Remapping");
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{Qsql.DoEncrypt_Log()}'");
				DataTable Qdt = getDataTable_Ext(Qsql, fMaster);
				fMaster.AddConsoleLog($@"Successfully Execute Default Value Remapping");


				// For Synchronize and Upload button show/hide 
				DataTable SyncDt = new DataTable();
				try
				{
					string sql = $@"exec dwsp_SyncBtnRemapping '{fMaster.FormID}'";
					fMaster.AddConsoleLog($@"Starting Execute Synchronize Button");
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
					SyncDt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog($@"Successfully Execute Synchronize Button SP");

				}
				catch (Exception ex)
				{
					QueryExecution.InsertError2DB("", ex.Message, $"DMC Service wsp_getFormParameters Method Synchronize Button SP FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
					fMaster.AddConsoleLog($@"wsp_getFormParameters() Error : {ex.Message}");
				}



				if (Qdt.hasRow())
				{
					foreach (DataRow dr in Qdt.Rows)
					{
						if (dr["RID"].toString() == "FMSTR_TYPE")
						{
							fMaster.lc_type_code = dr["value"].toString();
							break;
						}
					}
				}

				foreach (FormFields p in rvList)
				{
					if (p.Left_Right.isNullOrEmpty())
					{
						p.Left_Right = "L";
					}

					#region SessionToken

					if (!p.SessionValueToken.toString().isNullOrEmpty())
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

					#endregion SessionToken


					// Added by zaman at 26-01-2021
					#region Default Value

					else if (!p.DefaultValues.isNullOrEmpty())
					{
						if (!p.DefaultValues.isNullOrEmpty() && p.DefaultValues.toUpper() == "TSYSDATE")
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

					#endregion Default Value

					#region Default Value Remapping

					if (Qdt.hasRow())
					{
						DataRow[] drs = Qdt.Select($@"RID = '{p.RID}'");

						if (drs != null && drs.Length > 0)
						{
							foreach (DataRow dr in drs)
							{
								p.FieldValue = dr["value"].toString();
								if (Qdt.Columns.Contains("ENABLEYN"))
								{
									//if (dr["value"].toString() == "Y")
									if (dr["EnableYN"].toString() == "Y")
									{
										p.enableYN = "Y";
									}
									else
									{
										p.enableYN = "N";
									}
								}
								else
								{
									p.enableYN = "N";
								}
							}
						}
						fMaster.AddConsoleLog($@"Successfully Execute Method Of defaultValueRemapping ");
					}

					#endregion Default Value Remapping

					#region SyncBtnRemapping

					if (SyncDt.hasRow())
					{
						DataRow[] Sync_drs = SyncDt.Select($@"RID = '{p.RID}'");

						if (Sync_drs != null && Sync_drs.Length > 0)
						{
							foreach (DataRow dr in Sync_drs)
							{
								if (p.RID == dr["RID"].toString())
								{
									if (dr["value"].toString() == "UPLOAD")
									{
										p.UploadBtnYN = "Y";
										p.SyncBtnYN = "N";
									}
									else
									{
										p.UploadBtnYN = "N";
										p.SyncBtnYN = dr["value"].toString();
									}
								}
							}
						}
					}

					#endregion SyncBtnRemapping


				}

				#endregion Added at 03-12-2023


				/* commented at 03-12-2023 implemented above within this method for avoiding miltiple loop
                rvList = SettingSessionValue(rvList, mSession);

                rvList = defaultValueRemapping(rvList, fMaster);
                */

				dt = rvList.ToDataTable();
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of wsp_getFormParameters4Input");
			return dt;
		}

		public List<FormFields> wsp_getFormParameters4InputList(FormMaster fMaster, MySession mSession)
		{
			return wsp_getFormParameters4Input(fMaster, mSession).ToConvetList<FormFields>();
		}



		#endregion


		#region Own Methods
		public string GetIntUrl(string sql)
		{
			string rv = "";
			try
			{
				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				//var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				string apiUrl = root.GetSection("dmcApiUrl").Value;

				rv = string.Format(@"{0}/{1}/{2}", apiUrl, "GetInt_SQL", sql);

			}
			catch (Exception ex)
			{
				rv = "";
			}
			return rv;
		}
		public string GetTableUrl(string sql)
		{
			string rv = "";
			try
			{
				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				//var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				string apiUrl = root.GetSection("dmcApiUrl").Value;

				rv = string.Format(@"{0}/{1}/{2}", apiUrl, "GetDataTable_SQL", sql);

			}
			catch (Exception ex)
			{
				rv = "";
			}
			return rv;
		}
		public string GetDataSetUrl(string sql)
		{
			string rv = "";
			try
			{
				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				//var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				string apiUrl = root.GetSection("dmcApiUrl").Value;

				rv = string.Format(@"{0}/{1}/{2}", apiUrl, "GetDataSet_SQL", sql);

			}
			catch (Exception ex)
			{
				rv = "";
			}
			return rv;
		}

		public dynamic Get<T>(string apiUrl)
		{
			try
			{
				using (var client = new HttpClient())
				{
					client.BaseAddress = new Uri(apiUrl);
					client.DefaultRequestHeaders.Accept.Clear();
					client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

					var response = client.GetAsync(apiUrl);
					if (response.Result.IsSuccessStatusCode)
					{
						var data = response.Result.Content.ReadAsStringAsync();
						var result = JsonConvert.DeserializeObject<T>(data.Result);
						return result;
					}
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
			return null;
		}


		public string GetUrl_GetFieldValuesList(string sql)
		{
			string rv = "";
			try
			{
				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				//var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				string apiUrl = root.GetSection("dmcApiUrl").Value;

				rv = string.Format(@"{0}/{1}/{2}", apiUrl, "GetFieldValuesList", sql);

			}
			catch (Exception ex)
			{
				rv = "";
			}
			return rv;
		}


		//public string GetTableUrl_Ext(string sql)
		//{
		//    string rv = "";
		//    try
		//    {
		//        var configurationBuilder = new ConfigurationBuilder();
		//        var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
		//        //var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
		//        configurationBuilder.AddJsonFile(path, false);
		//        var root = configurationBuilder.Build();
		//        string apiUrl = root.GetSection("dmcApiUrl").Value;

		//        rv = string.Format(@"{0}/{1}/{2}", apiUrl, "GetDataTable_SQL_Ext", sql);

		//    }
		//    catch (Exception ex)
		//    {
		//        rv = "";
		//    }
		//    return rv;
		//}
		//public string GetIntUrl_Ext(string sql)
		//{
		//    string rv = "";
		//    try
		//    {
		//        var configurationBuilder = new ConfigurationBuilder();
		//        var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
		//        //var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
		//        configurationBuilder.AddJsonFile(path, false);
		//        var root = configurationBuilder.Build();
		//        string apiUrl = root.GetSection("dmcApiUrl").Value;

		//        rv = string.Format(@"{0}/{1}/{2}", apiUrl, "GetInt_SQL_Ext", sql);

		//    }
		//    catch (Exception ex)
		//    {
		//        rv = "";
		//    }
		//    return rv;
		//}
		//public string GetScalerUrl_Ext(string sql)
		//{
		//    string rv = "";
		//    try
		//    {
		//        var configurationBuilder = new ConfigurationBuilder();
		//        var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
		//        //var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
		//        configurationBuilder.AddJsonFile(path, false);
		//        var root = configurationBuilder.Build();
		//        string apiUrl = root.GetSection("dmcApiUrl").Value;

		//        rv = string.Format(@"{0}/{1}/{2}", apiUrl, "GetScalerUrl_Ext", sql);

		//    }
		//    catch (Exception ex)
		//    {
		//        rv = "";
		//    }
		//    return rv;
		//}

		#endregion

		#region UI Generation and Operation
		public FormMaster getFormMasterByFormID(string FormID)
		{
			#region previous working code commented at 28-12-2022. this code transfered to DMC API

			/*
            FormMaster fMaster = new FormMaster();
            FormMaster fx_f = new FormMaster();
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            string ExtentionFormYN = "N";

            string sql = string.Format(@"SELECT * FROM wv_FormMstr WHERE FormID = '{0}' ", FormID);


            try
            {
                dt = getDataTable(sql);


                if (dt.hasRow())
                {
                    fMaster = dt.ToConvetList<FormMaster>()[0];
                    f.ExtentionFormYN = "N";
                }


                sql = $@"SELECT * FROM FX_FormMstr WHERE FormID = '{FormID}'";
                dt = getDataTable_Ext(sql, DMC_DB);
                if (dt.hasRow())
                {
                    fx_f = dt.ToConvetList<FormMaster>()[0];
                    fx_f.ExtentionFormYN = "Y";

                    if (f != null && !f.FormID.isNullOrEmpty())
                    {
                        f.ExtentionFormYN = "N";
                        //RID
                        //ClientID
                        //FormID
                        //DeveloperID
                        f.Module = fx_f.Module;
                        f.FormName = fx_f.FormName;
                        //f.sysdate
                        //f.Status
                        f.AppType = fx_f.AppType;
                        f.sortOrder = fx_f.sortOrder;
                        //f.TblName
                        //f.ChangeTableStructureYN
                        f.NumberOfColumns = fx_f.NumberOfColumns;
                        f.Voucher_Tab_Show_YN = fx_f.Voucher_Tab_Show_YN;
                        //f.Logic_Class
                        //f.DLL_Path
                        //f.Load_Func_Name
                        //f.Validation_Func_Name
                        //f.Save_Func_Name
                        //f.Update_Func_Name
                        //f.Del_Func_Name
                        //f.Find_Func_Name
                        //f.Lost_Focus_Func_Name
                        //f.Command_Func_Name
                        f.Save_Btn_VisibleYN = fx_f.Save_Btn_VisibleYN;
                        f.Update_Btn_VisibleYN = fx_f.Update_Btn_VisibleYN;
                        f.Delete_Btn_VisibleYN = fx_f.Delete_Btn_VisibleYN;
                        //f.Voucher_Class
                        //f.Voucher_DLL_Path
                        f.AuthorizeYN = fx_f.AuthorizeYN;
                        fMaster.lc_type_code = fx_f.lc_type_code;
                        fMaster.charge_voucher_opType = fx_f.charge_voucher_opType;
                        fMaster.margin_voucher_opType = fx_f.margin_voucher_opType;
                        f.Copy_Btn_VisibleYN = fx_f.Copy_Btn_VisibleYN;
                        f.reportYN = fx_f.reportYN;
                    }
                    else
                    {
                        fMaster = fx_f;
                    }


                }


                //@formid VARCHAR(10)

                if (f.FormID.isNullOrEmpty())
                {
                    return fMaster;
                }

                sql = $@"exec dwsp_get_Hold_Button_ShowYN '{FormID}'";
                dt = getDataTable_Ext(sql, fMaster);
                if (dt.hasRow())
                {
                    f.ShowHoldButtonYN = "Y";
                }
                else
                {
                    f.ShowHoldButtonYN = "N";
                }

                //f.QueryString = queryString;


                sql = $@"exec dwsp_FormWise_2ndCon '{FormID + "_2NDCON"}'";
                dt = getDataTable_Ext(sql, fMaster);
                string SecondCon_paraValue = "";
                if (dt.hasRow())
                {
                    SecondCon_paraValue = dt.Rows[0]["SecondConYN"].toString();
                    if (SecondCon_paraValue == "Y")
                    {
                        f.SecondConnectionYN = "Y";
                    }
                    else
                    {
                        f.SecondConnectionYN = "N";
                    }
                }
                else
                {
                    f.SecondConnectionYN = "N";
                }

            }
            catch (Exception ex)
            {
                fMaster = new FormMaster();
            }






            return fMaster;
            */
			#endregion


			FormMaster fMaster = new FormMaster();

			try
			{
				string apiUrl = GetApiUrl();
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "getFormMasterByFormID");
				SpExecute_Entity pObj = new SpExecute_Entity();
				pObj.formSettings = formSettings;
				pObj.sp_name = FormID;

				//fMaster = apiUrl.PostAsync<FormMaster>(pObj);//commented by zaman at 16-02-2025
				fMaster = pObj.getFormMaster();// Added by zaman at 16-02-2025

			}
			catch (Exception ex)
			{
				fMaster = new FormMaster();
				throw ex;
			}

			return fMaster;
		}


		//public FormMaster getFormMaster_From_Cache(string FormID)
		//{
		//	FormMaster fMaster = new FormMaster();
		//	FX_FormMstr fx_f = new FX_FormMstr();
		//	DataSet ds = new DataSet();
		//	DataTable dt = new DataTable();
		//	string ExtentionFormYN = "N";
		//	string dbName = "APP_DB".getSettingsValue();
		//	string DatabaseType = "DatabaseType".getSettingsValue();

		//	try
		//	{
		//		string APPID = "APPID".getSettingsValue();
		//		bool ax = APPID.doCache_FormMstr();
		//		bool bx = APPID.doCache_FX_FormMstr();
		//		fMaster = FormID.getFormMaster();
		//		f.ExtentionFormYN = "N";



		//		fx_f = FormID.getFX_FormMstr();

		//		if (f != null && !f.FormID.isNullOrEmpty())
		//		{
		//			if (fx_f != null && !fx_f.FormID.isNullOrEmpty())
		//			{
		//				f.ExtentionFormYN = "N";
		//				//RID
		//				//ClientID
		//				//FormID
		//				//DeveloperID
		//				f.Module = fx_f.Module;
		//				f.FormName = fx_f.FormName;
		//				//f.sysdate
		//				//f.Status
		//				f.AppType = fx_f.AppType;
		//				f.sortOrder = fx_f.sortOrder;
		//				//f.TblName
		//				//f.ChangeTableStructureYN
		//				f.NumberOfColumns = fx_f.NumberOfColumns;
		//				f.Voucher_Tab_Show_YN = fx_f.Voucher_Tab_Show_YN;
		//				//f.Logic_Class
		//				//f.DLL_Path
		//				//f.Load_Func_Name
		//				//f.Validation_Func_Name
		//				//f.Save_Func_Name
		//				//f.Update_Func_Name
		//				//f.Del_Func_Name
		//				//f.Find_Func_Name
		//				//f.Lost_Focus_Func_Name
		//				//f.Command_Func_Name
		//				f.Save_Btn_VisibleYN = fx_f.Save_Btn_VisibleYN;
		//				f.Update_Btn_VisibleYN = fx_f.Update_Btn_VisibleYN;
		//				f.Delete_Btn_VisibleYN = fx_f.Delete_Btn_VisibleYN;
		//				//f.Voucher_Class
		//				//f.Voucher_DLL_Path
		//				f.AuthorizeYN = fx_f.AuthorizeYN;
		//				fMaster.lc_type_code = fx_f.lc_type_code;
		//				fMaster.charge_voucher_opType = fx_f.charge_voucher_opType;
		//				fMaster.margin_voucher_opType = fx_f.margin_voucher_opType;
		//				f.Copy_Btn_VisibleYN = fx_f.Copy_Btn_VisibleYN;
		//				f.reportYN = fx_f.reportYN;
		//			}
		//		}
		//		else
		//		{
		//			//fMaster = fx_f;
		//			if (fx_f != null)
		//			{
		//				f.ExtentionFormYN = "Y";
		//				f.RID = fx_f.RID;
		//				f.ClientID = fx_f.ClientID;
		//				f.FormID = fx_f.FormID;
		//				f.DeveloperID = fx_f.DeveloperID;
		//				f.Module = fx_f.Module;
		//				f.FormName = fx_f.FormName;
		//				f.sysdate = fx_f.sysdate;
		//				f.Status = fx_f.Status;
		//				f.AppType = fx_f.AppType;
		//				f.sortOrder = fx_f.sortOrder;
		//				f.TblName = fx_f.TblName;
		//				f.ChangeTableStructureYN = fx_f.ChangeTableStructureYN;
		//				f.NumberOfColumns = fx_f.NumberOfColumns;
		//				f.Voucher_Tab_Show_YN = fx_f.Voucher_Tab_Show_YN;
		//				f.Logic_Class = fx_f.Logic_Class;
		//				f.DLL_Path = fx_f.DLL_Path;
		//				f.Load_Func_Name = fx_f.Load_Func_Name;
		//				f.Validation_Func_Name = fx_f.Validation_Func_Name;
		//				f.Save_Func_Name = fx_f.Save_Func_Name;
		//				f.Update_Func_Name = fx_f.Update_Func_Name;
		//				f.Del_Func_Name = fx_f.Del_Func_Name;
		//				f.Find_Func_Name = fx_f.Find_Func_Name;
		//				f.Lost_Focus_Func_Name = fx_f.Lost_Focus_Func_Name;
		//				f.Command_Func_Name = fx_f.Command_Func_Name;
		//				f.Save_Btn_VisibleYN = fx_f.Save_Btn_VisibleYN;
		//				f.Update_Btn_VisibleYN = fx_f.Update_Btn_VisibleYN;
		//				f.Delete_Btn_VisibleYN = fx_f.Delete_Btn_VisibleYN;
		//				f.Voucher_Class = fx_f.Voucher_Class;
		//				f.Voucher_DLL_Path = fx_f.Voucher_DLL_Path;
		//				f.AuthorizeYN = fx_f.AuthorizeYN;
		//				fMaster.lc_type_code = fx_f.lc_type_code;
		//				fMaster.charge_voucher_opType = fx_f.charge_voucher_opType;
		//				fMaster.margin_voucher_opType = fx_f.margin_voucher_opType;
		//				f.Copy_Btn_VisibleYN = fx_f.Copy_Btn_VisibleYN;
		//				f.reportYN = fx_f.reportYN;
		//				f.app_db_name = fx_f.app_db_name;
		//			}
		//		}




		//		if (f.FormID.isNullOrEmpty())
		//		{
		//			return fMaster;
		//		}

		//		string SecondConYN = "";
		//		ax = APPID.doCache_FX_Common_parameter();
		//		var fxCommonParam = $@"{FormID + "_2NDCON"}".getFX_Common_parameter();
		//		if (fxCommonParam != null)
		//		{
		//			SecondConYN = fxCommonParam.para_value;
		//		}

		//		string Temp_file_name_rid = "";
		//		ax = APPID.doCache_FX_Form_TempFile_Name_RID();
		//		var getFX_Form_TempFile_Name_RID = FormID.getFX_Form_TempFile_Name_RID();
		//		if (getFX_Form_TempFile_Name_RID != null)
		//		{
		//			Temp_file_name_rid = getFX_Form_TempFile_Name_RID.Temp_file_name_rid;
		//		}

		//		#region SecondConnectionYN
		//		if (SecondConYN.isNullOrEmpty())
		//		{
		//			f.SecondConnectionYN = "N";
		//		}
		//		else
		//		{
		//			f.SecondConnectionYN = SecondConYN;
		//		}
		//		#endregion

		//		#region ShowHoldButtonYN
		//		if (Temp_file_name_rid.isNullOrEmpty())
		//		{
		//			f.ShowHoldButtonYN = "N";
		//		}
		//		else
		//		{
		//			f.ShowHoldButtonYN = Temp_file_name_rid;
		//		}
		//		#endregion



		//		try
		//		{
		//			//this block inside try/catch because, is meta_info table does not exist in oracle then no errow will raise
		//			//sql = $@"SELECT Meta_Value FROM Form_Meta_Info WHERE Meta_ID = '{FormID}' AND Meta_Key = 'FORM_COPY_EVENT'";
		//			//dt = getDataTable(sql, dbName);
		//			string CopyEvent = "";
		//			ax = APPID.doCache_Form_Meta_Info();
		//			var getForm_Meta_Info = FormID.getForm_Meta_Info("FORM_COPY_EVENT");
		//			if (getForm_Meta_Info != null)
		//			{
		//				CopyEvent = getForm_Meta_Info.Meta_Value;
		//			}

		//			var getForm_DoFindShowYN = FormID.getForm_Meta_Info("DOFIND_SHOW_YN");
		//			if (getForm_DoFindShowYN != null)
		//			{
		//				f.ShowFindYN = getForm_DoFindShowYN.Meta_Value;
		//			}


		//			#region CopyEvent
		//			if (CopyEvent.isNullOrEmpty())
		//			{
		//				f.CopyEvent = "";
		//			}
		//			else
		//			{
		//				f.CopyEvent = CopyEvent;
		//			}
		//			#endregion
		//		}
		//		catch (Exception exxx)
		//		{
		//			//no need to throw exception
		//			app_error_log_entity err = new app_error_log_entity();
		//			err.query_text = "";
		//			err.error_msg = exxx.Message;
		//			err.remarks = "getFormMasterByFormID of DMC controller";
		//			new CommonDataService().InsertError2DB(err);

		//		}


		//	}
		//	catch (Exception ex)
		//	{
		//		//new CommonDataService().InsertError2DB(pObj.sp_name, ex.Message, "");
		//		app_error_log_entity err = new app_error_log_entity();
		//		err.query_text = FormID;
		//		err.error_msg = ex.Message;
		//		err.remarks = "getFormMasterByFormID of DMC controller";
		//		new CommonDataService().InsertError2DB(err);

		//		fMaster = new FormMaster();
		//	}


		//	return fMaster;

		//}


		public Task<FormFields[]> getFormParametersByFormID(FormMaster fMaster, MySession mSession)
		{
			List<FormFields> rvList = new List<FormFields>();
			rvList = wsp_getFormParameters(fMaster, mSession);

			return Task.FromResult(rvList.ToArray());
		}


		public Task<FormMaster[]> getFormList()
		{
			List<FormMaster> rvList = new List<FormMaster>();
			DataTable dt = new DataTable();

			string sql = string.Format(@"SELECT * FROM wv_FormMstr where status = 1 ");
			/*
            string apiUrl = GetTableUrl(sql);

            dt = Get<DataTable>(apiUrl);
            */


			//string apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			//SpExecute_Entity pObj = new SpExecute_Entity(); 
			//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
			//dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

			dt = getDataTable(sql);


			if (dt.hasRow())
			{
				rvList = dt.ToConvetList<FormMaster>();
			}
			return Task.FromResult(rvList.ToArray());

		}


		public List<FieldValues> getParamValuesList(FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Get param Value List");

			List<FieldValues> rvList = new List<FieldValues>();
			List<FieldValues> rvListCopy = new List<FieldValues>();
			List<FieldValues> TemprvList = new List<FieldValues>();

			string APPID = "APPID".getSettingsValue();
			//bool ax = APPID.doCache_Form_DDFill_Parameters();

			List<FormFields> allFields = new List<FormFields>();
			if (FormFieldValues_CacheYN == "Y")
			{
				//allFields = fMaster.FormID.getAllFieldList();
				//rvList = fMaster.FormID.getFieldValues();

			}
			else
			{
				allFields = wsp_getFormParameters4InputList(fMaster, mSession);
				string apiUrl = GetUrl_GetFieldValuesList(fMaster.FormID);
				rvList = Get<List<FieldValues>>(apiUrl);
			}





			//foreach (FieldValues f in rvList)
			//{
			//	FieldValues f1 = new FieldValues();
			//	f1.DataText = f.DataText;
			//	f1.DataValue = f.DataValue;
			//	f1.RID = f.RID;
			//	f1.ValueSource = f.ValueSource;
			//	f1.Value_Type = f.Value_Type;
			//	rvListCopy.Add(f1);
			//}

			rvListCopy = rvList.DeepCopy();

			foreach (FieldValues fv in rvList)
			{
				//rvListCopy.Remove(r)

				string QuerySource = fv.ValueSource;
				string Value_Type = fv.Value_Type;
				string RID = fv.RID;

				if (QuerySource.Contains("{0}"))
				{
					var itemToRemove = rvListCopy.Single(r => r.RID == fv.RID);
					rvListCopy.Remove(itemToRemove);

					string pSql = "";
					List<Form_DDFill_Parameters> ddFilList = new List<Form_DDFill_Parameters>();

					if (FormFieldValues_CacheYN == "Y")
					{
						//string pSql = string.Format(@"select * from wv_Form_DDFill_Parameters where RID = '{0}'", RID);
						//ddFilList = RID.getForm_DDFill_Parameters();

					}
					else
					{
						pSql = string.Format(@"select * from wv_Form_DDFill_Parameters where RID = '{0}'", RID);
						fMaster.AddConsoleLog("executing Query as");
						fMaster.AddConsoleLog(pSql.DoEncrypt_Log());
						DataTable dt = getDataTable(pSql);
						fMaster.AddConsoleLog("Query execute Successfully");

						ddFilList = dt.ToConvetList<Form_DDFill_Parameters>();
					}




					//apiUrl = GetApiUrl();
					//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
					//SpExecute_Entity pObj = new SpExecute_Entity(); 
					//pObj.sp_name = pSql;
					//DataTable dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025



					string[] values = new string[15];
					int i = 0;
					string sql = "";
					foreach (Form_DDFill_Parameters ddf in ddFilList)
					{
						if (ddf.Value_Type == "SESSION")
						{
							ddf.Value = mSession.getSessionValueByToken(mSession, ddf.Value_Keyword);
						}
						if (ddf.Value_Type == "STATIC")
						{
							ddf.Value = ddf.Value_Keyword;
						}


						if (ddf.Value_Type == "FIELD")
						{
							FormFields first = null;
							if (fParameters.Any(r => r.RID == ddf.Value_Keyword)) //if field is visible
							{
								foreach (var r in fParameters)
								{
									if (r.RID == ddf.Value_Keyword)
									{
										first = r;
										break;
									}
								}
							}
							else
							{
								foreach (var r in allFields)
								{
									if (r.RID == ddf.Value_Keyword)
									{
										first = r;
										break;
									}
								}
							}



							if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
							{
								ddf.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
							}
							else
							{
								ddf.Value = first.FieldValue;
							}
						}

						//values[i] = ddf.Value;
						//added at 24-06-2023
						if (ddf.Value.isNullOrEmpty())
						{
							values[i] = "";
						}
						else
						{
							values[i] = ddf.Value;
						}
						i += 1;

					}


					#region Prepare SQL 


					if (ddFilList.Count == 1)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"));
					}
					if (ddFilList.Count == 2)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
					}
					if (ddFilList.Count == 3)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
					}
					if (ddFilList.Count == 4)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
					}
					if (ddFilList.Count == 5)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
					}
					if (ddFilList.Count == 6)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"));
					}
					if (ddFilList.Count == 7)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
					}
					if (ddFilList.Count == 8)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
					}
					if (ddFilList.Count == 9)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
					}
					if (ddFilList.Count == 10)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
					}
					if (ddFilList.Count == 11)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
					}
					if (ddFilList.Count == 12)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"));
					}
					if (ddFilList.Count == 13)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"));
					}
					if (ddFilList.Count == 14)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
					}
					if (ddFilList.Count == 15)
					{
						sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
					}


					#endregion




					/*
                    pObj = new SpExecute_Entity(); 
                    pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
                    DataTable dt1 = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025
                    */
					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					DataTable dt1 = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog("Query execute Successfully");

					TemprvList = dt1.ToConvetList<FieldValues>();
					foreach (var p in TemprvList)
					{
						p.RID = fv.RID;
						//p.FormID = fv.FormID;
						//p.FieldIndex = fv.FieldIndex;
						p.ValueSource = fv.ValueSource;
					}

					rvListCopy.AddRange(TemprvList);
				}

			}

			if (rvListCopy.Count > 0)
			{
				rvList = new List<FieldValues>();
				rvList.AddRange(rvListCopy);
			}

			//return Task.FromResult(rvList.ToArray());

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Get param Value List");
			return rvList;

		}




		//public Task<DataTable> getFormFindDt(string SearchKey)
		//{
		//    DataTable rvDt = new DataTable();
		//    try
		//    {
		//        rvDt = _getFormFindDt(SearchKey);
		//    }
		//    catch (Exception ex)
		//    {
		//        throw ex;
		//    }

		//    return Task.FromResult(rvDt);

		//}

		//public DataTable _getFormFindDt(string SearchKey)
		//{
		//    DataTable rvDt = new DataTable();

		//    if (string.IsNullOrWhiteSpace(SearchKey))
		//    {
		//        return rvDt;
		//    }


		//    string sql = "";
		//    string AutoCompleteTable = "FormMstr", AutoCompleteColumn = "FormID";

		//    DataTable colListDT = new DataTable();
		//    sql = string.Format(@"SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{0}'", AutoCompleteTable);

		//    /*
		//    string apiUrl = GetTableUrl_Ext(sql);

		//    colListDT = apiUrl.Get<DataTable>();
		//    */

		//    //string apiUrl = GetApiUrl();
		//    //apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
		//    //SpExecute_Entity pObj = new SpExecute_Entity(); 
		//    //pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
		//    //colListDT = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

		//    colListDT = sql.getDataTable();

		//    string whereCondition = "";
		//    if (colListDT != null && colListDT.Rows.Count > 0)
		//    {
		//        foreach (DataRow dr in colListDT.Rows)
		//        {
		//            if (string.IsNullOrWhiteSpace(whereCondition))
		//            {
		//                whereCondition = string.Format(@"{0} {1} like '%{2}%'", whereCondition, dr["COLUMN_NAME"].toString(), SearchKey);
		//            }
		//            else
		//            {
		//                whereCondition = string.Format(@"{0} or {1} like '%{2}%'", whereCondition, dr["COLUMN_NAME"].toString(), SearchKey);
		//            }
		//        }
		//    }

		//    if (whereCondition.isNullOrEmpty())
		//    {
		//        sql = string.Format(@"select * from {0} ", AutoCompleteTable);
		//    }
		//    else
		//    {
		//        sql = string.Format(@"select * from {0} where {1}", AutoCompleteTable, whereCondition);
		//    }

		//    /*
		//    apiUrl = GetTableUrl_Ext(sql);
		//    rvDt = apiUrl.Get<DataTable>();
		//    */

		//    //apiUrl = GetApiUrl();
		//    //apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
		//    //pObj = new SpExecute_Entity(); 
		//    //pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
		//    //rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

		//    rvDt = getDataTable(sql, "");


		//    if (rvDt.hasRow())
		//    {
		//        rvDt.Columns.Add("DataValueField");

		//        foreach (DataRow dr in rvDt.Rows)
		//        {
		//            dr["DataValueField"] = dr[AutoCompleteColumn].toString();
		//        }

		//    }



		//    return rvDt;
		//}







		public Task<DataTable> getAutoCompleteGridDt(List<FormFields> fParameters, int parameterIndex, string SearchKey, MySession mSession, FormMaster fMaster)
		{
			DataTable rvDt = new DataTable();
			try
			{
				rvDt = _autoCompleteDt_New(fParameters, parameterIndex, SearchKey, mSession, fMaster);
				if (!rvDt.hasRow())
				{
					rvDt.Columns.Add("EmptyDataSet");
					DataRow dr = rvDt.NewRow();
					dr["EmptyDataSet"] = "No Data Found !";
					rvDt.Rows.Add(dr);

				}
			}
			catch (Exception ex)
			{
				rvDt.Columns.Add("ErrorMessage");
				DataRow dr = rvDt.NewRow();
				dr["ErrorMessage"] = ex.Message;
				rvDt.Rows.Add(dr);
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getAutoCompleteGridDt Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getAutoCompleteGridDt Error >> {ex.Message}");
			}

			return Task.FromResult(rvDt);

		}

		public DataTable _autoCompleteDt_New(List<FormFields> fParameters, int parameterIndex, string SearchKey, MySession mSession, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"starting Execute Method Of _autoCompleteDt_New ");

			DataTable rvDt = new DataTable();
			FormFields p = fParameters.Where(r => r.FieldIndex == parameterIndex).FirstOrDefault();

			string FormID = p.FormID;

			DataTable dt = new DataTable();
			string tSql = string.Format(@"SELECT AutoCompleteQuery FROM wv_FormFields WHERE FormID = '{0}' AND FieldIndex = {1}", FormID, parameterIndex);

			//string apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			//SpExecute_Entity pObj1 = new SpExecute_Entity();
			//pObj1.sp_name = tSql;
			//dt = apiUrl.PostAsync<DataTable>(pObj1);
			fMaster.AddConsoleLog($@"Starting Execute Auto Complete Query");
			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{tSql.DoEncrypt_Log()}'");
			dt = getDataTable(tSql);
			fMaster.AddConsoleLog($@"Successfully Execute Auto Complete Query");




			string AutoCompleteColumn = p.AutoCompleteColumn;
			string QuerySource = dt.Rows[0]["AutoCompleteQuery"].toString();


			dt = new DataTable();
			tSql = string.Format(@"SELECT * FROM wv_Form_AutoFill_Parameters WHERE RID = '{0}'", p.RID);

			//apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			//pObj1 = new SpExecute_Entity();
			//pObj1.sp_name = tSql;
			//dt = apiUrl.PostAsync<DataTable>(pObj1);
			fMaster.AddConsoleLog($@"Starting Execute Auto Fill Parameter");
			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{tSql.DoEncrypt_Log()}'");
			dt = getDataTable(tSql);
			fMaster.AddConsoleLog($@"Successfully Execute Auto Fill Parameter");


			if (dt.hasRow())
			{
				string sql = "";
				string[] values = new string[15];
				List<Form_AutoFill_Parameters> afpList = new List<Form_AutoFill_Parameters>();
				afpList = dt.ToConvetList<Form_AutoFill_Parameters>();

				int i = 0;
				foreach (Form_AutoFill_Parameters afp in afpList)
				{
					if (afp.Value_Type == "SESSION")
					{
						afp.Value = mSession.getSessionValueByToken(mSession, afp.Value_Keyword);
					}
					if (afp.Value_Type == "INPUT")
					{
						afp.Value = SearchKey;
					}
					if (afp.Value_Type == "STATIC")
					{
						afp.Value = afp.Value_Keyword;
					}
					if (afp.Value_Type == "FIELD")
					{

						var autoCompleteField = fParameters.FirstOrDefault(r => r.FieldIndex == parameterIndex);
						if (afp.Value_Keyword == autoCompleteField.RID)
						{
							afp.Value = autoCompleteField.AutoCompleteFindText;
						}
						else
						{
							FormFields first = null;
							foreach (var r in fParameters)
							{
								if (r.RID == afp.Value_Keyword)
								{
									first = r;
									break;
								}
							}

							if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
							{
								afp.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
							}
							else
							{
								afp.Value = first.FieldValue;
							}
						}
					}

					//values[i] = afp.Value;
					//added at 24-06-2023
					if (afp.Value.isNullOrEmpty())
					{
						values[i] = "";
					}
					else
					{
						values[i] = afp.Value;
					}
					i += 1;
				}

				#region Prepare SQL

				if (afpList.Count == 1)
				{
					sql = string.Format(QuerySource, values[0]);
				}
				if (afpList.Count == 2)
				{
					sql = string.Format(QuerySource, values[0], values[1]);
				}
				if (afpList.Count == 3)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2]);
				}
				if (afpList.Count == 4)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3]);
				}
				if (afpList.Count == 5)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4]);
				}
				if (afpList.Count == 6)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5]);
				}
				if (afpList.Count == 7)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
				}
				if (afpList.Count == 8)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
				}
				if (afpList.Count == 9)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8]);
				}
				if (afpList.Count == 10)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9]);
				}
				if (afpList.Count == 11)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10]);
				}
				if (afpList.Count == 12)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11]);
				}
				if (afpList.Count == 13)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12]);
				}
				if (afpList.Count == 14)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12], values[13]);
				}
				if (afpList.Count == 15)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12], values[13], values[14]);
				}

				#endregion

				/*
                apiUrl = GetTableUrl_Ext(sql);
                rvDt = apiUrl.Get<DataTable>();
                */

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

				//rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				fMaster.AddConsoleLog($@"Starting Execute Generate SQL Query");
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
				rvDt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog($@"Successfully Execute Generate SQL Query");



			}
			else
			{
				/*
                string sql = string.Format(QuerySource, SearchKey);
                apiUrl = GetTableUrl_Ext(sql);
                rvDt = apiUrl.Get<DataTable>();
                */
				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//string sql = string.Format(QuerySource, SearchKey);
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

				//rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				string sql = string.Format(QuerySource, SearchKey);
				fMaster.AddConsoleLog($@"Starting Execute Generate Sql");
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
				rvDt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog($@"Successfully Execute Generate Sql");


			}


			if (rvDt.hasRow())
			{
				rvDt.Columns.Add("DataValueField");
				if (rvDt.Columns.Contains(AutoCompleteColumn))
				{
					foreach (DataRow dr in rvDt.Rows)
					{
						dr["DataValueField"] = dr[AutoCompleteColumn].toString();
					}
				}
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of _autoCompleteDt_New ");
			return rvDt;
		}
		public DataTable _autoCompleteDt(List<FormFields> fParameters, int parameterIndex, string SearchKey)
		{
			DataTable rvDt = new DataTable();
			string apiUrl = "";
			if (string.IsNullOrWhiteSpace(SearchKey))
			{
				return rvDt;
			}


			string sql = "";
			string AutoCompleteTable = "", AutoCompleteColumn = "";
			AutoCompleteTable = fParameters.Where(r => r.FieldIndex == parameterIndex).FirstOrDefault()
				.AutoCompleteTable;
			AutoCompleteColumn = fParameters.Where(r => r.FieldIndex == parameterIndex).FirstOrDefault()
				.AutoCompleteColumn;



			if (SearchKey.toTrim().ToUpper() == "ALL")
			{
				sql = string.Format(@"select * from {0}", AutoCompleteTable);

			}
			else
			{
				sql = string.Format(@"SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{0}'", AutoCompleteTable);

				/*
                apiUrl = GetTableUrl_Ext(sql);
                DataTable colListDT = apiUrl.Get<DataTable>();
                */

				//apiUrl = GetApiUrl();
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj1 = new SpExecute_Entity();
				//pObj1.sp_name = sql;
				//DataTable colListDT = apiUrl.PostAsync<DataTable>(pObj1);

				DataTable colListDT = sql.getDataTable();






				string whereCondition = "";
				if (colListDT != null && colListDT.Rows.Count > 0)
				{
					foreach (DataRow dr in colListDT.Rows)
					{
						if (string.IsNullOrWhiteSpace(whereCondition))
						{
							whereCondition = string.Format(@"{0} {1} like '%{2}%'", whereCondition, dr["COLUMN_NAME"].toString(), SearchKey);
						}
						else
						{
							whereCondition = string.Format(@"{0} or {1} like '%{2}%'", whereCondition, dr["COLUMN_NAME"].toString(), SearchKey);
						}
					}
				}

				if (whereCondition.isNullOrEmpty())
				{
					sql = string.Format(@"select * from {0} ", AutoCompleteTable);
				}
				else
				{
					sql = string.Format(@"select * from {0} where {1}", AutoCompleteTable, whereCondition);
				}

			}

			/*
            apiUrl = GetTableUrl_Ext(sql);
            rvDt = apiUrl.Get<DataTable>();
            */

			//apiUrl = GetApiUrl();
			////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
			//SpExecute_Entity pObj2 = new SpExecute_Entity();
			//pObj2.sp_name = sql;
			//rvDt = apiUrl.PostAsync<DataTable>(pObj2);


			rvDt = sql.getDataTable();




			if (rvDt.hasRow())
			{
				rvDt.Columns.Add("DataValueField");

				foreach (DataRow dr in rvDt.Rows)
				{
					dr["DataValueField"] = dr[AutoCompleteColumn].toString();
				}

			}



			return rvDt;
		}

		public DataTable getFindGridDt(string FormID, string SearchKey, string colName, int ParameterIndex, List<FormFields> fParameters, MySession mSession, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute getFindGridDt From DMC Service");
			DataTable rvDt = new DataTable();
			try
			{
				rvDt = _findGridDt(FormID, SearchKey, colName, ParameterIndex, fParameters, mSession, fMaster);

				if (!rvDt.hasRow())
				{
					rvDt.Columns.Add("EmptyDataSet");
					DataRow dr = rvDt.NewRow();
					dr["EmptyDataSet"] = "No Data Found !";
					rvDt.Rows.Add(dr);

				}


				if (rvDt.hasRow())
				{
					bool EmptySourceQuery = false;
					foreach (DataColumn dc in rvDt.Columns)
					{
						if (dc.ColumnName == "EmptySourceQuery")
						{
							EmptySourceQuery = true;
							break;
						}
					}

					if (EmptySourceQuery)
					{
						return rvDt;
					}
				}



				if (rvDt.hasRow())
				{
					bool Is_RID_colExist = false;
					foreach (DataColumn dc in rvDt.Columns)
					{
						if (dc.ColumnName.toUpper() == "RID")
						{
							Is_RID_colExist = true;
							break;
						}
					}

					if (!Is_RID_colExist)
					{
						rvDt = new DataTable();
						rvDt.Columns.Add("Invalid");
						DataRow dr = rvDt.NewRow();
						dr["Invalid"] = "Invalid Data Set. RID Column not Found in the result set. ";
						rvDt.Rows.Add(dr);

					}
				}


			}
			catch (Exception ex)
			{
				rvDt.Columns.Add("ErrorMessage");
				DataRow dr = rvDt.NewRow();
				dr["ErrorMessage"] = ex.Message;
				rvDt.Rows.Add(dr);
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getFindGridDt Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFindGridDt Error >> {ex.Message}");
			}
			fMaster.AddConsoleLog($@"Successfully Execute getFindGridDt From DMC Service");
			return rvDt;

		}

		/*
        private DataTable _findGridDt(string formID, string searchKey, string colName, int ParameterIndex)
        {
            DataTable rvDt = new DataTable();

            if (string.IsNullOrWhiteSpace(searchKey))
            {
                return rvDt;
            }



            string sql = string.Format(@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = {1} AND Trigger_Type = 'FINDGRID'", formID, ParameterIndex);



            string apiUrl = GetApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
            //apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
            SpExecute_Entity pObj2 = new SpExecute_Entity();
            pObj2.sp_name = sql;
            DataTable dt = apiUrl.PostAsync<DataTable>(pObj2);



            if (dt.hasRow())
            {
                sql = string.Format(dt.Rows[0]["AutoFill_Source"].toString(), searchKey);

                //apiUrl = GetTableUrl_Ext(sql);
                //rvDt = apiUrl.Get<DataTable>();

                apiUrl = GetApiUrl();
                apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
                SpExecute_Entity pObj = new SpExecute_Entity(); 
                pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

                rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025
            }
            else
            {
                rvDt = new DataTable();
                rvDt.Columns.Add("EmptySourceQuery");
                DataRow dr = rvDt.NewRow();
                dr["EmptySourceQuery"] = "Find Form Trigger is not defined.";
                rvDt.Rows.Add(dr);
            }

            return rvDt;
        }
*/
		//public DataTable _findGridDt(string formID, string SearchKey, string colName, int ParameterIndex, List<FormFields> fParameters, MySession mSession)
		//{
		//    DataTable rvDt = new DataTable();

		//    rvDt = new DMC_Service()._findGridDt(formID, SearchKey, colName, ParameterIndex, fParameters, mSession);

		//    return rvDt;
		//}

		public DataTable _findGridDt(string formID, string SearchKey, string colName, int ParameterIndex, List<FormFields> fParameters, MySession mSession, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"starting Execute Method Of _findGridDt");

			DataTable rvDt = new DataTable();
			string sql = "";
			string QuerySource = "";
			string triggerID = "";
			if (string.IsNullOrWhiteSpace(SearchKey))
			{
				return rvDt;
			}

			sql = string.Format(@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = {1} AND Trigger_Type = 'FINDGRID'", formID, ParameterIndex);

			fMaster.AddConsoleLog($@"Starting Execute Form Trigger");
			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
			DataTable dt = getDataTable(sql);
			fMaster.AddConsoleLog($@"Successfully Execute Form Trigger");
			if (dt.hasRow())
			{
				QuerySource = dt.Rows[0]["AutoFill_Source"].toString();
				triggerID = dt.Rows[0]["Trigger_ID"].toString();
			}
			else
			{
				rvDt = new DataTable();
				rvDt.Columns.Add("EmptySourceQuery");
				DataRow dr = rvDt.NewRow();
				dr["EmptySourceQuery"] = "Find Form Trigger is not defined.";
				rvDt.Rows.Add(dr);

				return rvDt;
			}

			if (!QuerySource.isNullOrEmpty())
			{
				dt = new DataTable();
				string tSql = string.Format(@"SELECT * FROM wv_Form_AutoFill_Parameters WHERE RID = '{0}'", triggerID);
				fMaster.AddConsoleLog($@"Starting Execute Form Auto Fill Parameter");
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{tSql.DoEncrypt_Log()}'");
				dt = getDataTable(tSql);
				fMaster.AddConsoleLog($@"Successfully Execute Form Auto Fill Parameter");
				if (dt.hasRow())
				{
					string[] values = new string[15];
					List<Form_AutoFill_Parameters> afpList = new List<Form_AutoFill_Parameters>();
					afpList = dt.ToConvetList<Form_AutoFill_Parameters>();

					int i = 0;
					foreach (Form_AutoFill_Parameters afp in afpList)
					{
						if (afp.Value_Type == "SESSION")
						{
							afp.Value = mSession.getSessionValueByToken(mSession, afp.Value_Keyword);
						}
						if (afp.Value_Type == "INPUT")
						{
							afp.Value = SearchKey;
						}
						if (afp.Value_Type == "STATIC")
						{
							afp.Value = afp.Value_Keyword;
						}
						if (afp.Value_Type == "FIELD")
						{
							FormFields first = null;
							foreach (var r in fParameters)
							{
								if (r.RID == afp.Value_Keyword)
								{
									first = r;
									break;
								}
							}

							if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
							{
								afp.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
							}
							else
							{
								afp.Value = first.FieldValue;
							}
						}

						//values[i] = afp.Value;
						//added at 24-06-2023
						if (afp.Value.isNullOrEmpty())
						{
							values[i] = "";
						}
						else
						{
							values[i] = afp.Value;
						}
						i += 1;
					}

					#region Prepare SQL

					if (afpList.Count == 1)
					{
						sql = string.Format(QuerySource, values[0]);
					}
					if (afpList.Count == 2)
					{
						sql = string.Format(QuerySource, values[0], values[1]);
					}
					if (afpList.Count == 3)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2]);
					}
					if (afpList.Count == 4)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3]);
					}
					if (afpList.Count == 5)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4]);
					}
					if (afpList.Count == 6)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5]);
					}
					if (afpList.Count == 7)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
					}
					if (afpList.Count == 8)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
					}
					if (afpList.Count == 9)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8]);
					}
					if (afpList.Count == 10)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9]);
					}
					if (afpList.Count == 11)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10]);
					}
					if (afpList.Count == 12)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11]);
					}
					if (afpList.Count == 13)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12]);
					}
					if (afpList.Count == 14)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12], values[13]);
					}
					if (afpList.Count == 15)
					{
						sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12], values[13], values[14]);
					}

					#endregion

					fMaster.AddConsoleLog($@"Starting Execute Generate Sql");
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
					rvDt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog($@"Successfully Execute Generate Sql");
				}
				else
				{
					sql = string.Format(QuerySource, SearchKey);
					fMaster.AddConsoleLog($@"Starting Execute Generate Sql From else");
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
					rvDt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog($@"Successfully Execute Generate Sql");
				}
			}
			else
			{
				rvDt = new DataTable();
				rvDt.Columns.Add("EmptySourceQuery");
				DataRow dr = rvDt.NewRow();
				dr["EmptySourceQuery"] = "Find Form Trigger is not defined.";
				rvDt.Rows.Add(dr);
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of _findGridDt");
			return rvDt;
		}




		public DataTable getFindGridDoubleClickDtForFillTheForm(string FormID, string SearchKey, string colName, int ParameterIndex, string RID, List<FormFields> fParameters, MySession mSession, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute getFindGridDoubleClickDtForFillTheForm Operation From DMC Service");

			DataTable rvDt = new DataTable();
			string sql = "";

			try
			{
				string spName = "";

				List<string> spValues = new List<string>();

				#region Get Sp Parameter value
				DataTable dt = _findGridDt(FormID, SearchKey, colName, ParameterIndex, fParameters, mSession, fMaster);
				if (dt.hasRow())
				{
					//DataTable RID_Dt = dt.Select("RID = '{0}'", RID).CopyToDataTable();
					DataRow[] drs = dt.Select(string.Format(@"RID = '{0}'", RID));

					if (drs.Length > 0)
					{
						foreach (DataColumn dc in dt.Columns)
						{
							spValues.Add(drs[0][dc].toString());
						}
					}
				}
				#endregion



				sql = string.Format(@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = {1} AND Trigger_Type = 'FINDFILL'", FormID, ParameterIndex);

				/*
                string apiUrl = GetTableUrl(sql);
                DataTable dtTrigger = apiUrl.Get<DataTable>();
                */

				//string apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj2 = new SpExecute_Entity();
				//pObj2.sp_name = sql;
				//DataTable dtTrigger = apiUrl.PostAsync<DataTable>(pObj2);

				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
				DataTable dtTrigger = getDataTable(sql);
				fMaster.AddConsoleLog($@"Query execution successfull.");




				if (dtTrigger.hasRow())
				{
					sql = dtTrigger.Rows[0]["AutoFill_Source"].toString();
					sql = getPreparedSQL(sql, spValues);

					/*
                    apiUrl = GetTableUrl_Ext(sql);
                    rvDt = apiUrl.Get<DataTable>();
                    */

					//apiUrl = GetApiUrl();
					////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
					//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
					//SpExecute_Entity pObj3 = new SpExecute_Entity();
					//pObj3.sp_name = sql;
					//rvDt = apiUrl.PostAsync<DataTable>(pObj3);

					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
					rvDt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog($@"Query execution successfull.");


				}

			}
			catch (Exception ex)
			{
				rvDt.Columns.Add("ErrorMessage");
				DataRow dr = rvDt.NewRow();
				dr["ErrorMessage"] = ex.Message;
				rvDt.Rows.Add(dr);
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service getFindGridDoubleClickDtForFillTheForm Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFindGridDoubleClickDtForFillTheForm Error > {ex.Message}");
			}
			fMaster.AddConsoleLog($@"Successfully Execute getFindGridDoubleClickDtForFillTheForm Operation From DMC Service");
			return rvDt;

		}

		//public string getPreparedSQL(string sql, List<string> spValues)
		//{
		//    string rv = "";

		//    rv = new DMC_Service().getPreparedSQL(sql, spValues);

		//    return rv;
		//}


		public string getPreparedSQL(string sql, List<string> spValues)
		{
			string rv = "";
			if (spValues.Count == 0)
			{
				rv = sql;
				return rv;
			}
			if (spValues.Count == 1)
			{
				rv = string.Format(sql, spValues[0]);
				return rv;
			}
			if (spValues.Count == 2)
			{
				rv = string.Format(sql, spValues[0], spValues[1]);
				return rv;
			}
			if (spValues.Count == 3)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2]);
				return rv;
			}
			if (spValues.Count == 4)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3]);
				return rv;
			}
			if (spValues.Count == 5)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4]);
				return rv;
			}
			if (spValues.Count == 6)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5]);
				return rv;
			}
			if (spValues.Count == 7)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5], spValues[6]);
				return rv;
			}
			if (spValues.Count == 8)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5], spValues[6], spValues[7]);
				return rv;
			}
			if (spValues.Count == 9)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5], spValues[6], spValues[8]);
				return rv;
			}
			if (spValues.Count == 10)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5], spValues[6], spValues[8], spValues[9]);
				return rv;
			}
			if (spValues.Count == 11)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5], spValues[6], spValues[8], spValues[9], spValues[10]);
				return rv;
			}
			if (spValues.Count == 12)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5], spValues[6], spValues[8], spValues[9], spValues[10], spValues[11]);
				return rv;
			}
			if (spValues.Count == 13)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5],
					spValues[6], spValues[8], spValues[9], spValues[10], spValues[11], spValues[12]);
				return rv;
			}
			if (spValues.Count == 14)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5],
					spValues[6], spValues[8], spValues[9], spValues[10], spValues[11], spValues[12], spValues[13]);
				return rv;
			}
			if (spValues.Count == 15)
			{
				rv = string.Format(sql, spValues[0], spValues[1], spValues[2], spValues[3], spValues[4], spValues[5],
					spValues[6], spValues[8], spValues[9], spValues[10], spValues[11], spValues[12], spValues[13], spValues[14]);
				return rv;
			}


			return rv;
		}

		public string ValidUserInput_console(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string operationName, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog("Starting DMC Default Validation");
			string rv = "OK";
			string apiUrl = "";

			if (string.IsNullOrWhiteSpace(FormID))
			{
				rv = "Invalid Form ID";
				return rv;
			}

			if (operationName.isNullOrEmpty())
			{
				rv = $@"Invalid Operation.";
				return rv;
			}

			if (operationName.NotIn("SAVE", "UPDATE", "DELETE", "INLINE"))
			{
				rv = $@"Invalid Operation. The Operation({operationName}) is not registerd.";
				return rv;
			}



			bool isOK = true;
			string IslamicYN = "IslamicYN".getSettingsValue();

			if (fMaster.Save_Func_Name.isNullOrEmpty() && fMaster.Update_Func_Name.isNullOrEmpty())
			{
				#region checking SP parameters and Form Fields



				string Tsql = $@"SELECT * FROM wv_FormOperation WHERE FormID = '{fMaster.FormID}' AND FormOperation = '{operationName}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(Tsql.DoEncrypt_Log());
				DataTable FormOperationDT = getDataTable(Tsql);
				fMaster.AddConsoleLog("Query execute Successfully");

				string spName = "";
				if (FormOperationDT.hasRow())
				{
					spName = FormOperationDT.Rows[0]["sp_name"].toString();
					if (spName.isNullOrEmpty())
					{
						rv = $@"Invalid SP Name({spName}).";
						return rv;
					}
				}
				Tsql = string.Format(@"SELECT OBJECT_NAME,ARGUMENT_NAME,DATA_TYPE,POSITION,IN_OUT FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{0}' ORDER BY POSITION ", spName.toUpper());
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(Tsql.DoEncrypt_Log());

				//apiUrl = GetTableUrl_Ext(Tsql);
				//DataTable spInfoDT = apiUrl.Get<DataTable>();

				DataTable spInfoDT = getDataTable_Ext(Tsql, fMaster);

				fMaster.AddConsoleLog("Query execute Successfully");

				fMaster.AddConsoleLog("getting all Fields4Input");
				DataTable FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);

				List<FormFields> allFields = new List<FormFields>();
				allFields = FormParameterDT.ToConvetList<FormFields>();
				fMaster.AddConsoleLog("All Fields4Input list generating successfull");

				if (spInfoDT.hasRow())
				{
					foreach (DataRow dr in spInfoDT.Rows)
					{
						string pValue = "";
						string pName = dr["ARGUMENT_NAME"].toString();
						string colName = pName.Replace("@", "");
						string In_Out = dr["IN_OUT"].toString();

						if (colName.toUpper().In("CHARGEVOUCHERINFO", "MARGINVOUCHERINFO", "VOUCHERDATA", "SCREENING_REF_IDS", "V_CHARGEVOUCHERINFO", "V_MARGINVOUCHERINFO", "V_VOUCHERDATA", "V_SCREENING_REF_IDS"))
						{
							continue;
						}

						if (colName.Contains("DMC_TXTCONTENT_"))
						{
							continue;
						}

						//FormFields p = allFields.Where(r =>
						//    r.ColName.toUpper() == colName.toUpper() ||
						//    r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();

						FormFields p = allFields.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();


						if (p == null)
						{
							isOK = false;
							rv = $@"SP has a parameter named ({colName}) but not found in field list.";
							break;
						}
					}
				}

				if (!isOK)
				{
					return rv;
				}

				#endregion
			}




			//foreach (var p in fParameters.Where(r => r.VisibleYN == "Y").ToList()) //commented by zaman at 25-05-2023 
			//foreach (var p in fParameters)//commented at 20-07-2023 by Zaman
			foreach (var p in fParameters.OrderBy(o => o.SortOrder).ToList())
			{
				/* commented at 06-08-2023 at TBL for considering Previouly oppend account
				if (!p.FieldValue.isNullOrEmpty() && p.enableYN == "Y")
				{
					var DropDownItemList = ParamValuesList.Where(r => r.RID == p.RID).ToList();

					if (DropDownItemList != null && DropDownItemList.Count > 0)
					{
						if (ParamValuesList.Any(r => r.DataValue == p.FieldValue))
						{
							//Do Nothing >>> Valid DropDown List Value
						}
						else
						{
							string tabName = "";
							string colSide = p.Left_Right == "L" ? "Left" : "Right";

							string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
							DataTable tabNameDt = getDataTable(tabNameSql);
							if (tabNameDt.hasRow())
							{
								tabName = tabNameDt.Rows[0]["TabName"].toString();
							}

							//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
							if (p.VisibleYN == "Y")
							{
								rv = $@"The value({p.FieldValue}) is not enlisted to the dropdown field {p.FieldCaption}({tabName} {colSide} side))";
							}
							else
							{
								rv = $@"The value({p.FieldValue}) is not enlisted to the dropdown field {p.FieldCaption}({tabName} {colSide} side)). And this field is hidden.";
							}
							return rv;
						}
					}
				}
				*/

				if (p.VisibleYN == "Y") //this condition added at 25-05-2023 by zaman
				{
					#region checking all fields value by system

					/*                    */

					if (!p.FieldValue.isNullOrEmpty())
					{

						if (p.FieldDataType.toUpper().In("CHAR", "VARCHAR", "VARCHAR2", "STRING", "TEXT"))
						{
							bool isValidText = p.FieldValue.isValidInputText();
							if (!isValidText)
							{
								rv = $@"Invalid Character in >> {p.FieldCaption}";
								return rv;
							}
						}


					}





					if (!p.FieldValue.isNullOrEmpty() && p.FieldValue.Contains("'"))
					{
						string tabName = "";
						string colSide = p.Left_Right == "L" ? "Left" : "Right";

						string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
						fMaster.AddConsoleLog($@"Query Executing as: ");
						fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
						DataTable tabNameDt = getDataTable(tabNameSql);
						fMaster.AddConsoleLog($@"Query execution successfull.");
						if (tabNameDt.hasRow())
						{
							tabName = tabNameDt.Rows[0]["TabName"].toString();
						}
						//bid09112021>>p.FieldValue = p.FieldValue.Replace("'", "''");
						//rv = $@"Single Quotation Marks is Prohibited. Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
						//return rv;
					}



					if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
					{
						try
						{
							if (p.FieldDateValue == DateTime.MinValue)
							{
								//rv = string.Format(@"Invalid value of {0}", p.FieldCaption);
								//return rv;

								//p.FieldDateValue = null;
							}
						}
						catch (Exception ex)
						{
							string tabName = "";
							string colSide = p.Left_Right == "L" ? "Left" : "Right";

							string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
							DataTable tabNameDt = getDataTable(tabNameSql);
							fMaster.AddConsoleLog($@"Query execution successfull.");
							if (tabNameDt.hasRow())
							{
								tabName = tabNameDt.Rows[0]["TabName"].toString();
							}
							string errorCaption = "";
							if (IslamicYN == "Y")
							{
								errorCaption = p.FieldCaption_Islamic;
							}
							else
							{
								errorCaption = p.FieldCaption;
							}

							rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
							return rv;
						}
					}


					if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
					{
						if (p.FieldValue.isValidNumber() && p.FieldValue.toInt32() >= 0)
						{

						}
						else
						{
							if (!p.Control_Type.isNullOrEmpty() && p.Control_Type == "NEG_NUM")
							{

							}
							else
							{
								string tabName = "";
								string colSide = p.Left_Right == "L" ? "Left" : "Right";

								string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
								DataTable tabNameDt = getDataTable(tabNameSql);
								fMaster.AddConsoleLog($@"Query execution successfull.");
								if (tabNameDt.hasRow())
								{
									tabName = tabNameDt.Rows[0]["TabName"].toString();
								}

								//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
								string errorCaption = "";
								if (IslamicYN == "Y")
								{
									errorCaption = p.FieldCaption_Islamic;
								}
								else
								{
									errorCaption = p.FieldCaption;
								}

								rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
								return rv;
							}

						}
					}


					if (p.CheckValueYN == "Y")
					{
						// will do later. This filed using for preventing local customization of those field which should not be changed by client.
					}


					if (p.NullYN == "N")//Means Mandatory
					{
						if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
						{
							if (p.FieldDateValue == DateTime.MinValue || p.FieldDateValue.ToString("dd-MMM-yyyy").isNullOrEmpty())
							{
								string tabName = "";
								string colSide = p.Left_Right == "L" ? "Left" : "Right";

								string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
								DataTable tabNameDt = getDataTable(tabNameSql);
								fMaster.AddConsoleLog($@"Query execution successfull.");
								if (tabNameDt.hasRow())
								{
									tabName = tabNameDt.Rows[0]["TabName"].toString();
								}

								//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
								string errorCaption = "";
								if (IslamicYN == "Y")
								{
									errorCaption = p.FieldCaption_Islamic;
								}
								else
								{
									errorCaption = p.FieldCaption;
								}

								rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
								return rv;
							}

						}
						else
						{
							var a = ParamValuesList.Where(r => r.RID == p.RID).ToList();
							if (a.Count > 0)
							{
								//if (p.FieldValue.isNullOrEmpty() || p.FieldValue.In("-1", "0"))//bid 14-05-2022
								if (p.FieldValue.isNullOrEmpty() || p.FieldValue.In("-1"))
								{
									string tabName = "";
									string colSide = p.Left_Right == "L" ? "Left" : "Right";

									string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
									fMaster.AddConsoleLog($@"Query Executing as: ");
									fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
									DataTable tabNameDt = getDataTable(tabNameSql);
									fMaster.AddConsoleLog($@"Query execution successfull.");
									if (tabNameDt.hasRow())
									{
										tabName = tabNameDt.Rows[0]["TabName"].toString();
									}

									//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
									string errorCaption = "";
									if (IslamicYN == "Y")
									{
										errorCaption = p.FieldCaption_Islamic;
									}
									else
									{
										errorCaption = p.FieldCaption;
									}

									rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
									return rv;
								}
							}
							else
							{
								if (p.FieldValue.toString().isNullOrEmpty())
								{
									string tabName = "";
									string colSide = p.Left_Right == "L" ? "Left" : "Right";

									string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
									fMaster.AddConsoleLog($@"Query Executing as: ");
									fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
									DataTable tabNameDt = getDataTable(tabNameSql);
									fMaster.AddConsoleLog($@"Query execution successfull.");
									if (tabNameDt.hasRow())
									{
										tabName = tabNameDt.Rows[0]["TabName"].toString();
									}

									//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
									string errorCaption = "";
									if (IslamicYN == "Y")
									{
										errorCaption = p.FieldCaption_Islamic;
									}
									else
									{
										errorCaption = p.FieldCaption;
									}

									rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
									return rv;
								}
							}

							if (!p.MinLength.isNullOrEmpty())
							{
								if (p.MinLength > 0)
								{
									if (p.FieldValue.toString().Length < p.MinLength)
									{
										string colSide = p.Left_Right == "L" ? "Left" : "Right";
										rv = $@"{p.FieldCaption} ({p.TabName} {colSide} side) value should be minimum {p.MinLength} charecters.";
										return rv;

									}
								}
							}

						}
					}
					else
					{
						if (p.FieldValue.toString().Length > 0)
						{
							if (!p.MinLength.isNullOrEmpty())
							{
								if (p.MinLength > 0)
								{
									if (p.FieldValue.toString().Length < p.MinLength)
									{
										string colSide = p.Left_Right == "L" ? "Left" : "Right";
										rv = $@"{p.FieldCaption} ({p.TabName} {colSide} side) value should be minimum {p.MinLength} charecters.";
										return rv;

									}
								}
							}
						}
					}


					if (p.UniqueYN == "Y")
					{
						if (!p.FieldValue.isNullOrEmpty())
						{
							string sql = "";
							int count = 0;

							try
							{
								string tableName = fMaster.TblName;
								string checkSQL = "";
								checkSQL = string.Format(@"select count(*) from {0} where {1} = '{2}'", tableName,
									p.ColName, p.FieldValue);


								//apiUrl = GetApiUrl();
								//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
								//SpExecute_Entity pObj = new SpExecute_Entity(); 
								//pObj.sp_name = checkSQL;

								//count = apiUrl.PostAsync<int>(pObj);
								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{checkSQL.DoEncrypt_Log()}'");
								count = getScalerValue(checkSQL, fMaster.app_db_name).toInt32();
								fMaster.AddConsoleLog($@"Query execution successfull.");

							}
							catch (Exception ex)
							{
								string checkSQL = "";
								try
								{
									string colName = p.ColName.toUpper();
									if (colName.ToCharArray()[0] == 'V')
									{
										if (colName.ToCharArray()[1] == '_')
										{
											colName = colName.Replace("V_", "");
										}
										else
										{
											colName = colName.Replace("V", "");
										}
									}
									string tableName = fMaster.TblName;

									checkSQL = string.Format(@"select count(*) from {0} where {1} = '{2}'", tableName,
										colName, p.FieldValue);


									//apiUrl = GetApiUrl();
									//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
									//SpExecute_Entity pObj = new SpExecute_Entity(); 
									//pObj.sp_name = checkSQL;

									//count = apiUrl.PostAsync<int>(pObj);
									fMaster.AddConsoleLog($@"Query Executing as: ");
									fMaster.AddConsoleLog($@"'{checkSQL.DoEncrypt_Log()}'");
									count = getScalerValue(checkSQL, fMaster.app_db_name).toInt32();
									fMaster.AddConsoleLog($@"Query execution successfull.");

								}
								catch (Exception exx)
								{
									QueryExecution.InsertError2DB(checkSQL, ex.Message, $"DMC Service ValidUserInput_console Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
									fMaster.AddConsoleLog($@"ValidUserInput_console error : {exx.Message}.");
									rv = exx.Message;
									return rv;

								}

							}






							if (Edit_RID.isNullOrEmpty())
							{
								if (count > 0)
								{
									string tabName = "";
									string colSide = p.Left_Right == "L" ? "Left" : "Right";

									string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
									fMaster.AddConsoleLog($@"Query Executing as: ");
									fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
									DataTable tabNameDt = getDataTable(tabNameSql);
									fMaster.AddConsoleLog($@"Query execution successfull.");
									if (tabNameDt.hasRow())
									{
										tabName = tabNameDt.Rows[0]["TabName"].toString();
									}

									rv = $@"Duplicate value of {p.FieldCaption} is not allowed. ({tabName} {colSide} side)";
									//rv = string.Format(@"Duplicate value of {0} is not allowed.", p.FieldCaption);
									return rv;
								}

							}
							else
							{
								if (count == 0)
								{
									rv = string.Format(@"No Record found for update.", p.FieldCaption);
									return rv;
								}
								if (count > 1)
								{
									//rv = string.Format(@"multiple update is not possible.", p.FieldCaption);
									rv = $@"multiple update for the field({p.FieldCaption}) is not possible.";
									return rv;
								}

							}

						}
					}


					#endregion
				}


			}



			#region Validate By SP

			string Csql = string.Format(
				@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'VALIDATE'", FormID);

			//DataTable dt = db.GetDataTable(Csql);

			/*
            apiUrl = GetTableUrl(Csql);
            DataTable dt = Get<DataTable>(apiUrl);
            */

			//apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
			//SpExecute_Entity pObj3 = new SpExecute_Entity();
			//pObj3.sp_name = Csql;
			//DataTable dt = apiUrl.PostAsync<DataTable>(pObj3);

			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{Csql.DoEncrypt_Log()}'");
			DataTable dt = getDataTable(Csql);
			fMaster.AddConsoleLog($@"Query execution successfull.");


			if (dt.hasRow())
			{
				fMaster.AddConsoleLog("Start validating user input by SP");

				string sp_Name = dt.Rows[0]["sp_name"].toString();

				string values = getSPValues(fMaster, fParameters, sp_Name, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");
				Csql = string.Format(@"exec {0} {1}", sp_Name, values);

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(Csql.DoEncrypt_Log());


				//apiUrl = GetApiUrl();
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj4 = new SpExecute_Entity();
				//pObj4.sp_name = Csql;
				//DataTable rvDT = apiUrl.PostAsync<DataTable>(pObj4);

				DataTable rvDT = getDataTable_Ext(Csql, fMaster);

				fMaster.AddConsoleLog("Query execute Successfully");


				string vCode = "";
				string vMsg = "";
				if (rvDT != null && rvDT.Rows.Count > 0)
				{
					vCode = rvDT.Rows[0]["vCode"].toString();
					vMsg = rvDT.Rows[0]["vMsg"].toString();
				}

				if (vCode == "1")
				{
					//rv = string.Format(@"{0}", vMsg);
				}
				else
				{
					rv = string.Format(@"{0}", vMsg);
					return rv;

				}

			}

			#endregion


			fMaster.AddConsoleLog("Ending DMC Default Validation");

			return rv;
		}

		public string ValidUserInput(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string operationName, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute ValidUserInput Operation From DMC Service");
			string rv = "OK";
			string apiUrl = "";

			if (string.IsNullOrWhiteSpace(FormID))
			{
				rv = "Invalid Form ID";
				return rv;
			}

			string IslamicYN = "IslamicYN".getSettingsValue();

			#region checking SP parameters and Form Fields


			if (operationName.isNullOrEmpty())
			{
				rv = $@"Invalid Operation.";
				return rv;
			}

			if (operationName.NotIn("SAVE", "UPDATE", "DELETE", "INLINE"))
			{
				rv = $@"Invalid Operation. The Operation({operationName}) is not registerd.";
				return rv;
			}

			string Tsql = $@"SELECT * FROM wv_FormOperation WHERE FormID = '{fMaster.FormID}' AND FormOperation = '{operationName}'";
			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{Tsql.DoEncrypt_Log()}'");
			DataTable FormOperationDT = getDataTable(Tsql);
			fMaster.AddConsoleLog($@"Query execution successfull.");
			string spName = "";
			if (FormOperationDT.hasRow())
			{
				spName = FormOperationDT.Rows[0]["sp_name"].toString();
				if (spName.isNullOrEmpty())
				{
					rv = $@"Invalid SP Name({spName}).";
					return rv;
				}
			}

			Tsql = string.Format(@"SELECT OBJECT_NAME,ARGUMENT_NAME,DATA_TYPE,POSITION,IN_OUT FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{0}' ORDER BY POSITION ", spName.toUpper());
			//apiUrl = GetTableUrl_Ext(Tsql);
			//DataTable spInfoDT = apiUrl.Get<DataTable>();

			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{Tsql.DoEncrypt_Log()}'");
			DataTable spInfoDT = getDataTable_Ext(Tsql, fMaster);
			fMaster.AddConsoleLog($@"Query execution successfull.");

			//apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, mSession.CurrentUser.user_code);
			//DataTable FormParameterDT = Get<DataTable>(apiUrl);
			DataTable FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);

			List<FormFields> allFields = new List<FormFields>();
			allFields = FormParameterDT.ToConvetList<FormFields>();

			bool isOK = true;
			if (spInfoDT.hasRow())
			{
				foreach (DataRow dr in spInfoDT.Rows)
				{
					string pValue = "";
					string pName = dr["ARGUMENT_NAME"].toString();
					string colName = pName.Replace("@", "");
					string In_Out = dr["IN_OUT"].toString();

					if (colName.toUpper().In("CHARGEVOUCHERINFO", "MARGINVOUCHERINFO", "VOUCHERDATA", "SCREENING_REF_IDS", "V_CHARGEVOUCHERINFO", "V_MARGINVOUCHERINFO", "V_VOUCHERDATA", "V_SCREENING_REF_IDS"))
					{
						continue;
					}

					if (colName.Contains("DMC_TXTCONTENT_"))
					{
						continue;
					}


					//FormFields p = allFields.Where(r =>
					//    r.ColName.toUpper() == colName.toUpper() ||
					//    r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();

					FormFields p = allFields.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();


					if (p == null)
					{
						isOK = false;
						rv = $@"SP has a parameter named ({colName}) but not found in field list.";
						break;
					}
				}
			}

			if (!isOK)
			{
				return rv;
			}

			#endregion











			foreach (var p in fParameters.Where(r => r.VisibleYN == "Y").ToList())
			{
				if (!p.FieldValue.isNullOrEmpty() && p.FieldValue.Contains("'"))
				{
					string tabName = "";
					string colSide = p.Left_Right == "L" ? "Left" : "Right";

					string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
					DataTable tabNameDt = getDataTable(tabNameSql);
					fMaster.AddConsoleLog($@"Query execution successfull.");
					if (tabNameDt.hasRow())
					{
						tabName = tabNameDt.Rows[0]["TabName"].toString();
					}

					//bid09112021>>p.FieldValue = p.FieldValue.Replace("'", "''");

					//rv = $@"Single Quotation Marks is Prohibited. Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
					//return rv;
				}



				if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
				{
					try
					{
						if (p.FieldDateValue == DateTime.MinValue)
						{
							//rv = string.Format(@"Invalid value of {0}", p.FieldCaption);
							//return rv;

							//p.FieldDateValue = null;
						}
					}
					catch (Exception ex)
					{
						string tabName = "";
						string colSide = p.Left_Right == "L" ? "Left" : "Right";

						string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
						fMaster.AddConsoleLog($@"Query Executing as: ");
						fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
						DataTable tabNameDt = getDataTable(tabNameSql);
						fMaster.AddConsoleLog($@"Query execution successfull.");
						if (tabNameDt.hasRow())
						{
							tabName = tabNameDt.Rows[0]["TabName"].toString();
						}

						//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
						string errorCaption = "";
						if (IslamicYN == "Y")
						{
							errorCaption = p.FieldCaption_Islamic;
						}
						else
						{
							errorCaption = p.FieldCaption;
						}

						rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
						return rv;
					}
				}


				if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
				{
					if (p.FieldValue.isValidNumber() && p.FieldValue.toInt32() >= 0)
					{

					}
					else
					{
						string tabName = "";
						string colSide = p.Left_Right == "L" ? "Left" : "Right";

						string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
						fMaster.AddConsoleLog($@"Query Executing as: ");
						fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
						DataTable tabNameDt = getDataTable(tabNameSql);
						fMaster.AddConsoleLog($@"Query execution successfull.");
						if (tabNameDt.hasRow())
						{
							tabName = tabNameDt.Rows[0]["TabName"].toString();
						}

						//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
						string errorCaption = "";
						if (IslamicYN == "Y")
						{
							errorCaption = p.FieldCaption_Islamic;
						}
						else
						{
							errorCaption = p.FieldCaption;
						}

						rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
						return rv;
					}
				}


				if (p.CheckValueYN == "Y")
				{
					// will do later. This filed using for preventing local customization of those field which should not be changed by client.
				}


				if (p.NullYN == "N")//Means Mandatory
				{
					if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
					{
						if (p.FieldDateValue == DateTime.MinValue || p.FieldDateValue.ToString("dd-MMM-yyyy").isNullOrEmpty())
						{
							string tabName = "";
							string colSide = p.Left_Right == "L" ? "Left" : "Right";

							string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
							DataTable tabNameDt = getDataTable(tabNameSql);
							fMaster.AddConsoleLog($@"Query execution successfull.");
							if (tabNameDt.hasRow())
							{
								tabName = tabNameDt.Rows[0]["TabName"].toString();
							}

							//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
							string errorCaption = "";
							if (IslamicYN == "Y")
							{
								errorCaption = p.FieldCaption_Islamic;
							}
							else
							{
								errorCaption = p.FieldCaption;
							}

							rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
							return rv;
						}

					}
					else
					{
						var a = ParamValuesList.Where(r => r.RID == p.RID).ToList();
						if (a.Count > 0)
						{
							//if (p.FieldValue.isNullOrEmpty() || p.FieldValue.In("-1", "0"))//bid 14-05-2022
							if (p.FieldValue.isNullOrEmpty() || p.FieldValue.In("-1"))
							{
								string tabName = "";
								string colSide = p.Left_Right == "L" ? "Left" : "Right";

								string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
								DataTable tabNameDt = getDataTable(tabNameSql);
								fMaster.AddConsoleLog($@"Query execution successfull.");
								if (tabNameDt.hasRow())
								{
									tabName = tabNameDt.Rows[0]["TabName"].toString();
								}

								//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
								string errorCaption = "";
								if (IslamicYN == "Y")
								{
									errorCaption = p.FieldCaption_Islamic;
								}
								else
								{
									errorCaption = p.FieldCaption;
								}

								rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
								return rv;
							}
						}
						else
						{
							if (p.FieldValue.toString().isNullOrEmpty())
							{
								string tabName = "";
								string colSide = p.Left_Right == "L" ? "Left" : "Right";

								string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
								DataTable tabNameDt = getDataTable(tabNameSql);
								fMaster.AddConsoleLog($@"Query execution successfull.");
								if (tabNameDt.hasRow())
								{
									tabName = tabNameDt.Rows[0]["TabName"].toString();
								}

								//rv = $@"Invalid value of {p.FieldCaption} ({tabName} {colSide} side)";
								string errorCaption = "";
								if (IslamicYN == "Y")
								{
									errorCaption = p.FieldCaption_Islamic;
								}
								else
								{
									errorCaption = p.FieldCaption;
								}

								rv = $@"Invalid value of {errorCaption} ({tabName} {colSide} side)";
								return rv;
							}
						}

						if (!p.MinLength.isNullOrEmpty())
						{
							if (p.MinLength > 0)
							{
								if (p.FieldValue.toString().Length < p.MinLength)
								{
									string colSide = p.Left_Right == "L" ? "Left" : "Right";
									rv = $@"{p.FieldCaption} ({p.TabName} {colSide} side) value should be minimum {p.MinLength} charecters.";
									return rv;

								}
							}
						}

					}
				}
				else
				{
					if (p.FieldValue.toString().Length > 0)
					{
						if (!p.MinLength.isNullOrEmpty())
						{
							if (p.MinLength > 0)
							{
								if (p.FieldValue.toString().Length < p.MinLength)
								{
									string colSide = p.Left_Right == "L" ? "Left" : "Right";
									rv = $@"{p.FieldCaption} ({p.TabName} {colSide} side) value should be minimum {p.MinLength} charecters.";
									return rv;

								}
							}
						}
					}
				}


				if (p.UniqueYN == "Y")
				{
					if (!p.FieldValue.isNullOrEmpty())
					{
						string sql = "";
						int count = 0;

						try
						{
							string tableName = fMaster.TblName;
							string checkSQL = "";
							checkSQL = string.Format(@"select count(*) from {0} where {1} = '{2}'", tableName,
								p.ColName, p.FieldValue);


							//apiUrl = GetApiUrl();
							//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
							//SpExecute_Entity pObj = new SpExecute_Entity(); 
							//pObj.sp_name = checkSQL;

							//count = apiUrl.PostAsync<int>(pObj);

							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{checkSQL.DoEncrypt_Log()}'");
							count = getScalerValue(checkSQL, fMaster.app_db_name).toInt32();
							fMaster.AddConsoleLog($@"Query execution successfull.");
						}
						catch (Exception ex)
						{
							try
							{
								string colName = p.ColName.toUpper();
								if (colName.ToCharArray()[0] == 'V')
								{
									if (colName.ToCharArray()[1] == '_')
									{
										colName = colName.Replace("V_", "");
									}
									else
									{
										colName = colName.Replace("V", "");
									}
								}
								string tableName = fMaster.TblName;
								string checkSQL = "";
								checkSQL = string.Format(@"select count(*) from {0} where {1} = '{2}'", tableName,
									colName, p.FieldValue);


								//apiUrl = GetApiUrl();
								//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
								//SpExecute_Entity pObj = new SpExecute_Entity(); 
								//pObj.sp_name = checkSQL;

								//count = apiUrl.PostAsync<int>(pObj);

								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{checkSQL.DoEncrypt_Log()}'");
								count = getScalerValue(checkSQL, fMaster.app_db_name).toInt32();
								fMaster.AddConsoleLog($@"Query execution successfull.");

							}
							catch (Exception exx)
							{
								QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getRefIDs Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
								rv = exx.Message;
								fMaster.AddConsoleLog($@"Execution With Error: {exx.Message}.");
								return rv;

							}

						}






						if (Edit_RID.isNullOrEmpty())
						{
							if (count > 0)
							{
								string tabName = "";
								string colSide = p.Left_Right == "L" ? "Left" : "Right";

								string tabNameSql = $@"SELECT TabName FROM FormTabs WHERE TabID = {p.TabID}";
								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{tabNameSql.DoEncrypt_Log()}'");
								DataTable tabNameDt = getDataTable(tabNameSql);
								fMaster.AddConsoleLog($@"Query execution successfull.");
								if (tabNameDt.hasRow())
								{
									tabName = tabNameDt.Rows[0]["TabName"].toString();
								}

								rv = $@"Duplicate value of {p.FieldCaption} is not allowed. ({tabName} {colSide} side)";
								//rv = string.Format(@"Duplicate value of {0} is not allowed.", p.FieldCaption);
								return rv;
							}

						}
						else
						{
							if (count == 0)
							{
								rv = string.Format(@"No Record found for update.", p.FieldCaption);
								return rv;
							}
							if (count > 1)
							{
								//rv = string.Format(@"multiple update is not possible.", p.FieldCaption);
								rv = $@"multiple update for the field({p.FieldCaption}) is not possible.";
								return rv;
							}

						}

					}
				}


			}



			#region Validate By SP

			string Csql = string.Format(
				@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'VALIDATE'", FormID);

			//DataTable dt = db.GetDataTable(Csql);

			/*
            apiUrl = GetTableUrl(Csql);
            DataTable dt = Get<DataTable>(apiUrl);
            */

			//apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
			//SpExecute_Entity pObj3 = new SpExecute_Entity();
			//pObj3.sp_name = Csql;
			//DataTable dt = apiUrl.PostAsync<DataTable>(pObj3);
			fMaster.AddConsoleLog($@"Query Executing as: ");
			fMaster.AddConsoleLog($@"'{Csql.DoEncrypt_Log()}'");
			DataTable dt = getDataTable(Csql);
			fMaster.AddConsoleLog($@"Query execution successfull.");


			if (dt.hasRow())
			{
				string sp_Name = dt.Rows[0]["sp_name"].toString();

				string values = getSPValues(fMaster, fParameters, sp_Name, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");
				Csql = string.Format(@"exec {0} {1}", sp_Name, values);

				//DataTable rvDT = db.GetDataTable(Csql);

				/*
                apiUrl = GetTableUrl_Ext(Csql);
                DataTable rvDT = apiUrl.Get<DataTable>();
                */

				//apiUrl = GetApiUrl();
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj4 = new SpExecute_Entity();
				//pObj4.sp_name = Csql;
				//DataTable rvDT = apiUrl.PostAsync<DataTable>(pObj4);
				fMaster.AddConsoleLog($@"Query Executing as: ");
				fMaster.AddConsoleLog($@"'{Csql.DoEncrypt_Log()}'");
				DataTable rvDT = getDataTable_Ext(Csql, fMaster);
				fMaster.AddConsoleLog($@"Query execution successfull.");


				string vCode = "";
				string vMsg = "";
				if (rvDT != null && rvDT.Rows.Count > 0)
				{
					vCode = rvDT.Rows[0]["vCode"].toString();
					vMsg = rvDT.Rows[0]["vMsg"].toString();
				}

				if (vCode == "1")
				{
					//rv = string.Format(@"{0}", vMsg);
				}
				else
				{
					rv = string.Format(@"{0}", vMsg);
					return rv;

				}

			}

			#endregion



			fMaster.AddConsoleLog($@"Successfully Execute ValidUserInput Operation From DMC Service");
			return rv;
		}

		//private Dictionary<string, object> getSPValues_Dic(FormMaster fMaster, List<FormFields> fParameters, string sp_Name)
		//{
		//    Dictionary<string, object> rvDic = new Dictionary<string, object>();
		//    string rv = "";
		//    string apiUrl = "";

		//    string sql = string.Format(@"SELECT OBJECT_NAME,ARGUMENT_NAME,DATA_TYPE,POSITION,IN_OUT FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{0}' ORDER BY POSITION ", sp_Name.toUpper());

		//    /*
		//    apiUrl = GetTableUrl_Ext(sql);
		//    DataTable spInfoDT = apiUrl.Get<DataTable>();
		//    */

		//    //apiUrl = GetApiUrl();
		//    ////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
		//    //apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
		//    //SpExecute_Entity pObj4 = new SpExecute_Entity();
		//    //pObj4.sp_name = sql;
		//    //DataTable spInfoDT = apiUrl.PostAsync<DataTable>(pObj4);

		//    DataTable spInfoDT = getDataTable(sql);




		//    if (spInfoDT.hasRow())
		//    {
		//        foreach (DataRow dr in spInfoDT.Rows)
		//        {
		//            string pValue = "";
		//            string pName = dr["ARGUMENT_NAME"].toString();
		//            string colName = pName.Replace("@", "");

		//            FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || r.ColName.toUpper() == ("I" + colName).toUpper()).FirstOrDefault();


		//            if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
		//            {
		//                if (p.FieldDateValue == DateTime.MinValue)
		//                {
		//                    pValue = "NULL";
		//                }
		//                else
		//                {
		//                    pValue = string.Format(@"'{0}'", p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy"));
		//                }
		//            }
		//            else if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
		//            {
		//                if (p.FieldValue.isNullOrEmpty())
		//                {
		//                    pValue = "NULL";
		//                }
		//                else
		//                {
		//                    pValue = string.Format(@"{0}", p.FieldValue.toInt64().toString());
		//                }
		//            }
		//            else
		//            {
		//                if (p.FieldValue.isNullOrEmpty())
		//                {
		//                    pValue = "NULL";
		//                }
		//                else
		//                {
		//                    pValue = string.Format(@"'{0}'", p.FieldValue);
		//                }
		//            }

		//            if (rv.isNullOrEmpty())
		//            {
		//                rv = pValue;
		//            }
		//            else
		//            {
		//                rv = string.Format(@"{0},{1}", rv, pValue);
		//            }


		//            string dicParamKey = "";

		//            if (pName.ToCharArray()[0] == 'I' && pName.ToCharArray()[1] == 'V' && pName.ToCharArray()[2] == '_')
		//            {
		//                dicParamKey = pName.Replace("IV_", "@");
		//            }
		//            else if (pName.ToCharArray()[0] == 'V' && pName.ToCharArray()[1] == '_')
		//            {
		//                dicParamKey = pName.Replace("V_", "@");
		//            }
		//            else
		//            {
		//                dicParamKey = pName;
		//            }

		//            rvDic.Add(dicParamKey, rv);

		//        }
		//    }

		//    return rvDic;
		//}

		public List<string> getTabList(FormMaster fMaster, List<FormFields> fParameters)
		{
			fMaster.AddConsoleLog($@"Starting Execute getTabList Operation From DMC Service");
			string selectedTab = "";

			List<string> TabList = new List<string>();
			try
			{
				foreach (FormFields f in fParameters.OrderBy(r => r.TabID).Where(r => r.VisibleYN == "Y").ToList())
				{
					if (!TabList.Contains(f.TabName))
					{
						if (f.TabName.isNullOrEmpty())
						{
							TabList.Add("Tab Name Not Define");
							if (selectedTab.isNullOrEmpty())
							{
								selectedTab = "Tab Name Not Define";
							}
						}
						else
						{
							TabList.Add(f.TabName);
							if (selectedTab.isNullOrEmpty())
							{
								selectedTab = f.TabName;
							}
						}
					}

					if (!fMaster.TabList.Any(r => r.TabID == f.TabID))
					{
						FormTabs_Entity tab = new FormTabs_Entity();
						tab.TabID = f.TabID;
						tab.TabName = f.TabName;
						tab.tab_col_no = f.tab_col_no.isNullOrEmpty() ? fMaster.NumberOfColumns.toString() : f.tab_col_no;

						fMaster.TabList.Add(tab);
					}
				}


			}
			catch (Exception ex)
			{
				fMaster.AddConsoleLog($@"getTabList Error: {ex.Message}.");
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getTabList Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				TabList = new List<string>();
			}

			fMaster.AddConsoleLog($@"Successfully Execute getTabList Operation From DMC Service");
			return TabList;

		}




		#endregion UI Generation

		public string getSPValues(FormMaster fMaster, List<FormFields> fParameters, string sp_Name, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, string Ext_Value_List)
		{
			fMaster.AddConsoleLog($@"Start preparing SP Values");
			string rv = "";
			string apiUrl = "";

			string ref_id = "";
			string ActionType = "";

			if (!Ext_Value_List.isNullOrEmpty())
			{
				string[] a_array = Ext_Value_List.Split("~");
				if (a_array.Length > 1)
				{
					ActionType = a_array[0].toString();
					ref_id = a_array[1].toString();
				}
			}


			string sql = string.Format(@"SELECT OBJECT_NAME,ARGUMENT_NAME,DATA_TYPE,POSITION,IN_OUT FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{0}' ORDER BY POSITION ", sp_Name.toUpper());
			fMaster.AddConsoleLog($@"Executing Query as ");
			fMaster.AddConsoleLog(sql.DoEncrypt_Log());




			//apiUrl = GetTableUrl_Ext(sql);
			//DataTable spInfoDT = apiUrl.Get<DataTable>();

			DataTable spInfoDT = getDataTable_Ext(sql, fMaster);

			fMaster.AddConsoleLog($@"Query executed Successfully. ");


			//apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, mSession.CurrentUser.user_code);
			//DataTable FormParameterDT = Get<DataTable>(apiUrl);

			fMaster.AddConsoleLog($@"getting all fields 4 input ");

			/*
            DataTable FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);
            List<FormFields> ffList = new List<FormFields>();
            ffList = FormParameterDT.ToConvetList<FormFields>();
            */

			List<FormFields> ffList = new List<FormFields>();
			ffList = fParameters.DeepCopy();

			fMaster.AddConsoleLog($@"starting loop for setting default values and session values for allFields4inpu ");

			string allScreeningRefID = getRefIDs(fMaster, fParameters);

			foreach (FormFields p in ffList)
			{
				FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();

				if (a != null && !a.FieldValue.isNullOrEmpty())
				{
					//bid09112021>>a.FieldValue = a.FieldValue.Replace("'", "");

					if (!p.SessionValueToken.toString().isNullOrEmpty())
					{
						if (a.VisibleYN == "N")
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
						else
						{
							if (a.enableYN == "N")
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
							else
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
					else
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

				else if (!p.SessionValueToken.toString().isNullOrEmpty())
				{
					/* commented by zaman at 03-05-2023
                    string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
                    if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
                    {
                        p.FieldDateValue = value.toDateTime().ToLocalTime();
                    }
                    else
                    {
                        p.FieldValue = value;
                    }
                    */

					string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
					if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
					{
						if (p.FieldDateValue == null || p.FieldDateValue == DateTime.MinValue)
						{
							p.FieldDateValue = value.toDateTime().ToLocalTime();
						}
					}
					else
					{
						if (p.FieldValue.isNullOrEmpty())
						{
							p.FieldValue = value;
						}
					}




				}
				// Added by zaman at 26-01-2021
				else if (!p.DefaultValues.isNullOrEmpty())
				{
					if (!p.DefaultValues.isNullOrEmpty() && p.DefaultValues.toUpper() == "TSYSDATE")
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
						else if (colName.toUpper() == "SCREENING_REF_IDS" || colName.toUpper() == "V_SCREENING_REF_IDS")
						{
							//pValue = allScreeningRefID;//commented at 19-02-2024 by Zaman
							pValue = $@"'{allScreeningRefID.Replace(",", "^")}'";
						}
						else if (colName.toUpper() == "AUTHORIZEKEY" || colName.toUpper() == "V_AUTHORIZEKEY")
						{
							pValue = $"'{ChargeVoucherInfo}'";
						}
						else//if sp parameter is not for voucher related
						{
							if (In_Out == "IN")
							{

								//FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();
								//FormFields p = ffList.Where(r =>
								//    r.ColName.toUpper() == colName.toUpper() ||
								//    r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();

								FormFields p = ffList.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();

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
					else
					{
						if (colName.toUpper() == "CHARGEVOUCHERINFO" || colName.toUpper() == "V_CHARGEVOUCHERINFO")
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
						else if (colName.toUpper() == "SCREENING_REF_IDS" || colName.toUpper() == "V_SCREENING_REF_IDS")
						{
							//pValue = allScreeningRefID;//commented at 19-02-2024 by Zaman
							pValue = $@"'{allScreeningRefID.Replace(",", "^")}'";
						}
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
								FormFields p = ffList.Where(r => r.RID == rid_of_sp).FirstOrDefault();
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

								FormFields p = ffList.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();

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
									else if (p.FieldDataType.toUpper()
										.In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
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
					}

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

		public string getRefIDs(FormMaster fMaster, List<FormFields> fParameters)
		{
			string rv = "";

			try
			{
				//SELECT * FROM dbo.fn_InnerSplitString('1~a#2~b','#','~')
				foreach (FormFields f in fParameters)
				{
					if (!f.screening.RefId.isNullOrEmpty() && f.screening.RefId > 0)
					{
						if (rv.isNullOrEmpty())
						{
							rv = $@"{f.RID}~{f.screening.RefId}";
						}
						else
						{
							rv = $@"{rv}#{f.RID}~{f.screening.RefId}";
						}
					}
				}
			}
			catch (Exception ex)
			{
				fMaster.AddConsoleLog($@"getRefIDs Error: {ex.Message}.");
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getRefIDs Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				rv = "";
			}

			return rv;
		}



		#region Save


		public string doSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo,
			string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute doSave Operation From DMC Service");
			string rv = "";
			string AlertYN = "";

			string form_opration_name = Edit_RID.isNullOrEmpty() ? "SAVE" : "UPDATE";
			List<FormFields> ChengesList = fParameters.Where(r => r.FieldValue != r.old_value).ToList().DeepCopy();

			try
			{
				if (fMaster.NumberOfColumns == 0)
				{
					DMC_All_Class objInput = new DMC_All_Class();
					objInput.FormID = FormID;
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.Edit_RID = Edit_RID;
					objInput.ChargeVoucherInfo = ChargeVoucherInfo;
					objInput.MarginVoucherInfo = MarginVoucherInfo;
					objInput.paramValuesList = ParamValuesList;
					objInput.CommonVoucherInfo = CommonVoucherInfo;
					objInput.mSession = mSession;
					//objInput.OperationName = "SAVE";
					objInput.OperationName = form_opration_name;

					DMC_All_Class apiResponseObj = GetApiResponse_SAVE(objInput);


					/*
                    foreach (FormFields f in fParameters)
                    {
                        f.FieldValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldValue;
                        f.FieldDateValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldDateValue;
                        f.enableYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).enableYN;
                        f.VisibleYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).VisibleYN;
                    }

                    fMaster.lc_type_code = apiResponseObj.fMaster.lc_type_code;
                    fMaster.charge_voucher_opType = apiResponseObj.fMaster.charge_voucher_opType;
                    fMaster.margin_voucher_opType = apiResponseObj.fMaster.margin_voucher_opType;
                    fMaster.Save_Btn_VisibleYN = apiResponseObj.fMaster.Save_Btn_VisibleYN;
                    fMaster.Update_Btn_VisibleYN = apiResponseObj.fMaster.Update_Btn_VisibleYN;
                    fMaster.Delete_Btn_VisibleYN = apiResponseObj.fMaster.Delete_Btn_VisibleYN;
					fMaster.FormViewBag = apiResponseObj.fMaster.FormViewBag;
                    */

					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);

						fParametersSource.CopyPropertiesTo(f);

					}
					apiResponseObj.fMaster.CopyPropertiesTo(fMaster);




					rv = apiResponseObj.RetrunMessageAfterSAVEOperation;

				}
				else
				{
					#region validation
					if (fMaster.Validation_Func_Name.isNullOrEmpty())
					{
						fMaster.AddConsoleLog("This Form Does not has custome validation function.");
						rv = ValidUserInput_console(FormID, fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, form_opration_name, ParamValuesList, CommonVoucherInfo, mSession);
						fMaster.AddConsoleLog($@"User input validation ends with result >> {rv}");
					}
					else
					{
						/* bid 07-03-2022 privious working code Live commented for testing of full dynamic methords calling...
                        fMaster.AddConsoleLog("This Form has custome validation function.");

                        var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                        var assembly = Assembly.Load(assemblyName);
                        var type = assembly.GetType(fMaster.Logic_Class);
                        object instance = Activator.CreateInstance(type);
                        MethodInfo method = type.GetMethod(fMaster.Validation_Func_Name);
                        rv = (string)method.Invoke(instance, new object[] { FormID, fMaster, fParameters, Edit_RID, mSession });

                        fMaster.AddConsoleLog($@"User input validation(custome validation) ends with result >> {rv}");
                        */

						/*
						string dllPath = Path.GetFullPath(fMaster.DLL_Path);

						if (System.IO.File.Exists(dllPath))
						{
							Assembly dll = Assembly.LoadFrom(dllPath);
							Type classType = dll.GetType(fMaster.Logic_Class);
							if (classType != null)
							{
								var classInst = Activator.CreateInstance(classType);
								var dMethod = classType.GetMethod(fMaster.Validation_Func_Name);

								if (dMethod != null)
								{
									//public string DoValidate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)


									var a = dMethod.GetParameters();
									object[] param = new object[a.Length];

									param[0] = FormID;
									param[1] = fMaster;
									param[2] = fParameters;
									param[3] = Edit_RID;
									param[4] = mSession;

									var res = dMethod.Invoke(classInst, param);

									rv = res.toString();
									if (rv == "1")
									{
										rv = "OK";
									}
								}
							}
						}

						*/


						string DBdllPath = fMaster.DLL_Path;
						string className = fMaster.Logic_Class;
						string methodName = fMaster.Validation_Func_Name;

						DMC_All_Class API_res = new DMC_All_Class();
						//string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession
						DMC_All_Class objInput = new DMC_All_Class();
						objInput.FormID = FormID;
						//objInput.Fields = field;
						//objInput.gridCell = gridCell;
						objInput.fMaster = fMaster;
						objInput.Fields_List = fParameters;
						objInput.Edit_RID = Edit_RID;
						//objInput.paramValuesList = paramValuesList;
						//objInput.vCode = vCode;
						//objInput.vMsg = vMsg;
						objInput.mSession = mSession;//doValidate
						objInput.OperationName = "DO_VALIDATE";
						objInput.Logic_Class = className;
						objInput.Function_Name = methodName;
						objInput.DLL_Path = DBdllPath;

						API_res = GetApiResponse_General(objInput, "DoOtherEvent");

						rv = API_res.RetrunMessageAfterSAVEOperation;

						if (rv == "1")
						{
							rv = "OK";
						}


					}
					#endregion validation


					if (rv == "OK")
					{
						fMaster.AddConsoleLog($@"User input validation successfull");

						if (!Edit_RID.isNullOrEmpty())
						{
							//for Update 

							#region Execute Local Job before Update

							string vsql = $@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'VALIDATE_UPDATE'";
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{vsql.DoEncrypt_Log()}'");
							DataTable vdt = getDataTable_Ext(vsql, DMC_DB);
							fMaster.AddConsoleLog($@"Execute With Successfull.");
							if (vdt.hasRow())
							{
								foreach (DataRow dr in vdt.Rows)
								{
									string vCode_job = "0";
									string vMsg_job = "";

									string Job_spName = dr["sp_name"].toString();
									string Job_id = dr["job_id"].toString();

									string values = getSPValues(fMaster, fParameters, Job_spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ""); //Its also working
									vsql = string.Format(@"exec {0} {1}", Job_spName, values);

									DataTable dt_job_out = new DataTable();
									dt_job_out = getDataTable_Ext(vsql, fMaster);

									if (dt_job_out.hasRow())
									{
										vCode_job = dt_job_out.Rows[0]["vCode"].toString();
										vMsg_job = dt_job_out.Rows[0]["vMsg"].toString();

										if (vCode_job != "1")
										{
											rv = $@"{vCode_job}~Validation failed. Job({Job_id}) retrun error as >>{vMsg_job}";
											return rv;
										}
									}
									else
									{
										rv = $@"0~Validation failed. Job({Job_id}) does not return anything.";
									}
								}
							}


							#endregion


							//If not Subroutine then as previous
							fMaster.AddConsoleLog($@"Update Operation Activated.");

							if (fMaster.Update_Func_Name.isNullOrEmpty())
							{
								fMaster.AddConsoleLog($@"Starting DMC Default Update Operation.");

								rv = DoUpdate_console(fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ParamValuesList);

								fMaster.AddConsoleLog($@"Ending DMC Default Update Operation with result as >> {rv}");
							}
							else
							{

								//Update by FrontEnd logic

								/* commented at 17-10-2022 for seprating UI and Database. DB will only access by API

                                fMaster.AddConsoleLog($@"Starting Custome Update Operation.");

                                AssemblyName assemblyName = new AssemblyName();

                                if (File.Exists(fMaster.DLL_Path))
                                {
                                    assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                                }
                                else
                                {
                                    Assembly currentAssem = Assembly.GetExecutingAssembly();
                                    string currntPath = currentAssem.Location;
                                    string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
                                    var path = Path.Combine(dllPath, fMaster.DLL_Path);
                                    assemblyName = AssemblyLoadContext.GetAssemblyName(path);
                                }
                                //var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);




                                var assembly = Assembly.Load(assemblyName);
                                var type = assembly.GetType(fMaster.Logic_Class);
                                object instance = Activator.CreateInstance(type);
                                MethodInfo method = type.GetMethod(fMaster.Update_Func_Name);
                                //bid 20-01-2022 rv = (string)method.Invoke(instance, new object[] { fMaster, fParameters, Edit_RID });


                                rv = (string)method.Invoke(instance, new object[] { FormID, fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, ParamValuesList, CommonVoucherInfo, mSession });


                                fMaster.AddConsoleLog($@"Ending Custome Update Operation with result as >> {rv}");

                                */



								DMC_All_Class objInput = new DMC_All_Class();
								objInput.FormID = FormID;
								objInput.fMaster = fMaster;
								objInput.Fields_List = fParameters;
								objInput.Edit_RID = Edit_RID;
								objInput.ChargeVoucherInfo = ChargeVoucherInfo;
								objInput.MarginVoucherInfo = MarginVoucherInfo;
								objInput.paramValuesList = ParamValuesList;
								objInput.CommonVoucherInfo = CommonVoucherInfo;
								objInput.mSession = mSession;
								objInput.OperationName = "UPDATE";


								DMC_All_Class apiResponseObj = GetApiResponse_SAVE(objInput);


								//string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo,
								//string MarginVoucherInfo, List< FieldValues > ParamValuesList, string CommonVoucherInfo, MySession mSession


								/*
                                foreach (FormFields f in fParameters)
                                {
                                    f.FieldValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldValue;
                                    f.FieldDateValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldDateValue;
                                    f.enableYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).enableYN;
                                    f.VisibleYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).VisibleYN;
                                }

                                fMaster.lc_type_code = apiResponseObj.fMaster.lc_type_code;
                                fMaster.charge_voucher_opType = apiResponseObj.fMaster.charge_voucher_opType;
                                fMaster.margin_voucher_opType = apiResponseObj.fMaster.margin_voucher_opType;
                                fMaster.Save_Btn_VisibleYN = apiResponseObj.fMaster.Save_Btn_VisibleYN;
                                fMaster.Update_Btn_VisibleYN = apiResponseObj.fMaster.Update_Btn_VisibleYN;
                                fMaster.Delete_Btn_VisibleYN = apiResponseObj.fMaster.Delete_Btn_VisibleYN;
								fMaster.FormViewBag = apiResponseObj.fMaster.FormViewBag;
                                */


								foreach (FormFields f in fParameters)
								{
									FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);

									fParametersSource.CopyPropertiesTo(f);

								}
								apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

								rv = apiResponseObj.RetrunMessageAfterSAVEOperation;

								fMaster.AddConsoleLog($@"Ending Custome Save Operation with result as >> {rv}");

							}
						}//End Update
						else
						{
							//For Save
							Edit_RID = "";
							#region Execute Local Job before save

							//Below query table contain only Sql Routine
							string vsql = $@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'VALIDATE_SAVE'";
							DataTable vdt = getDataTable_Ext(vsql, DMC_DB);
							if (vdt.hasRow())
							{
								foreach (DataRow dr in vdt.Rows)
								{
									string vCode_job = "0";
									string vMsg_job = "";

									string Job_spName = dr["sp_name"].toString();
									string Job_id = dr["job_id"].toString();

									string values = getSPValues(fMaster, fParameters, Job_spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ""); //Its also working
									vsql = string.Format(@"exec {0} {1}", Job_spName, values);

									DataTable dt_job_out = new DataTable();
									dt_job_out = getDataTable_Ext(vsql, fMaster);

									if (dt_job_out.hasRow())
									{
										vCode_job = dt_job_out.Rows[0]["vCode"].toString();
										vMsg_job = dt_job_out.Rows[0]["vMsg"].toString();

										if (vCode_job != "1")
										{
											rv = $@"{vCode_job}~Validation failed. Job({Job_id}) retrun error as >>{vMsg_job}";
											return rv;
										}
									}
									else
									{
										rv = $@"0~Validation failed. Job({Job_id}) does not return anything.";
									}
								}
							}


							#endregion

							//If not Subroutine then as previous
							if (fMaster.Save_Func_Name.isNullOrEmpty())
							{
								//SAVE Using SP
								fMaster.AddConsoleLog($@"Starting DMC Default Save Operation.");

								rv = DoSave_console(fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ParamValuesList);

								fMaster.AddConsoleLog($@"Ending DMC Default Save Operation with result as >> {rv}");
							}
							else
							{
								//Save using FrontEnd Logics


								/* commented at 17-10-2022 for seprating UI and Database. DB will only access by API


                                fMaster.AddConsoleLog($@"Starting Custome Save Operation.");

                                AssemblyName assemblyName = new AssemblyName();

                                if (File.Exists(fMaster.DLL_Path))
                                {
                                    assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                                }
                                else
                                {
                                    Assembly currentAssem = Assembly.GetExecutingAssembly();
                                    string currntPath = currentAssem.Location;
                                    string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
                                    var path = Path.Combine(dllPath, fMaster.DLL_Path);
                                    assemblyName = AssemblyLoadContext.GetAssemblyName(path);
                                }
                                //var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                                var assembly = Assembly.Load(assemblyName);
                                var type = assembly.GetType(fMaster.Logic_Class);
                                object instance = Activator.CreateInstance(type);
                                MethodInfo method = type.GetMethod(fMaster.Save_Func_Name);
                                //bid 08-01-2022 rv = (string)method.Invoke(instance, new object[] { FormID,fMaster, fParameters, mSession });

                                rv = (string)method.Invoke(instance, new object[] { FormID, fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, ParamValuesList, CommonVoucherInfo, mSession });

                                fMaster.AddConsoleLog($@"Ending Custome Save Operation with result as >> {rv}");

                                */



								//                string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo,
								//string MarginVoucherInfo, List< FieldValues > ParamValuesList, string CommonVoucherInfo, MySession mSession

								DMC_All_Class objInput = new DMC_All_Class();
								objInput.FormID = FormID;
								objInput.fMaster = fMaster;
								objInput.Fields_List = fParameters;
								objInput.Edit_RID = Edit_RID;
								objInput.ChargeVoucherInfo = ChargeVoucherInfo;
								objInput.MarginVoucherInfo = MarginVoucherInfo;
								objInput.paramValuesList = ParamValuesList;
								objInput.CommonVoucherInfo = CommonVoucherInfo;
								objInput.mSession = mSession;
								objInput.OperationName = "SAVE";

								DMC_All_Class apiResponseObj = GetApiResponse_SAVE(objInput);

								/*
                                foreach (FormFields f in fParameters)
                                {
                                    f.FieldValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldValue;
                                    f.FieldDateValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldDateValue;
                                    f.enableYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).enableYN;
                                    f.VisibleYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).VisibleYN;
                                }

                                fMaster.lc_type_code = apiResponseObj.fMaster.lc_type_code;
                                fMaster.charge_voucher_opType = apiResponseObj.fMaster.charge_voucher_opType;
                                fMaster.margin_voucher_opType = apiResponseObj.fMaster.margin_voucher_opType;
                                fMaster.Save_Btn_VisibleYN = apiResponseObj.fMaster.Save_Btn_VisibleYN;
                                fMaster.Update_Btn_VisibleYN = apiResponseObj.fMaster.Update_Btn_VisibleYN;
                                fMaster.Delete_Btn_VisibleYN = apiResponseObj.fMaster.Delete_Btn_VisibleYN;
								fMaster.FormViewBag = apiResponseObj.fMaster.FormViewBag;
                                */

								foreach (FormFields f in fParameters)
								{
									FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);

									fParametersSource.CopyPropertiesTo(f);

								}
								apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

								rv = apiResponseObj.RetrunMessageAfterSAVEOperation;

								fMaster.AddConsoleLog($@"Ending Custome Save Operation with result as >> {rv}");


							}
						}

					}
				}



				string dmcCode = "";

				if (!rv.isNullOrEmpty() && rv.Split("~")[0] == "1")
				{
					#region vMsg Remap

					try
					{
						if (rv.Contains("{{"))
						{
							if (rv.Contains("}}"))
							{
								dmcCode = rv.getDmcCode();
								rv = rv.Replace(dmcCode, "");
							}
						}

					}
					catch (Exception ex11)
					{
						fMaster.AddConsoleLog($@"doSave >> Message reformating Error: {ex11.Message}.");
						dmcCode = "";
					}

					#endregion vMsg Remap

					#region process dmcCode

					try
					{
						if (!dmcCode.isNullOrEmpty())
						{
							dmcCode = dmcCode.Replace("{{", "").Replace("}}", "");
							string[] dmcCode_Array = dmcCode.Split(",");
							foreach (string s in dmcCode_Array)
							{
								string rid = s.getFirstOccurrence(".");
								string property_name = "";
								if (rid.isNullOrEmpty())
								{
									property_name = s.getFirstOccurrence("=").Replace(".", "");
								}
								else
								{
									property_name = s.getFirstOccurrence("=").Replace(rid, "").Replace(".", "");
								}
								string property_value = s.Split("=")[1];

								string field_value = property_value;
								if (!rid.isNullOrEmpty())
								{
									#region Setting FieldValue

									if (property_name == "FieldCaption")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption = field_value;
									}
									else if (property_name == "FieldCaption_Islamic")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption_Islamic = field_value;
									}
									else if (property_name == "FieldDataType")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType = field_value;
									}
									else if (property_name == "FieldDataTypeLength")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).FieldDataTypeLength = field_value.toInt32();
									}
									else if (property_name == "LengthAfterDecimal")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).LengthAfterDecimal = field_value.toInt32();
									}
									else if (property_name == "enableYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).enableYN = field_value;
									}
									//else if (property_name == "SessionValueToken")
									//{
									//    fParameters.SingleOrDefault(r => r.RID == rid).SessionValueToken = field_value;
									//}
									else if (property_name == "CheckValueYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).CheckValueYN = field_value;
									}
									//else if (property_name == "ColName")
									//{
									//    fParameters.SingleOrDefault(r => r.RID == rid).ColName = field_value;
									//}
									else if (property_name == "VisibleYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).VisibleYN = field_value;
									}
									else if (property_name == "DefaultValues")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).DefaultValues = field_value;
									}
									else if (property_name == "UniqueYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).UniqueYN = field_value;
									}
									else if (property_name == "NullYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).NullYN = field_value;
									}
									else if (property_name == "FindYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).FindYN = field_value;
									}
									else if (property_name == "AutoCompleteTable")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteTable = field_value;
									}
									else if (property_name == "AutoCompleteColumn")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteColumn = field_value;
									}
									else if (property_name == "AutoCompleteMultiSelectYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteMultiSelectYN = field_value;
									}
									else if (property_name == "AutoCompleteEnableFilterYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteEnableFilterYN = field_value;
									}
									else if (property_name == "EncryptYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).EncryptYN = field_value;
									}
									else if (property_name == "ShowReportYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).ShowReportYN = field_value;
									}
									else if (property_name == "Ref_Field_YN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).Ref_Field_YN = field_value;
									}
									else if (property_name == "SortOrder")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).SortOrder = field_value.toInt32();
									}
									else if (property_name == "TabID")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).TabID = field_value.toInt32();
									}
									else if (property_name == "AutoCompleteQuery")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteQuery = field_value;
									}
									else if (property_name == "Change_Event_YN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).Change_Event_YN = field_value;
									}
									else if (property_name == "Update_Col_YN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).Update_Col_YN = field_value;
									}
									else if (property_name == "TBL_NAME")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).TBL_NAME = field_value;
									}
									else if (property_name == "Find_Query")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).Find_Query = field_value;
									}
									else if (property_name == "Left_Right")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).Left_Right = field_value;
									}
									else if (property_name == "Control_Type")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).Control_Type = field_value;
									}
									else if (property_name == "btn_excelYN")
									{
										fParameters.SingleOrDefault(r => r.RID == rid).btn_excelYN = field_value;
									}
									//else if (property_name == "tbl_col_name")
									//{
									//    fParameters.SingleOrDefault(r => r.RID == rid).tbl_col_name = field_value;
									//}
									else if (property_name == "Field_Value")
									{
										if (fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
										{
											try
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldDateValue = field_value.toDateTime();
											}
											catch (Exception ex)
											{
												fMaster.AddConsoleLog($@"saveBySP_console after save sub job block Error: {ex.Message}.");
											}
										}
										else
										{
											fParameters.SingleOrDefault(r => r.RID == rid).FieldValue = field_value;
										}
									}
									#endregion
								}
								else
								{
									if (property_name == "Ref_No")
									{
										try
										{
											fMaster.addToViewBag("Ref_No", null, field_value);
										}
										catch (Exception ex)
										{
											fMaster.AddConsoleLog($@"saveBySP_console ShowGridBlock Error: {ex.Message}.");
										}
									}
									//else if (property_name == "AlertYN")
									//{
									//	AlertYN = property_value;
									//}

								}

							}
						}
					}
					catch (Exception ex22)
					{
						fMaster.AddConsoleLog($@"doSave >> process dmcCode Error: {ex22.Message}.");
					}

					#endregion process dmcCode

					#region Alert Process

					try
					{
						string Ref_No = "";
						var a = fMaster.FormViewBag.FirstOrDefault(r => r.View_Name == "Ref_No");
						if (a != null)
						{
							Ref_No = a.valueString;
						}

						if (!Ref_No.isNullOrEmpty())
						{
							DataTable dt = new FB_Common_Logics().SaveAlertTemplate(Ref_No, fMaster, fParameters, ParamValuesList);
						}
					}
					catch (Exception ex33)
					{
						fMaster.AddConsoleLog($@"doSave Alert Process block Error: {ex33.Message}.");
					}
					#endregion

				}
			}
			catch (Exception ex)
			{
				fMaster.AddConsoleLog($@"doSave Error: {ex.Message}.");
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service doSave Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				rv = ex.Message;
			}


			#region Audit Log
			if (form_opration_name.In("UPDATE"))
			{
				try
				{
					string[] rvs = rv.Split('~');
					string vCode = rvs[0];
					string vMsg = rvs.Length > 1 ? rvs[1] : rvs[0];

					if (vCode == "1")
					{
						//List<FormFields> aaa = fParameters.Where(r => r.FieldValue != r.old_value).ToList();
						//List<FormFields> ChengesList = aaa.DeepCopy();

						List<fb_audit_log> logList = new List<fb_audit_log>();

						foreach (FormFields f in ChengesList)
						{
							fb_audit_log log = new fb_audit_log();
							log.account_no = Edit_RID;
							log.menu_id = "";
							log.form_id = FormID;
							log.user_code = mSession.CurrentUser.user_code;
							log.tdate = mSession.ServerDate;
							log.operation_name = form_opration_name;
							log.app_id = "";
							log.module = fMaster.Module;
							log.atype_code = "";
							log.tsys_date = DateTime.Now;
							log.branch_code = mSession.generalInfo.branch_code;
							log.version_no = 0;//this value will pick up form table max+1
							log.rid = f.RID;
							log.col_name = f.FieldCaption;
							log.old_value = f.old_value;
							log.new_value = f.FieldDataType.toUpper().In("DATE", "DATETIME", "TIME", "TIMESTAMP") ? f.FieldDateValue.toDateTime() == DateTime.MinValue ? "" : f.FieldDateValue.toDateTime().ToString("dd-MMM-yyyy") : f.FieldValue == "-1" ? "" : f.FieldValue;
							log.remarks = "";

							if (log.old_value != log.new_value)
							{
								logList.Add(log);
							}

						}

						if (logList.Count > 0)
						{
							//Calling function as backgroud task and no impact on main operation. 
							Task.Run(() => { logList.SaveAuditLog(); });
						}
					}

				}
				catch (Exception ex)
				{
					fMaster.AddConsoleLog($@"doSave Save_Audit Log while Update Error >> {ex.Message}");
				}
			}
			#endregion Audit Log


			return rv;

		}

		public string DoSave_console(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, List<FieldValues> ParamValuesList)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Save Console");

			string rv = "";

			//if (fMaster.Logic_Class.isNullOrEmpty())
			//{
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";
			string querySql = "";
			string apiUrl = "";
			string sql = "";
			DataTable dt = new DataTable();

			if (fMaster.ExtentionFormYN == "N")
			{
				if (!string.IsNullOrWhiteSpace(fMaster.FormID))
				{

					string FormID = fMaster.FormID;

					sql = string.Format(
						@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'SAVE'",
						fMaster.FormID);

					fMaster.AddConsoleLog($@"Query Executing As");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());

					FormOperationDT = getDataTable(sql);

					fMaster.AddConsoleLog($@"Query Executed Successfully");


					if (FormOperationDT != null && FormOperationDT.Rows.Count > 0)
					{
						rv = saveBySP_console(fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ParamValuesList);
					}
					else
					{
						//rv = saveByInlineQuery(fMaster, fParameters, mSession, ParamValuesList);
						rv = "SAVE Opeartion Not Found !!";
					}

				}
			}
			else
			{
				rv = DoSave_LocalForm(fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of Save Console");
			return rv;
		}




		private string getSpecificParamValue(string paraValue, List<FormFields> fParameters)//FormID
		{
			if (fParameters.Where(r => r.ColName.toUpper() == paraValue.toUpper()).FirstOrDefault().FieldDataType.toUpper().In("DATE", "DATETIME"))
				return fParameters.Where(r => r.ColName.toUpper() == paraValue.toUpper()).FirstOrDefault().FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
			else
				return fParameters.Where(r => r.ColName.toUpper() == paraValue.toUpper()).FirstOrDefault().FieldValue;
		}

		public string saveBySP_console(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, List<FieldValues> ParamValuesList)
		{
			fMaster.AddConsoleLog($@"Activating Save operation through SP");

			string rv = "";
			string vCode = "";
			string vMsg = "";
			string vRef_Id = "";

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";

			string apiUrl = "";
			string sql = "";


			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{

				//string tableName = fMaster.TblName;

				sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'SAVE'",
					fMaster.FormID);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj1 = new SpExecute_Entity();
				//pObj1.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj1);

				FormOperationDT = getDataTable(sql);


				fMaster.AddConsoleLog($@"Query Executed Successfully");

				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();

				//string values = getValues(fMaster, fParameters);
				string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ""); //Its also working
				insertSql = string.Format(@"exec {0} {1}", spName, values);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = insertSql;
				//DataTable rvDT = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				DataTable rvDT = getDataTable_Ext(insertSql, fMaster);


				fMaster.AddConsoleLog($@"Query Executed Successfully");


				if (rvDT.hasRow())
				{
					foreach (DataColumn dc in rvDT.Columns)
					{
						if (dc.ColumnName.toUpper() == "VCODE")
						{
							vCode = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VMSG")
						{
							vMsg = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VREF_ID")
						{
							// if SP return VREF_ID then FormField must have a field with  Ref_Field_YN = 'Y'. otherwise system will return Error.
							// Either Remove VREF_ID column from SP output or make a field Ref_Field_YN = 'Y'

							vRef_Id = rvDT.Rows[0][dc.ColumnName].toString();
							var a = fParameters.FirstOrDefault(r => !r.Ref_Field_YN.isNullOrEmpty() && r.Ref_Field_YN == "Y").FieldValue = vRef_Id;
							continue;
						}

						if (rv.isNullOrEmpty())
						{
							rv = string.Format(@"{0}:{1}", dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
						else
						{
							rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
					}
				}

			}


			if (vCode.isNullOrEmpty())
			{
				vCode = "0";
			}

			if (vMsg.isNullOrEmpty())
			{
				vMsg = " ";
			}





			if (vCode == "1")
			{
				#region after Save Sub Job

				sql = $@"exec dwsp_get_DoSave_SubJobs '{fMaster.FormID}'";
				DataTable SubJob_Dt = getDataTable_Ext(sql, fMaster);
				if (SubJob_Dt.hasRow())
				{
					foreach (DataRow subDr in SubJob_Dt.Rows)
					{
						string logic_type = subDr["logic_type"].toString();

						if (logic_type == "SQL")
						{
							//If Logic Type SQL
							string sp_name = subDr["sp_name"].toString();


							sql = $@"exec {sp_name} '{fMaster.FormID}','{vRef_Id}'";

							DataTable sub_ruteen_dt = getDataTable_Ext(sql, fMaster);
							if (sub_ruteen_dt.hasRow())
							{
								if (sub_ruteen_dt.Columns.Contains("VCODE"))
								{
									string sub_ruteen_vCode = sub_ruteen_dt.Rows[0]["vCode"].toString();
									string sub_ruteen_vMsg = sub_ruteen_dt.Rows[0]["vMsg"].toString();

								}
								else
								{
									bool NeedClearDropDown = true;

									foreach (DataRow dr in sub_ruteen_dt.Rows)
									{
										string rid = dr["RID"].toString();
										string property_name = dr["property_name"].toString();
										string field_value = dr["field_value"].toString();

										if (property_name == "DD")
										{
											if (NeedClearDropDown)
											{
												NeedClearDropDown = false;
												ParamValuesList.RemoveAll(x => x.RID == rid);
											}
											FieldValues fv = new FieldValues();
											fv.RID = rid;
											fv.DataText = dr["DataText"].toString();
											fv.DataValue = dr["DataValue"].toString();
											ParamValuesList.Add(fv);
										}
										else if (property_name == "ShowGrid")
										{
											try
											{
												//fMaster.ShowGridInfo
												DataTable showGrid_dt = getDataTable_Ext(field_value, fMaster);
												InFormGrid gridInfo = new InFormGrid();
												gridInfo.TabName = rid;
												gridInfo.GridDataSource = showGrid_dt;

												fMaster.ShowGridInfo.Add(gridInfo);
											}
											catch (Exception ex)
											{
												fMaster.AddConsoleLog($@"saveBySP_console ShowGridBlock Error: {ex.Message}.");
											}
										}
										else
										{
											#region Setting FieldValue

											if (property_name == "FieldCaption")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption = field_value;
											}
											else if (property_name == "FieldCaption_Islamic")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption_Islamic = field_value;
											}
											else if (property_name == "FieldDataType")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType = field_value;
											}
											else if (property_name == "FieldDataTypeLength")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldDataTypeLength = field_value.toInt32();
											}
											else if (property_name == "LengthAfterDecimal")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).LengthAfterDecimal = field_value.toInt32();
											}
											else if (property_name == "enableYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).enableYN = field_value;
											}
											//else if (property_name == "SessionValueToken")
											//{
											//    fParameters.SingleOrDefault(r => r.RID == rid).SessionValueToken = field_value;
											//}
											else if (property_name == "CheckValueYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).CheckValueYN = field_value;
											}
											//else if (property_name == "ColName")
											//{
											//    fParameters.SingleOrDefault(r => r.RID == rid).ColName = field_value;
											//}
											else if (property_name == "VisibleYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).VisibleYN = field_value;
											}
											else if (property_name == "DefaultValues")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).DefaultValues = field_value;
											}
											else if (property_name == "UniqueYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).UniqueYN = field_value;
											}
											else if (property_name == "NullYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).NullYN = field_value;
											}
											else if (property_name == "FindYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FindYN = field_value;
											}
											else if (property_name == "AutoCompleteTable")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteTable = field_value;
											}
											else if (property_name == "AutoCompleteColumn")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteColumn = field_value;
											}
											else if (property_name == "AutoCompleteMultiSelectYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteMultiSelectYN = field_value;
											}
											else if (property_name == "AutoCompleteEnableFilterYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteEnableFilterYN = field_value;
											}
											else if (property_name == "EncryptYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).EncryptYN = field_value;
											}
											else if (property_name == "ShowReportYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).ShowReportYN = field_value;
											}
											else if (property_name == "Ref_Field_YN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Ref_Field_YN = field_value;
											}
											else if (property_name == "SortOrder")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).SortOrder = field_value.toInt32();
											}
											else if (property_name == "TabID")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).TabID = field_value.toInt32();
											}
											else if (property_name == "AutoCompleteQuery")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteQuery = field_value;
											}
											else if (property_name == "Change_Event_YN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Change_Event_YN = field_value;
											}
											else if (property_name == "Update_Col_YN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Update_Col_YN = field_value;
											}
											else if (property_name == "TBL_NAME")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).TBL_NAME = field_value;
											}
											else if (property_name == "Find_Query")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Find_Query = field_value;
											}
											else if (property_name == "Left_Right")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Left_Right = field_value;
											}
											else if (property_name == "Control_Type")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Control_Type = field_value;
											}
											else if (property_name == "btn_excelYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).btn_excelYN = field_value;
											}
											//else if (property_name == "tbl_col_name")
											//{
											//    fParameters.SingleOrDefault(r => r.RID == rid).tbl_col_name = field_value;
											//}
											else if (property_name == "Field_Value")
											{
												if (fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
												{
													try
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldDateValue = field_value.toDateTime();
													}
													catch (Exception ex)
													{
														fMaster.AddConsoleLog($@"saveBySP_console after save sub job block Error: {ex.Message}.");
													}
												}
												else
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldValue = field_value;
												}
											}
											#endregion
										}

									}

								}
							}
							else
							{
								// do nothing
							}



						}

					}
				}


				#endregion after Save Sub Job

			}



			if (rv.isNullOrEmpty())
			{
				rv = $"{vCode}~{vMsg}";
			}
			else
			{
				rv = $"{vCode}~{vMsg} >> {rv}";
			}

			fMaster.AddConsoleLog($@"Ending Save Operation through sp Successfully");

			return rv;
		}



		private string getInlineInsertSQL(FormMaster fMaster, List<FormFields> fParameters, MySession mSession, string tableName)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Inline Insert SQL");

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			string insertSql = "";

			string cols = "";
			string values = "";



			foreach (FormFields f in fParameters)
			{
				if (f.TBL_NAME == tableName)
				{
					string pValue = "";

					if (string.IsNullOrWhiteSpace(cols))
					{
						cols = cols + f.tbl_col_name;
					}
					else
					{
						cols = cols + "," + f.tbl_col_name;
					}

					if (f.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
					{
						pValue = f.FieldDateValue.toDateTime().ToString("dd-MMM-yyyy");
					}
					else
					{
						pValue = f.FieldValue;
					}



					if (pValue.isNullOrEmpty())
					{
						pValue = "NULL";
					}

					if (pValue == "SPACE")
					{
						pValue = " ";
					}

					pValue = pValue.Replace(",", "^");


					if (values.isNullOrEmpty())
					{
						if (pValue == "NULL")
						{
							//values = string.Format(@"{0} {1}", values, pValue);
							values = $@"{pValue}";
						}
						else
						{
							if (f.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
							{
								values = $@"{pValue}";
							}
							else
							{
								values = $@"'{pValue}'";
							}
						}
					}
					else
					{

						//bid09112021>>pValue = pValue.Replace("'", "''");

						if (pValue == "NULL")
						{
							//values = string.Format(@"{0}, {1}", values, pValue);
							values = $@"{values},{pValue}";
						}
						else
						{
							if (f.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
							{
								values = $@"{values},{pValue}";
							}
							else
							{
								values = $@"{values},'{pValue}'";
							}
							//values = string.Format(@"{0}, '{1}'", values, pValue);
						}
					}
				}
			}

			//insertSql = string.Format(@"INPUT INTO {0}({1}) values({2})", tableName, cols, values);
			insertSql = $@"INPUT INTO {tableName}({cols}) values({values})";

			#region Previous code commented at 14-10-2022
			/*
            if (!string.IsNullOrWhiteSpace(fMaster.FormID))
            {

                //FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);

                FormParameterDT = fParameters.ToDataTable();


                string tableName = fMaster.TblName;

                string cols = "";
                string values = "";

                #region if Insert by Inline Query

                foreach (DataRow dr in FormParameterDT.Rows)
                {
                    string colName = dr["ColName"].toString();
                    string datatype = dr["FieldDataType"].toString();
                    string DefaultValues = dr["DefaultValues"].toString();
                    string Ref_Field_YN = dr["Ref_Field_YN"].toString();
                    string pValue = "";

                    if (colName.toUpper() == "RID" && datatype.toUpper() == "INT")
                    {
                        continue;
                    }

                    if (DefaultValues == "tSysDate")
                    {
                        pValue = DateTime.Now.toString(); //.ToString("dd-MMM-yyyy");
                    }

                    if (string.IsNullOrWhiteSpace(cols))
                    {
                        cols = cols + colName;
                    }
                    else
                    {
                        cols = cols + "," + colName;
                    }

                    if (Ref_Field_YN == "Y")
                    {
                        pValue = fMaster.Ref_Field_Value;
                    }

                    foreach (FormFields p in fParameters)
                    {
                        if (p.ColName == colName)
                        {
                            if (p.EncryptYN == "Y")
                            {
                                if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
                                {
                                    //pValue = p.FieldDateValue.ToString("dd-MMM-yyyy").ToEncrypt();
                                    if (p.FieldDateValue == DateTime.MinValue)
                                    {
                                        pValue = "NULL";
                                    }
                                    else
                                    {
                                        pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy").ToEncrypt();
                                    }

                                }
                                else
                                {
                                    pValue = p.FieldValue.ToEncrypt();
                                }
                            }
                            else
                            {
                                if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
                                {
                                    //pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
                                    if (p.FieldDateValue == DateTime.MinValue)
                                    {
                                        pValue = "NULL";
                                    }
                                    else
                                    {
                                        pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
                                    }

                                }
                                else
                                {
                                    pValue = p.FieldValue;
                                }
                            }
                            break;
                        }
                    }






                    if (string.IsNullOrWhiteSpace(pValue))
                    {
                        pValue = "NULL";
                    }

                    if (string.IsNullOrWhiteSpace(values))
                    {
                        if (pValue == "NULL")
                        {
                            values = string.Format(@"{0} {1}", values, pValue);
                        }
                        else
                        {
                            values = string.Format(@"{0} '{1}'", values, pValue);
                        }
                    }
                    else
                    {

                        //bid09112021>>pValue = pValue.Replace("'", "''");

                        if (pValue == "NULL")
                        {
                            values = string.Format(@"{0}, {1}", values, pValue);
                        }
                        else
                        {
                            values = string.Format(@"{0}, '{1}'", values, pValue);
                        }
                    }

                }

                #endregion  if Insert by Inline Query



                insertSql = string.Format(@"INPUT INTO {0}( {1}) values({2})", tableName, cols, values);


            }
            */
			#endregion

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Inline Insert SQL");
			return insertSql;
		}


		public string saveByInlineQuery(FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
		{
			string rv = "";
			string apiUrl = "";
			string success_Msg_Code = "1";

			List<string> tableList = fParameters.Select(x => x.TBL_NAME).Distinct().ToList();

			foreach (string tableName in tableList)
			{
				string insertSql = getInlineInsertSQL(fMaster, fParameters, mSession, tableName);

				int count = 0;


				apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
				SpExecute_Entity pObj1 = new SpExecute_Entity();
				pObj1.sp_name = insertSql;
				count = apiUrl.PostAsync<int>(pObj1);



				if (count > 0)
				{
					//rv = string.Format(@"{0} Rows inserted.", count);
					rv = $@"{rv} {count} Rows inserted";
				}
				else
				{
					success_Msg_Code = "0";
				}

			}

			rv = $@"{success_Msg_Code}~{rv}";

			return rv;
		}


		private Dictionary<string, object> getSaveSpParams(FormMaster fMaster, List<FormFields> fParameters)
		{
			Dictionary<string, object> rvDic = new Dictionary<string, object>();

			string values = "";
			string pValue = "";

			foreach (var p in fParameters)
			{
				if (p.VisibleYN == "Y")
				{

					if (p.EncryptYN == "Y")
					{
						if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
						{
							pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy").ToEncrypt();
						}
						else
						{
							pValue = p.FieldValue.ToEncrypt();
						}
					}
					else
					{
						if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
						{
							pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
						}
						else
						{
							pValue = p.FieldValue;
						}
					}


					if (string.IsNullOrWhiteSpace(pValue))
					{
						pValue = "NULL";
					}






					string paramname = string.Format(@"@{0}", p.FieldCaption);
					if (pValue == "NULL")
					{
						rvDic.Add(paramname, "");
					}
					else
					{
						rvDic.Add(paramname, pValue);
					}


				}

			}

			return rvDic;

		}

		private string getValues(FormMaster fMaster, List<FormFields> fParameters)
		{
			string values = "";
			string pValue = "";

			foreach (FormFields p in fParameters)
			{


				if (p.VisibleYN == "Y")
				{
					if (p.EncryptYN == "Y")
					{
						if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
						{
							pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy").ToEncrypt();
						}
						else
						{
							pValue = p.FieldValue.ToEncrypt();
						}
					}
					else
					{
						if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
						{
							pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
						}
						else
						{
							pValue = p.FieldValue;
						}
					}







					if (string.IsNullOrWhiteSpace(pValue))
					{
						pValue = "NULL";
					}

					if (string.IsNullOrWhiteSpace(values))
					{
						if (pValue == "NULL")
						{
							values = string.Format(@"{0} {1}", values, pValue);
						}
						else
						{
							values = string.Format(@"{0} '{1}'", values, pValue);
						}
					}
					else
					{
						if (pValue == "NULL")
						{
							values = string.Format(@"{0}, {1}", values, pValue);
						}
						else
						{
							values = string.Format(@"{0}, '{1}'", values, pValue);
						}
					}


				}

			}

			return values;

		}

		#endregion Save


		#region Update


		public string DoUpdate_console(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, List<FieldValues> ParamValuesList)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update Console");

			string rv = "";
			string apiUrl = "";

			DataTable FormOperationDT = new DataTable();
			try
			{
				if (fMaster.ExtentionFormYN == "N")
				{

					string sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'UPDATE'", fMaster.FormID);
					fMaster.AddConsoleLog($@"Query Executing As");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());

					//apiUrl = GetApiUrl();
					//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
					////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
					//SpExecute_Entity pObj1 = new SpExecute_Entity();
					//pObj1.sp_name = sql;
					//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj1);

					FormOperationDT = getDataTable(sql);

					fMaster.AddConsoleLog($@"Query Executed Successfully");


					string InsertTableName = fMaster.TblName;
					string ChangeTableStructureYN = fMaster.ChangeTableStructureYN;
					if (ChangeTableStructureYN.isNullOrEmpty())
					{
						ChangeTableStructureYN = "N";
					}

					if (ChangeTableStructureYN == "Y")
					{
						//string FormID = getSpecificParamValue("FormID", fParameters);
						string FormID = fMaster.FormID;
						string Create_Alter_tableName = "";// getTableNameByFormID(FormID, fParameters);

						string querySql = string.Format(@"SELECT * FROM wv_FormMstr WHERE FormID = '{0}'", FormID);

						fMaster.AddConsoleLog($@"Query Executing As");
						fMaster.AddConsoleLog(querySql.DoEncrypt_Log());

						/*
                        apiUrl = GetTableUrl(querySql);
                        DataTable FormMasterDT1 = Get<DataTable>(apiUrl);
                        */

						//apiUrl = GetApiUrl();
						//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
						////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
						//SpExecute_Entity pObj2 = new SpExecute_Entity();
						//pObj2.sp_name = querySql;
						//DataTable FormMasterDT1 = apiUrl.PostAsync<DataTable>(pObj2);

						DataTable FormMasterDT1 = getDataTable(querySql);

						fMaster.AddConsoleLog($@"Query Executed Successfully");


						if (FormMasterDT1 != null && FormMasterDT1.Rows.Count > 0)
						{
							Create_Alter_tableName = FormMasterDT1.Rows[0]["TblName"].toString();
							//ChangeTableStructureYN = FormMasterDT1.Rows[0]["ChangeTableStructureYN"].toString();
						}

					}







					if (FormOperationDT != null && FormOperationDT.Rows.Count > 0)
					{
						rv = updateBySP_console(fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ParamValuesList);
					}
					else
					{
						//rv = updateByInlineQuery(fMaster, fParameters, Edit_RID, mSession);
						rv = "UPDATE Opeartion Not Found !!";
					}
				}
				else
				{
					rv = DoUpdate_Local(fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);
				}
			}
			catch (Exception ex)
			{
				fMaster.AddConsoleLog($@"DoUpdate_console Error: {ex.Message}.");
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service Update Console Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				rv = ex.Message;
			}

			fMaster.AddConsoleLog($@"Starting Execute Method Of Update Console");
			return rv;
		}

		public string DoUpdate(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";
			string apiUrl = "";

			DataTable FormOperationDT = new DataTable();
			try
			{
				string sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'UPDATE'", fMaster.FormID);

				/*
                apiUrl = GetTableUrl(sql);
                FormOperationDT = Get<DataTable>(apiUrl);
                */

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
				//SpExecute_Entity pObj1 = new SpExecute_Entity();
				//pObj1.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj1);

				FormOperationDT = getDataTable(sql);



				string InsertTableName = fMaster.TblName;
				string ChangeTableStructureYN = fMaster.ChangeTableStructureYN;
				if (ChangeTableStructureYN.isNullOrEmpty())
				{
					ChangeTableStructureYN = "N";
				}

				if (ChangeTableStructureYN == "Y")
				{
					//string FormID = getSpecificParamValue("FormID", fParameters);
					string FormID = fMaster.FormID;
					string Create_Alter_tableName = "";// getTableNameByFormID(FormID, fParameters);

					string querySql = string.Format(@"SELECT * FROM wv_FormMstr WHERE FormID = '{0}'", FormID);

					/*
                    apiUrl = GetTableUrl(querySql);
                    DataTable FormMasterDT1 = Get<DataTable>(apiUrl);
                    */

					//apiUrl = GetApiUrl();
					//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
					////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
					//SpExecute_Entity pObj2 = new SpExecute_Entity();
					//pObj2.sp_name = querySql;
					//DataTable FormMasterDT1 = apiUrl.PostAsync<DataTable>(pObj2);

					DataTable FormMasterDT1 = getDataTable(querySql);



					if (FormMasterDT1 != null && FormMasterDT1.Rows.Count > 0)
					{
						Create_Alter_tableName = FormMasterDT1.Rows[0]["TblName"].toString();
						//ChangeTableStructureYN = FormMasterDT1.Rows[0]["ChangeTableStructureYN"].toString();
					}

					//if (ChangeTableStructureYN.isNullOrEmpty())
					//{
					//    ChangeTableStructureYN = "N";
					//}


					/*
                    if (InsertTableName.toLower() == "formparameters" &&
                        Create_Alter_tableName.toLower() != "formparameters")
                    {
                        rv = DoUpdate_formparameters_ClassSP(Create_Alter_tableName, fMaster, fParameters, Edit_RID);
                        return rv;
                    }
                    */
				}







				if (FormOperationDT != null && FormOperationDT.Rows.Count > 0)
				{
					rv = updateBySP(fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);
				}
				else
				{
					rv = updateByInlineQuery(fMaster, fParameters, Edit_RID, mSession);
				}

			}
			catch (Exception ex)
			{
				fMaster.AddConsoleLog($@"DoUpdate Error: {ex.Message}.");
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service DoUpdate Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"Execution With Error: {ex.Message}.");
				rv = ex.Message;
			}

			return rv;
		}











		private string updateBySP_console(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, List<FieldValues> ParamValuesList)
		{
			fMaster.AddConsoleLog($@"Activating Update Operation through SP");

			string rv = "";
			string vCode = "";
			string vMsg = "";
			string vRef_Id = "";

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";
			string apiUrl = "";
			string sql = "";

			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{

				string tableName = fMaster.TblName;

				sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'UPDATE'", fMaster.FormID);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//SpExecute_Entity pObj2 = new SpExecute_Entity();
				//pObj2.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj2);

				FormOperationDT = getDataTable(sql);

				fMaster.AddConsoleLog($@"Query Executed Successfully");


				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();

				//string values = getValues(fMaster, fParameters);
				string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");

				fMaster.AddConsoleLog($@"Sp Parameter as");
				fMaster.AddConsoleLog(values.DoEncrypt_Log());



				insertSql = string.Format(@"exec {0} {1}", spName, values);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());


				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = insertSql;
				//DataTable rvDT = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				DataTable rvDT = getDataTable_Ext(insertSql, fMaster);

				fMaster.AddConsoleLog($@"Query Executed Successfully");


				if (rvDT.hasRow())
				{
					foreach (DataColumn dc in rvDT.Columns)
					{
						if (dc.ColumnName.toUpper() == "VCODE")
						{
							vCode = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VMSG")
						{
							vMsg = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VREF_ID")
						{
							vRef_Id = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						if (rv.isNullOrEmpty())
						{
							rv = string.Format(@"{0}:{1}", dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
						else
						{
							rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
					}
				}


			}

			if (vCode.isNullOrEmpty())
			{
				vCode = "0";
			}

			if (vMsg.isNullOrEmpty())
			{
				vMsg = " ";
			}



			if (vCode == "1")
			{
				#region after Save Sub Job

				sql = $@"exec dwsp_get_DoUpdate_SubJobs '{fMaster.FormID}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				DataTable SubJob_Dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
				if (SubJob_Dt.hasRow())
				{
					foreach (DataRow subDr in SubJob_Dt.Rows)
					{
						string logic_type = subDr["logic_type"].toString();

						if (logic_type == "SQL")
						{
							//If Logic Type SQL
							string sp_name = subDr["sp_name"].toString();


							sql = $@"exec {sp_name} '{fMaster.FormID}','{vRef_Id}'";

							DataTable sub_ruteen_dt = getDataTable_Ext(sql, fMaster);
							if (sub_ruteen_dt.hasRow())
							{
								if (sub_ruteen_dt.Columns.Contains("VCODE"))
								{
									string sub_ruteen_vCode = sub_ruteen_dt.Rows[0]["vCode"].toString();
									string sub_ruteen_vMsg = sub_ruteen_dt.Rows[0]["vMsg"].toString();

								}
								else
								{
									bool NeedClearDropDown = true;

									foreach (DataRow dr in sub_ruteen_dt.Rows)
									{
										string rid = dr["RID"].toString();
										string property_name = dr["property_name"].toString();
										string field_value = dr["field_value"].toString();

										if (property_name == "DD")
										{
											if (NeedClearDropDown)
											{
												NeedClearDropDown = false;
												ParamValuesList.RemoveAll(x => x.RID == rid);
											}
											FieldValues fv = new FieldValues();
											fv.RID = rid;
											fv.DataText = dr["DataText"].toString();
											fv.DataValue = dr["DataValue"].toString();
											ParamValuesList.Add(fv);
										}
										else if (property_name == "ShowGrid")
										{
											try
											{
												//fMaster.ShowGridInfo
												DataTable showGrid_dt = getDataTable_Ext(field_value, fMaster);
												InFormGrid gridInfo = new InFormGrid();
												gridInfo.TabName = rid;
												gridInfo.GridDataSource = showGrid_dt;

												fMaster.ShowGridInfo.Add(gridInfo);
											}
											catch (Exception ex)
											{
												fMaster.AddConsoleLog($@"updateBySP_console ShowGridBlock Error: {ex.Message}.");
											}
										}
										else
										{
											#region Setting FieldValue

											if (property_name == "FieldCaption")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption = field_value;
											}
											else if (property_name == "FieldCaption_Islamic")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption_Islamic = field_value;
											}
											else if (property_name == "FieldDataType")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType = field_value;
											}
											else if (property_name == "FieldDataTypeLength")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FieldDataTypeLength = field_value.toInt32();
											}
											else if (property_name == "LengthAfterDecimal")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).LengthAfterDecimal = field_value.toInt32();
											}
											else if (property_name == "enableYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).enableYN = field_value;
											}
											//else if (property_name == "SessionValueToken")
											//{
											//    fParameters.SingleOrDefault(r => r.RID == rid).SessionValueToken = field_value;
											//}
											else if (property_name == "CheckValueYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).CheckValueYN = field_value;
											}
											//else if (property_name == "ColName")
											//{
											//    fParameters.SingleOrDefault(r => r.RID == rid).ColName = field_value;
											//}
											else if (property_name == "VisibleYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).VisibleYN = field_value;
											}
											else if (property_name == "DefaultValues")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).DefaultValues = field_value;
											}
											else if (property_name == "UniqueYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).UniqueYN = field_value;
											}
											else if (property_name == "NullYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).NullYN = field_value;
											}
											else if (property_name == "FindYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).FindYN = field_value;
											}
											else if (property_name == "AutoCompleteTable")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteTable = field_value;
											}
											else if (property_name == "AutoCompleteColumn")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteColumn = field_value;
											}
											else if (property_name == "AutoCompleteMultiSelectYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteMultiSelectYN = field_value;
											}
											else if (property_name == "AutoCompleteEnableFilterYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteEnableFilterYN = field_value;
											}
											else if (property_name == "EncryptYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).EncryptYN = field_value;
											}
											else if (property_name == "ShowReportYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).ShowReportYN = field_value;
											}
											else if (property_name == "Ref_Field_YN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Ref_Field_YN = field_value;
											}
											else if (property_name == "SortOrder")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).SortOrder = field_value.toInt32();
											}
											else if (property_name == "TabID")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).TabID = field_value.toInt32();
											}
											else if (property_name == "AutoCompleteQuery")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteQuery = field_value;
											}
											else if (property_name == "Change_Event_YN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Change_Event_YN = field_value;
											}
											else if (property_name == "Update_Col_YN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Update_Col_YN = field_value;
											}
											else if (property_name == "TBL_NAME")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).TBL_NAME = field_value;
											}
											else if (property_name == "Find_Query")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Find_Query = field_value;
											}
											else if (property_name == "Left_Right")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Left_Right = field_value;
											}
											else if (property_name == "Control_Type")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).Control_Type = field_value;
											}
											else if (property_name == "btn_excelYN")
											{
												fParameters.SingleOrDefault(r => r.RID == rid).btn_excelYN = field_value;
											}
											//else if (property_name == "tbl_col_name")
											//{
											//    fParameters.SingleOrDefault(r => r.RID == rid).tbl_col_name = field_value;
											//}
											else if (property_name == "Field_Value")
											{
												if (fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
												{
													try
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldDateValue = field_value.toDateTime();
													}
													catch (Exception ex)
													{
														fMaster.AddConsoleLog($@"updateBySP_console after update sub job block Error: {ex.Message}.");
													}
												}
												else
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldValue = field_value;
												}
											}
											#endregion
										}

									}

								}
							}
							else
							{
								// do nothing
							}



						}

					}
				}


				#endregion after Save Sub Job

			}










			if (rv.isNullOrEmpty())
			{
				rv = $"{vCode}~{vMsg}";
			}
			else
			{
				rv = $"{vCode}~{vMsg} >> {rv}";
			}

			//fMaster.AddConsoleLog($@"Query Executing As");
			//fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());
			fMaster.AddConsoleLog($@"Ending Update Operation through SP Successfully");

			return rv;
		}


		private string updateBySP(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update By SP");

			string rv = "";
			string vCode = "";
			string vMsg = "";
			string vRef_Id = "";

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";
			string apiUrl = "";

			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";

				string tableName = fMaster.TblName;

				sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'UPDATE'", fMaster.FormID);

				/*
                apiUrl = GetTableUrl(sql);
                FormOperationDT = Get<DataTable>(apiUrl);
                */

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt");
				//SpExecute_Entity pObj2 = new SpExecute_Entity();
				//pObj2.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj2);
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				FormOperationDT = getDataTable(sql);
				fMaster.AddConsoleLog("Query execute Successfully");

				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();

				//string values = getValues(fMaster, fParameters);
				string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");

				insertSql = string.Format(@"exec {0} {1}", spName, values);

				/*
                apiUrl = GetTableUrl_Ext(insertSql);
                DataTable rvDT = apiUrl.Get<DataTable>();
                */

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = insertSql;
				//DataTable rvDT = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());
				DataTable rvDT = getDataTable_Ext(insertSql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");

				/*
                if (rvDT.hasRow())
                {
                    foreach (DataColumn dc in rvDT.Columns)
                    {
                        rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
                    }
                }
                */

				if (rvDT.hasRow())
				{
					foreach (DataColumn dc in rvDT.Columns)
					{
						if (dc.ColumnName.toUpper() == "VCODE")
						{
							vCode = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VMSG")
						{
							vMsg = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VREF_ID")
						{
							vRef_Id = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}


						if (rv.isNullOrEmpty())
						{
							rv = string.Format(@"{0}:{1}", dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
						else
						{
							rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
					}
				}






				#region Working but commented

				/*
                string vCode = "";
                string vMsg = "";
                if (rvDT != null && rvDT.Rows.Count > 0)
                {
                    vCode = rvDT.Rows[0]["vCode"].toString();
                    vMsg = rvDT.Rows[0]["vMsg"].toString();
                }



                if (vCode == "1")
                {
                    rv = string.Format(@"{0}", vMsg);
                }
                else
                {
                    rv = string.Format(@"{0}", vMsg);
                }
                */

				#endregion

			}


			//updateBySP_Local


			if (!vRef_Id.isNullOrEmpty() && vCode == "1")
			{
				//executing Local Job
				updateBySP_Local(fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, vRef_Id);
			}



			if (vCode.isNullOrEmpty())
			{
				vCode = "0";
			}

			if (vMsg.isNullOrEmpty())
			{
				vMsg = " ";
			}


			if (rv.isNullOrEmpty())
			{
				rv = $"{vCode}~{vMsg}";
			}
			else
			{
				rv = $"{vCode}~{vMsg} >> {rv}";
			}


			fMaster.AddConsoleLog($@"Successfully Execute Method Of Update By SP");
			return rv;
		}



		private string getInlineUpdateSQL(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update By SQL");

			string rv = "";
			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			string updateSql = "";


			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				//string apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, mSession.CurrentUser.user_code);
				//FormParameterDT = Get<DataTable>(apiUrl);
				FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);

				List<FormFields> FormParameterDTList = FormParameterDT.ToConvetList<FormFields>();

				string tableName = fMaster.TblName;

				Dictionary<string, string> pSet = new Dictionary<string, string>();

				//foreach (DataRow dr in FormParameterDT.Rows)
				foreach (FormFields dr in FormParameterDTList)
				{
					//string colName = dr["ColName"].toString();
					//string DefaultValues = dr["DefaultValues"].toString();
					//string pValue = "";

					if (dr.Update_Col_YN == "Y")
					{
						string colName = dr.ColName;
						string DefaultValues = dr.DefaultValues;
						string sessionToken = dr.SessionValueToken;
						string pValue = "";

						if (DefaultValues == "tSysDate")
						{
							pValue = DateTime.Now.toString(); //.ToString("dd-MMM-yyyy");
						}

						if (!sessionToken.isNullOrEmpty())
						{
							pValue = mSession.getSessionValueByToken(mSession, sessionToken);
						}

						foreach (FormFields p in fParameters)
						{
							if (p.ColName == colName)
							{
								if (p.EncryptYN == "Y")
								{
									if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
									{
										//pValue = p.FieldDateValue.ToString("dd-MMM-yyyy").ToEncrypt();
										if (p.FieldDateValue == DateTime.MinValue)
										{
											pValue = "NULL";
										}
										else
										{
											pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy").ToEncrypt();
										}

									}
									else
									{
										pValue = p.FieldValue.ToEncrypt();
									}
								}
								else
								{
									if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
									{
										//pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
										if (p.FieldDateValue == DateTime.MinValue)
										{
											pValue = "NULL";
										}
										else
										{
											pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
										}

									}
									else
									{
										pValue = p.FieldValue;
									}
								}

								break;
							}
						}

						if (string.IsNullOrWhiteSpace(pValue))
						{
							pValue = "NULL";
						}

						pSet.Add(colName, pValue);

					}//if Update Col Yes

				}

				string setValues = "";
				foreach (KeyValuePair<string, string> k in pSet)
				{
					string updateValue = k.Value;

					//bid09112021>>updateValue = updateValue.Replace("'", "''");

					if (k.Value == "NULL")
					{
						if (string.IsNullOrWhiteSpace(setValues))
						{
							setValues = setValues + string.Format(@"{0} = {1}", k.Key, updateValue);
						}
						else
						{
							setValues = setValues + string.Format(@",{0} = {1}", k.Key, updateValue);
						}
					}
					else
					{
						if (string.IsNullOrWhiteSpace(setValues))
						{
							if (FormParameterDTList.Where(r => r.ColName == k.Key).FirstOrDefault().FieldDataType
								.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
							{
								setValues = setValues + string.Format(@"{0} = {1}", k.Key, updateValue);
							}
							else
							{
								if (FormParameterDTList.Where(r => r.ColName == k.Key).FirstOrDefault().FieldDataType
									.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
								{
									setValues = setValues + string.Format(@"{0} = {1}", k.Key, updateValue);
								}
								else
								{
									setValues = setValues + string.Format(@"{0} = '{1}'", k.Key, updateValue);
								}
							}
						}
						else
						{
							if (FormParameterDTList.Where(r => r.ColName == k.Key).FirstOrDefault().FieldDataType
								.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
							{
								setValues = setValues + string.Format(@",{0} = {1}", k.Key, updateValue);
							}
							else
							{
								setValues = setValues + string.Format(@",{0} = '{1}'", k.Key, updateValue);
							}
						}

					}
				}

				#region Update Without RID
				List<FormPrimaryFields> pkFields = new List<FormPrimaryFields>();
				string tSql = string.Format(@"SELECT * FROM wv_FormPrimaryFields WHERE FormID = '{0}'", fMaster.FormID);

				/*
                apiUrl = GetTableUrl(tSql);
                DataTable tDt = apiUrl.Get<DataTable>();
                */

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt");
				//SpExecute_Entity pObj2 = new SpExecute_Entity();
				//pObj2.sp_name = tSql;
				//DataTable tDt = apiUrl.PostAsync<DataTable>(pObj2);
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(tSql.DoEncrypt_Log());
				DataTable tDt = getDataTable(tSql);
				fMaster.AddConsoleLog("Query execute Successfully");


				if (tDt.hasRow())
				{
					pkFields = tDt.ToConvetList<FormPrimaryFields>();
				}

				//List<FormFields> tFparameter = fParameters.Where(r => r.Update_Col_YN == "Y").ToList();
				//var filtered = listOfAllVenuses.Where(x => !listOfBlockedVenues.Any(y => y.VenueId == x.Id));

				List<FormFields> tFparameter = fParameters.Where(r => pkFields.Any(y => y.FieldIndex == r.FieldIndex)).ToList();

				string whereCondition = " 1 = 1 ";
				foreach (var p in tFparameter)
				{
					if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
					{
						if (p.FieldValue.isNullOrEmpty())
						{
							whereCondition = string.Format(@"{0} and {1} is null ", whereCondition, p.ColName);
						}
						else
						{
							whereCondition = string.Format(@"{0} and {1} = {2} ", whereCondition, p.ColName, p.FieldValue);
						}
					}
					else
					{
						if (p.FieldValue.isNullOrEmpty())
						{
							whereCondition = string.Format(@"{0} and {1} is null or {1} = '' ", whereCondition, p.ColName);
						}
						else
						{
							whereCondition = string.Format(@"{0} and {1} = '{2}' ", whereCondition, p.ColName, p.FieldValue);
						}
					}
				}
				updateSql = string.Format(@"UPD INTO {0} set {1} where {2}", tableName, setValues, whereCondition);
				#endregion

				//updateSql = string.Format(@"UPD INTO {0} set {1} where RID = {2}", tableName, setValues, Edit_RID);


			}
			updateSql = updateSql.Replace("DMC_Extra", "{0}");

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Update By SQL");
			return updateSql;
		}

		private string updateByInlineQuery(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update By Inline Query");
			string rv = "";
			string apiUrl = "";

			string updateSql = getInlineUpdateSQL(fMaster, fParameters, Edit_RID, mSession);

			/*
            apiUrl = GetIntUrl_Ext(updateSql);
            int count = apiUrl.Get<int>();
            */

			apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
			SpExecute_Entity pObj2 = new SpExecute_Entity();
			pObj2.sp_name = updateSql;
			int count = apiUrl.PostAsync<int>(pObj2);



			rv = string.Format(@"{0} Rows Updated.", count);

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Update By Inline Query");
			return rv;
		}




		#endregion Update

		#region Delete
		public string doDelete(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			string rv = "";

			try
			{

				#region Execute Local Job before save

				string vsql = $@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'VALIDATE_DELETE'";
				DataTable vdt = getDataTable_Ext(vsql, DMC_DB);
				if (vdt.hasRow())
				{
					foreach (DataRow dr in vdt.Rows)
					{
						string vCode_job = "0";
						string vMsg_job = "";

						string Job_spName = dr["sp_name"].toString();
						string Job_id = dr["job_id"].toString();

						string values = getSPValues(fMaster, fParameters, Job_spName, "", "", "", mSession, ""); //Its also working
						vsql = string.Format(@"exec {0} {1}", Job_spName, values);

						DataTable dt_job_out = new DataTable();
						dt_job_out = getDataTable_Ext(vsql, fMaster);

						if (dt_job_out.hasRow())
						{
							vCode_job = dt_job_out.Rows[0]["vCode"].toString();
							vMsg_job = dt_job_out.Rows[0]["vMsg"].toString();

							if (vCode_job != "1")
							{
								rv = $@"{vCode_job}~Validation failed. Job({Job_id}) retrun error as >>{vMsg_job}";
								return rv;
							}
						}
						else
						{
							rv = $@"0~Validation failed. Job({Job_id}) does not return anything.";
						}
					}
				}


				#endregion



				if (fMaster.Del_Func_Name.isNullOrEmpty())
				{
					fMaster.AddConsoleLog($@"Starting DMC Default Delete Operation.");

					rv = _doDelete(fMaster, fParameters, Edit_RID, mSession);

					fMaster.AddConsoleLog($@"Ending DMC Default Delete Operation with result as >> {rv}");
				}
				else
				{



					/*

                    fMaster.AddConsoleLog($@"Starting Custome Delete Operation.");

                    AssemblyName assemblyName = new AssemblyName();

                    if (File.Exists(fMaster.DLL_Path))
                    {
                        assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                    }
                    else
                    {
                        Assembly currentAssem = Assembly.GetExecutingAssembly();
                        string currntPath = currentAssem.Location;
                        string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
                        var path = Path.Combine(dllPath, fMaster.DLL_Path);
                        assemblyName = AssemblyLoadContext.GetAssemblyName(path);
                    }
                    //var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                    var assembly = Assembly.Load(assemblyName);
                    var type = assembly.GetType(fMaster.Logic_Class);
                    object instance = Activator.CreateInstance(type);
                    MethodInfo method = type.GetMethod(fMaster.Del_Func_Name);
                    rv = (string)method.Invoke(instance, new object[] { fMaster, fParameters, Edit_RID });

                    */



					DMC_All_Class objInput = new DMC_All_Class();
					objInput.FormID = FormID;
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.Edit_RID = Edit_RID;
					objInput.ChargeVoucherInfo = "";
					objInput.MarginVoucherInfo = "";
					//objInput.paramValuesList = "";
					objInput.CommonVoucherInfo = "";
					objInput.mSession = mSession;
					objInput.OperationName = "DELETE";


					DMC_All_Class apiResponseObj = GetApiResponse_SAVE(objInput);


					//string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo,
					//string MarginVoucherInfo, List< FieldValues > ParamValuesList, string CommonVoucherInfo, MySession mSession

					/*
                    foreach (FormFields f in fParameters)
                    {
                        f.FieldValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldValue;
                        f.FieldDateValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldDateValue;
                        f.enableYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).enableYN;
                        f.VisibleYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).VisibleYN;
                    }

                    fMaster.lc_type_code = apiResponseObj.fMaster.lc_type_code;
                    fMaster.charge_voucher_opType = apiResponseObj.fMaster.charge_voucher_opType;
                    fMaster.margin_voucher_opType = apiResponseObj.fMaster.margin_voucher_opType;
                    fMaster.Save_Btn_VisibleYN = apiResponseObj.fMaster.Save_Btn_VisibleYN;
                    fMaster.Update_Btn_VisibleYN = apiResponseObj.fMaster.Update_Btn_VisibleYN;
                    fMaster.Delete_Btn_VisibleYN = apiResponseObj.fMaster.Delete_Btn_VisibleYN;
					fMaster.FormViewBag = apiResponseObj.fMaster.FormViewBag;
                    */

					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);

						fParametersSource.CopyPropertiesTo(f);

					}
					apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

					rv = apiResponseObj.RetrunMessageAfterSAVEOperation;








					fMaster.AddConsoleLog($@"Ending Custome Delete Operation with result as >> {rv}");




					/*
                     * commented at 30-05-2022
                        Below section has been commented at 30-05-2022 because of below resone

                        1. SAVE, UPDATE, DELETE must will use DB Transaction(Begin/commit/rollback). 
                            Its not possible to maintain DB transaction with Multiple sub routines.
                     */

					#region commented at 30-05-2022
					/*
                        Below section has been commented at 30-05-2022 because of below resone

                        1. SAVE, UPDATE, DELETE must will use DB Transaction(Begin/commit/rollback). 
                            Its not possible to maintain DB transaction with Multiple sub routines.

                    string sub_job_sql = $@"exec dwsp_delete_SubJob_By_FormID '{fMaster.FormID}'";
                    DataTable SubJob_Dt = getDataTable_Ext(sub_job_sql);
                    if (SubJob_Dt.hasRow())
                    {
                        // If Subroutine
                        string logic_type = SubJob_Dt.Rows[0]["logic_type"].toString();
                        if (logic_type == "SQL")
                        {

                        }
                        else
                        {
                            string DLL_Path = SubJob_Dt.Rows[0]["DLL_Path"].toString();
                            string Logic_Class = SubJob_Dt.Rows[0]["Logic_Class"].toString();
                            string Function_Name = SubJob_Dt.Rows[0]["Function_Name"].toString();

                            string dllPath = Path.GetFullPath(DLL_Path);

                            if (System.IO.File.Exists(dllPath))
                            {
                                Assembly dll = Assembly.LoadFrom(dllPath);
                                Type classType = dll.GetType(Logic_Class);
                                if (classType != null)
                                {
                                    var classInst = Activator.CreateInstance(classType);
                                    var dMethod = classType.GetMethod(Function_Name);

                                    if (dMethod != null)
                                    {
                                        //string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession

                                        var a = dMethod.GetParameters();
                                        object[] param = new object[a.Length];

                                        param[0] = FormID;
                                        param[1] = fMaster;
                                        param[2] = fParameters;
                                        param[3] = Edit_RID;
                                        param[4] = mSession;

                                        var res = (DMC_All_Class)dMethod.Invoke(classInst, param);

                                        if (res.vCode.isNullOrEmpty())
                                        {
                                            rv = "";
                                        }
                                        else
                                        {
                                            rv = $"{res.vCode}:{res.vMsg}";
                                        }


                                    }
                                }
                            }

                        }
                    }
                    else
                    {
                        var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                        var assembly = Assembly.Load(assemblyName);
                        var type = assembly.GetType(fMaster.Logic_Class);
                        object instance = Activator.CreateInstance(type);
                        MethodInfo method = type.GetMethod(fMaster.Del_Func_Name);
                        rv = (string)method.Invoke(instance, new object[] { fMaster, fParameters, Edit_RID });
                    }
                    */
					#endregion

				}

			}
			catch (Exception ex)
			{
				fMaster.AddConsoleLog($@"doDelete Error: {ex.Message}.");
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service doDelete Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"Execution With Error: {ex.Message}.");
				rv = ex.Message;

			}


			return rv;

		}


		private string _doDelete(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of _doDelete");

			string rv = "";
			string apiUrl = "";

			try
			{
				if (fMaster.ExtentionFormYN == "N")
				{

					string sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'DELETE'", fMaster.FormID);

					//apiUrl = GetApiUrl();
					//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
					////apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
					//SpExecute_Entity pObj2 = new SpExecute_Entity();
					//pObj2.sp_name = sql;
					//DataTable FormOperationDT = apiUrl.PostAsync<DataTable>(pObj2);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					DataTable FormOperationDT = getDataTable(sql);
					fMaster.AddConsoleLog("Query execute Successfully");


					string spName = "";
					if (FormOperationDT.hasRow())
					{
						spName = FormOperationDT.Rows[0]["sp_name"].toString();
					}

					if (spName.isNullOrEmpty() || spName == "INLINE")
					{
						rv = doDeleteByInlineSQL(fMaster, fParameters, Edit_RID);
					}
					else
					{
						rv = doDeleteBySP(fMaster, fParameters, Edit_RID, mSession);
					}
				}
				else
				{
					rv = _doDelete_Local(fMaster, fParameters, Edit_RID, mSession);
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service _doDelete Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"_doDelete Error: {ex.Message}.");
				rv = ex.Message;
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of _doDelete");
			return rv;
		}

		public string doDeleteByInlineSQL(FormMaster fMaster, List<FormFields> fParameters, string rid)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete By Inline SQL");

			string apiUrl = "";

			string rv = "";
			DataTable FormMasterDT = new DataTable();
			string DelSql = "";
			string UpdSql = "";
			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";


				string tableName = fMaster.TblName;


				#region Preperating Where condition

				List<FormPrimaryFields> pkFields = new List<FormPrimaryFields>();
				string tSql = string.Format(@"SELECT * FROM wv_FormPrimaryFields WHERE FormID = '{0}'", fMaster.FormID);

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//SpExecute_Entity pObj2 = new SpExecute_Entity();
				//pObj2.sp_name = tSql;
				//DataTable tDt = apiUrl.PostAsync<DataTable>(pObj2);

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(tSql.DoEncrypt_Log());
				DataTable tDt = getDataTable(tSql);
				fMaster.AddConsoleLog("Query execute Successfully");

				if (tDt.hasRow())
				{
					pkFields = tDt.ToConvetList<FormPrimaryFields>();
				}
				else
				{
					rv = "NO Primary Key Field Found to generate whare condition.";
					return rv;
				}
				List<FormFields> tFparameter = fParameters.Where(r => pkFields.Any(y => y.FieldIndex == r.FieldIndex)).ToList();

				string whereCondition = " 1 = 1 ";
				foreach (var p in tFparameter)
				{
					if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
					{
						if (p.FieldValue.isNullOrEmpty())
						{
							whereCondition = string.Format(@"{0} and {1} is null ", whereCondition, p.ColName);
						}
						else
						{
							whereCondition = string.Format(@"{0} and {1} = {2} ", whereCondition, p.ColName, p.FieldValue);
						}
					}
					else
					{
						if (p.FieldValue.isNullOrEmpty())
						{
							whereCondition = string.Format(@"{0} and {1} is null or {1} = '' ", whereCondition, p.ColName);
						}
						else
						{
							whereCondition = string.Format(@"{0} and {1} = '{2}' ", whereCondition, p.ColName, p.FieldValue);
						}
					}
				}
				#endregion

				string checkSql = string.Format(@"select count(*) from {0} where {1}", tableName, whereCondition);

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetScalerUrl_Ext");
				//SpExecute_Entity pObj3 = new SpExecute_Entity();
				//pObj3.sp_name = checkSql;
				//int Checkcount = apiUrl.PostAsync<int>(pObj3);

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(checkSql.DoEncrypt_Log());
				int Checkcount = getScalerValue(checkSql, fMaster.app_db_name).toInt32();
				fMaster.AddConsoleLog("Query execute Successfully");

				if (Checkcount > 1)
				{
					rv = string.Format(@"{0} records found with the condition configure in database. Multiple record delete is not possible. Operation Failed");
					return rv;
				}



				DelSql = string.Format(@"DEL INTO {0} where {1}", tableName, whereCondition);

				apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
				SpExecute_Entity pObj4 = new SpExecute_Entity();
				pObj4.sp_name = DelSql;
				int count = apiUrl.PostAsync<int>(pObj4);


				rv = string.Format(@"{0} Rows Deleted.", count);

				return rv;



			}

			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete By Inline SQL");

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Delete By Inline SQL");
			return rv;
		}

		public string doDeleteBySP(FormMaster fMaster, List<FormFields> fParameters, string rid, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete By SP");

			string rv = "";
			string vCode = "";
			string vMsg = "";
			string vRef_Id = "";


			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";
			string apiUrl = "";

			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";
				string tableName = fMaster.TblName;
				sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'DELETE'", fMaster.FormID);

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//SpExecute_Entity pObj2 = new SpExecute_Entity();
				//pObj2.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj2);

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				FormOperationDT = getDataTable(sql);
				fMaster.AddConsoleLog("Query execute Successfully");

				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();
				string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");

				insertSql = string.Format(@"exec {0} {1}", spName, values);

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = insertSql;
				//DataTable rvDT = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());
				DataTable rvDT = getDataTable_Ext(insertSql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");

				/* commented but working 16-08-2021
                if (rvDT.hasRow())
                {
                    foreach (DataColumn dc in rvDT.Columns)
                    {
                        rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
                    }
                }
                */

				if (rvDT.hasRow())
				{
					foreach (DataColumn dc in rvDT.Columns)
					{
						if (dc.ColumnName.toUpper() == "VCODE")
						{
							vCode = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VMSG")
						{
							vMsg = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VREF_ID")
						{
							vRef_Id = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}

						if (rv.isNullOrEmpty())
						{
							rv = string.Format(@"{0}:{1}", dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
						else
						{
							rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
					}
				}




			}


			if (!vRef_Id.isNullOrEmpty() && vCode == "1")
			{
				//executing Local Job
				deleteBySP_Local(fMaster, fParameters, mSession, vRef_Id);
			}



			if (vCode.isNullOrEmpty())
			{
				vCode = "0";
			}

			if (vMsg.isNullOrEmpty())
			{
				vMsg = " ";
			}


			if (rv.isNullOrEmpty())
			{
				rv = $"{vCode}~{vMsg}";
			}
			else
			{
				rv = $"{vCode}~{vMsg} >> {rv}";
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Delete By SP");

			return rv;

		}

		#endregion Delete

		//public Task<FormTrigger[]> getFormTriggers(string FormID, int parameterIndex, string inputedValue)
		//{
		//    string apiUrl = "";


		//    DataTable dt = new DataTable();

		//    List<FormTrigger> rvList = new List<FormTrigger>();

		//    try
		//    {
		//        rvList = _getFormTriggers(FormID, parameterIndex);

		//        foreach (FormTrigger ft in rvList)
		//        {
		//            string sql = "";
		//            sql = ft.AutoFill_Source;
		//            sql = string.Format(sql, inputedValue);

		//            /*
		//            apiUrl = GetTableUrl_Ext(sql);
		//            dt = apiUrl.Get<DataTable>();
		//            */

		//            //apiUrl = GetApiUrl();
		//            //apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
		//            ////apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
		//            //SpExecute_Entity pObj2 = new SpExecute_Entity();
		//            //pObj2.sp_name = sql;
		//            //dt = apiUrl.PostAsync<DataTable>(pObj2);

		//            dt = getDataTable(sql);

		//            ft.AutoFill_Source_DT = dt;
		//        }

		//    }
		//    catch (Exception ex)
		//    {
		//        rvList = new List<FormTrigger>();
		//    }


		//    return Task.FromResult(rvList.ToArray());

		//}

		private List<FormTrigger> _getFormTriggers(string formID, int parameterIndex)
		{
			string apiUrl = "";


			string sql = "";

			sql = string.Format(@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = {1} AND status = 1", formID, parameterIndex);

			/*
            apiUrl = GetTableUrl(sql);
            DataTable dt = Get<DataTable>(apiUrl);
            */

			//apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			////apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
			//SpExecute_Entity pObj2 = new SpExecute_Entity();
			//pObj2.sp_name = sql;
			//DataTable dt = apiUrl.PostAsync<DataTable>(pObj2);


			DataTable dt = getDataTable(sql);

			return dt.ToConvetList<FormTrigger>();
		}

		public string getParamValue(FormFields p)
		{
			string rv = "";
			try
			{
				string pValue = "";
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
						pValue = string.Format(@"{0}", p.FieldValue.toInt64().toString());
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
						pValue = string.Format(@"'{0}'", p.FieldValue);
					}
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
			catch (Exception ex)
			{
				rv = "";
			}





			return rv;
		}




		#region inline Query 
		//public Dictionary<string, string> getInlineInsertQuery(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, List<TableExtraColumns> ExtarCols)
		//{
		//    //List<string> rvList = new List<string>();

		//    Dictionary<string, string> rv = new Dictionary<string, string>();

		//    try
		//    {
		//        DataTable FormMasterDT = new DataTable();
		//        DataTable FormParameterDT = new DataTable();
		//        string insertSql = "";
		//        bool isError = false;
		//        string errorMessage = "";

		//        List<string> Tbls = fParameters.Select(r => r.TBL_NAME).Distinct().ToList();

		//        for (int i = 0; i < Tbls.Count; i++)
		//        {
		//            if (Tbls[i].isNullOrEmpty())
		//            {
		//                Tbls[i] = fMaster.TblName;
		//            }
		//        }


		//        foreach (string tbl in Tbls)
		//        {
		//            insertSql = "";
		//            string isValidUserInput = ValidUserInput(fMaster.FormID, fMaster, fParameters, Edit_RID, "", "", "INLINE");
		//            if (!string.IsNullOrWhiteSpace(fMaster.FormID) && isValidUserInput == "OK")
		//            {


		//                string apiUrl = GetApiUrl();
		//                apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, "101");

		//                FormParameterDT = Get<DataTable>(apiUrl);

		//                //apiUrl = GetTableUrl(sql);
		//                //DataTable dt = Get<DataTable>(apiUrl);


		//                //string tableName = fMaster.TblName;
		//                string tableName = tbl;

		//                string cols = "";
		//                string values = "";



		//                #region if Insert by Inline Query

		//                DataRow[] drs = FormParameterDT.Select(string.Format(@"TBL_NAME = '{0}'", tbl));

		//                //foreach (DataRow dr in FormParameterDT.Rows)
		//                foreach (DataRow dr in drs)
		//                {
		//                    string colName = dr["ColName"].toString();
		//                    string DefaultValues = dr["DefaultValues"].toString();
		//                    string Ref_Field_YN = dr["Ref_Field_YN"].toString();
		//                    string pValue = "";

		//                    if (DefaultValues == "tSysDate")
		//                    {
		//                        pValue = DateTime.Now.toString(); //.ToString("dd-MMM-yyyy");
		//                    }


		//                    if (string.IsNullOrWhiteSpace(cols))
		//                    {
		//                        cols = cols + colName;
		//                    }
		//                    else
		//                    {
		//                        cols = cols + "," + colName;
		//                    }

		//                    if (Ref_Field_YN == "Y")
		//                    {
		//                        pValue = fMaster.Ref_Field_Value;
		//                    }




		//                    foreach (FormFields p in fParameters.Where(r => r.TBL_NAME == tbl).ToList())
		//                    {
		//                        if (p.ColName == colName)
		//                        {
		//                            if (p.EncryptYN == "Y")
		//                            {
		//                                if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
		//                                {
		//                                    if (p.FieldDateValue == DateTime.MinValue)
		//                                    {
		//                                        pValue = "NULL";
		//                                    }
		//                                    else
		//                                    {
		//                                        pValue = p.FieldDateValue.ToString("dd-MMM-yyyy").ToEncrypt();
		//                                    }
		//                                }
		//                                else
		//                                {
		//                                    pValue = p.FieldValue.ToEncrypt();
		//                                }
		//                            }
		//                            else
		//                            {
		//                                if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
		//                                {
		//                                    //pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
		//                                    if (p.FieldDateValue == DateTime.MinValue)
		//                                    {
		//                                        pValue = "NULL";
		//                                    }
		//                                    else
		//                                    {
		//                                        pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
		//                                    }

		//                                }
		//                                else
		//                                {
		//                                    pValue = p.FieldValue;
		//                                }
		//                            }
		//                            break;
		//                        }
		//                    }





		//                    if (string.IsNullOrWhiteSpace(pValue))
		//                    {
		//                        pValue = "NULL";
		//                    }

		//                    if (string.IsNullOrWhiteSpace(values))
		//                    {
		//                        if (pValue == "NULL")
		//                        {
		//                            values = string.Format(@"{0} {1}", values, pValue);
		//                        }
		//                        else
		//                        {
		//                            values = string.Format(@"{0} '{1}'", values, pValue);
		//                        }
		//                    }
		//                    else
		//                    {

		//                        pValue = pValue.Replace("'", "''");

		//                        if (pValue == "NULL")
		//                        {
		//                            values = string.Format(@"{0}, {1}", values, pValue);
		//                        }
		//                        else
		//                        {
		//                            values = string.Format(@"{0}, '{1}'", values, pValue);
		//                        }
		//                    }

		//                }

		//                #endregion  if Insert by Inline Query



		//                string ColumnList = "";
		//                string valueList = "";
		//                if (ExtarCols != null && ExtarCols.Count > 0)
		//                {
		//                    foreach (TableExtraColumns t in ExtarCols)
		//                    {
		//                        if (t.TableName == tableName)
		//                        {
		//                            ColumnList = string.Format(@"{0},{1}", ColumnList, t.ColumnName);
		//                            if (t.SingleQuotationYN == "N")
		//                            {
		//                                valueList = string.Format(@"{0},{1}", valueList, t.Value);
		//                            }
		//                            else
		//                            {
		//                                valueList = string.Format(@"{0},'{1}'", valueList, t.Value);
		//                            }
		//                        }
		//                    }
		//                }



		//                if (ColumnList.toString().toTrim().isNullOrEmpty())
		//                {
		//                    insertSql = string.Format(@"INSERT INTO {0}( {1}) values({2})", tableName, cols, values);
		//                }
		//                else
		//                {
		//                    insertSql = string.Format(@"INSERT INTO {0}( {1} {3}) values({2} {4})", tableName, cols, values, ColumnList, valueList);
		//                }

		//            }
		//            else
		//            {
		//                isError = true;
		//                errorMessage = string.Format(@"Error occured to generate Insert Statement for the table ({0}). Error Message Is >> {1}", tbl, isValidUserInput);
		//            }

		//            rv.Add(tbl, insertSql);
		//        }

		//        if (isError)
		//        {
		//            rv.Add("Status", errorMessage);
		//        }
		//        else
		//        {
		//            rv.Add("Status", "OK");
		//        }

		//    }
		//    catch (Exception ex)
		//    {
		//        rv = new Dictionary<string, string>();
		//        rv.Add("Status", ex.Message);
		//    }

		//    return rv;
		//}


		//public string getInlineUpdateQuery(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID)
		//{
		//    string rv = "";
		//    DataTable FormMasterDT = new DataTable();
		//    DataTable FormParameterDT = new DataTable();
		//    string updateSql = "";


		//    if (!string.IsNullOrWhiteSpace(fMaster.FormID))
		//    {

		//        string apiUrl = GetApiUrl();
		//        apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, "101");

		//        FormParameterDT = Get<DataTable>(apiUrl);

		//        //apiUrl = GetTableUrl(sql);
		//        //DataTable dt = Get<DataTable>(apiUrl);

		//        string tableName = fMaster.TblName;

		//        Dictionary<string, string> pSet = new Dictionary<string, string>();

		//        foreach (DataRow dr in FormParameterDT.Rows)
		//        {
		//            string colName = dr["ColName"].toString();
		//            string DefaultValues = dr["DefaultValues"].toString();
		//            string pValue = "";

		//            if (DefaultValues == "tSysDate")
		//            {
		//                pValue = DateTime.Now.toString();//.ToString("dd-MMM-yyyy");
		//            }

		//            foreach (FormFields p in fParameters)
		//            {
		//                if (p.ColName == colName)
		//                {
		//                    if (p.EncryptYN == "Y")
		//                    {
		//                        if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
		//                        {
		//                            //pValue = p.FieldDateValue.ToString("dd-MMM-yyyy").ToEncrypt();
		//                            if (p.FieldDateValue == DateTime.MinValue)
		//                            {
		//                                pValue = "NULL";
		//                            }
		//                            else
		//                            {
		//                                pValue = p.FieldDateValue.ToString("dd-MMM-yyyy").ToEncrypt();
		//                            }

		//                        }
		//                        else
		//                        {
		//                            pValue = p.FieldValue.ToEncrypt();
		//                        }
		//                    }
		//                    else
		//                    {
		//                        if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
		//                        {
		//                            //pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
		//                            if (p.FieldDateValue == DateTime.MinValue)
		//                            {
		//                                pValue = "NULL";
		//                            }
		//                            else
		//                            {
		//                                pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
		//                            }

		//                        }
		//                        else
		//                        {
		//                            pValue = p.FieldValue;
		//                        }
		//                    }
		//                    break;
		//                }
		//            }




		//            if (string.IsNullOrWhiteSpace(pValue))
		//            {
		//                pValue = "NULL";
		//            }

		//            pSet.Add(colName, pValue);



		//        }

		//        string setValues = "";
		//        foreach (KeyValuePair<string, string> k in pSet)
		//        {
		//            string updateValue = k.Value;

		//            updateValue = updateValue.Replace("'", "''");

		//            if (k.Value == "NULL")
		//            {
		//                if (string.IsNullOrWhiteSpace(setValues))
		//                {
		//                    setValues = setValues + string.Format(@"{0} = {1}", k.Key, updateValue);
		//                }
		//                else
		//                {
		//                    setValues = setValues + string.Format(@",{0} = {1}", k.Key, updateValue);
		//                }
		//            }
		//            else
		//            {
		//                if (string.IsNullOrWhiteSpace(setValues))
		//                {
		//                    setValues = setValues + string.Format(@"{0} = '{1}'", k.Key, updateValue);
		//                }
		//                else
		//                {
		//                    setValues = setValues + string.Format(@",{0} = '{1}'", k.Key, updateValue);
		//                }

		//            }
		//        }

		//        #region Update without RID

		//        List<FormPrimaryFields> pkFields = new List<FormPrimaryFields>();
		//        string tSql = string.Format(@"SELECT * FROM wv_FormPrimaryFields WHERE FormID = '{0}'", fMaster.FormID);

		//        /*
		//        apiUrl = GetTableUrl(tSql);
		//        DataTable tDt = apiUrl.Get<DataTable>();
		//        */

		//        apiUrl = GetApiUrl();
		//        apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
		//        //apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
		//        SpExecute_Entity pObj2 = new SpExecute_Entity();
		//        pObj2.sp_name = tSql;
		//        DataTable tDt = apiUrl.PostAsync<DataTable>(pObj2);




		//        if (tDt.hasRow())
		//        {
		//            pkFields = tDt.ToConvetList<FormPrimaryFields>();
		//        }

		//        //List<FormFields> tFparameter = fParameters.Where(r => r.Update_Col_YN == "Y").ToList();
		//        //var filtered = listOfAllVenuses.Where(x => !listOfBlockedVenues.Any(y => y.VenueId == x.Id));

		//        List<FormFields> tFparameter = fParameters.Where(r => pkFields.Any(y => y.FieldIndex == r.FieldIndex)).ToList();

		//        string whereCondition = " 1 = 1 ";
		//        foreach (var p in tFparameter)
		//        {
		//            if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
		//            {
		//                if (p.FieldValue.isNullOrEmpty())
		//                {
		//                    whereCondition = string.Format(@"{0} and {1} is null ", whereCondition, p.ColName);
		//                }
		//                else
		//                {
		//                    whereCondition = string.Format(@"{0} and {1} = {2} ", whereCondition, p.ColName, p.FieldValue);
		//                }
		//            }
		//            else
		//            {
		//                if (p.FieldValue.isNullOrEmpty())
		//                {
		//                    whereCondition = string.Format(@"{0} and {1} is null or {1} = '' ", whereCondition, p.ColName);
		//                }
		//                else
		//                {
		//                    whereCondition = string.Format(@"{0} and {1} = '{2}' ", whereCondition, p.ColName, p.FieldValue);
		//                }
		//            }
		//        }

		//        updateSql = string.Format(@"UPDATE {0} set {1} DMC_Extra where {2}", tableName, setValues, whereCondition);
		//        #endregion


		//        //updateSql = string.Format(@"UPDATE {0} set {1} DMC_Extra where RID = {2}", tableName, setValues, Edit_RID);

		//    }
		//    updateSql = updateSql.Replace("DMC_Extra", "{0}");

		//    return updateSql;
		//}


		//public string getInlineDeleteSQL(FormMaster fMaster, List<FormFields> fParameters, string rid)
		//{
		//    string DelSql = "";

		//    List<FormPrimaryFields> pkFields = new List<FormPrimaryFields>();
		//    string tSql = string.Format(@"SELECT * FROM wv_FormPrimaryFields WHERE FormID = '{0}'", fMaster.FormID);

		//    /*
		//    string apiUrl = GetTableUrl(tSql);
		//    DataTable tDt = apiUrl.Get<DataTable>();
		//    */

		//    string apiUrl = GetApiUrl();
		//    apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
		//    //apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
		//    SpExecute_Entity pObj2 = new SpExecute_Entity();
		//    pObj2.sp_name = tSql;
		//    DataTable tDt = apiUrl.PostAsync<DataTable>(pObj2);



		//    if (tDt.hasRow())
		//    {
		//        pkFields = tDt.ToConvetList<FormPrimaryFields>();
		//    }

		//    //List<FormFields> tFparameter = fParameters.Where(r => r.Update_Col_YN == "Y").ToList();
		//    //var filtered = listOfAllVenuses.Where(x => !listOfBlockedVenues.Any(y => y.VenueId == x.Id));

		//    List<FormFields> tFparameter = fParameters.Where(r => pkFields.Any(y => y.FieldIndex == r.FieldIndex)).ToList();
		//    string whereCondition = " 1 = 1 ";
		//    foreach (var p in tFparameter)
		//    {
		//        if (p.FieldDataType.toUpper().In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
		//        {
		//            if (p.FieldValue.isNullOrEmpty())
		//            {
		//                whereCondition = string.Format(@"{0} and {1} is null ", whereCondition, p.ColName);
		//            }
		//            else
		//            {
		//                whereCondition = string.Format(@"{0} and {1} = {2} ", whereCondition, p.ColName, p.FieldValue);
		//            }
		//        }
		//        else
		//        {
		//            if (p.FieldValue.isNullOrEmpty())
		//            {
		//                whereCondition = string.Format(@"{0} and {1} is null or {1} = '' ", whereCondition, p.ColName);
		//            }
		//            else
		//            {
		//                whereCondition = string.Format(@"{0} and {1} = '{2}' ", whereCondition, p.ColName, p.FieldValue);
		//            }
		//        }
		//    }




		//    DelSql = string.Format(@"DEL INTO {0} where {1}", fMaster.TblName, whereCondition);



		//    return DelSql;
		//}


		#endregion


		public List<string> DoFind(string value, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
		{
			fMaster.AddConsoleLog($@"Starting Execute Find Operation From DMC Service");
			value = value.Replace(",", "^");
			List<string> rvList = new List<string>();
			string editRecord = "";
			rvList.Add("");
			string sql = "";

			List<FormFields> AllFields = new List<FormFields>();

			try
			{
				//string APP_DB = "APP_DB".getSettingsValue();
				//string DMC_DB = "DMC_DB".getSettingsValue();
				//string LOG_DB = "LOG_DB".getSettingsValue();
				//if (DMC_DB.isNullOrEmpty())
				//{
				//	DMC_DB = "SeegmaHMS";
				//}

				#region Clearing all textbox

				//foreach (FormFields p in fParameters)
				//{
				//    if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
				//    {
				//        p.FieldDateValue = new DateTime();
				//    }
				//    else
				//    {
				//        p.FieldValue = "";
				//    }

				//}

				#endregion

				fMaster.AddConsoleLog($@"Checking Find Function From DMC Service");
				if (fMaster.Find_Func_Name.isNullOrEmpty())
				{
					string QuerySource = "";
					FormTrigger ft = new FormTrigger();
					List<Form_AutoFill_Parameters> ddFilList = new List<Form_AutoFill_Parameters>();
					DataTable ffDt = new DataTable();
					DataTable dt = new DataTable();

					if (fMaster.ExtentionFormYN == "N")
					{
						sql =
							string.Format(
								@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = -1 and STATUS = 1",
								fMaster.FormID);// FieldIndex = -1 for Find and -2 for other operation
						fMaster.AddConsoleLog($@"Starting Execute Form Trigger From FX");
						fMaster.AddConsoleLog($@"Query Executing as: ");
						fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
						dt = getDataTable(sql);
						fMaster.AddConsoleLog($@"Successfully Execute Form Trigger From FX");
					}
					else
					{
						sql =
							string.Format(
								@"SELECT * FROM FX_FormTrigger WHERE FormID = '{0}' AND FieldIndex = -1 and STATUS = 1",
								fMaster.FormID);// FieldIndex = -1 for Find and -2 for other operation
						fMaster.AddConsoleLog($@"Starting Execute Form Trigger From Web");
						fMaster.AddConsoleLog($@"Query Executing as: ");
						fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
						dt = getDataTable_Ext(sql, DMC_DB);
						fMaster.AddConsoleLog($@"Successfully Execute Form Trigger From Web");
					}


					if (dt.hasRow())
					{
						ft = dt.ToConvetList<FormTrigger>().FirstOrDefault();
						QuerySource = ft.AutoFill_Source;


						if (fMaster.ExtentionFormYN == "N")
						{
							sql = string.Format(@"SELECT * FROM wv_Form_AutoFill_Parameters WHERE RID = '{0}'",
								ft.Trigger_ID);

							fMaster.AddConsoleLog($@"Starting Execute Form AutoFill From FX");
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
							dt = getDataTable(sql);
							fMaster.AddConsoleLog($@"Successfully Execute Form AutoFill From FX");
						}
						else
						{
							sql = string.Format(@"SELECT * FROM FX_Form_AutoFill_Parameters WHERE RID = '{0}'",
								ft.Trigger_ID);

							fMaster.AddConsoleLog($@"Starting Execute Form AutoFill From Web");
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
							dt = getDataTable_Ext(sql, DMC_DB);
							fMaster.AddConsoleLog($@"Successfully Execute Form AutoFill From Web");
						}



						if (dt.hasRow())
						{
							ddFilList = dt.ToConvetList<Form_AutoFill_Parameters>();

							if (ddFilList.Any(r => r.Value_Type == "FIELD"))
							{
								//DataTable allFiledsDt = wsp_getFormParameters4Input(fMaster, mSession);
								//AllFields = allFiledsDt.ToConvetList<FormFields>();

								AllFields = fParameters.DeepCopy();
							}


							string[] values = new string[15];
							int i = 0;
							sql = "";
							foreach (Form_AutoFill_Parameters ddf in ddFilList)
							{
								if (ddf.Value_Type == "INPUT")
								{
									ddf.Value = value;
								}

								if (ddf.Value_Type == "SESSION")
								{
									ddf.Value = mSession.getSessionValueByToken(mSession, ddf.Value_Keyword);
								}

								if (ddf.Value_Type == "STATIC")
								{
									ddf.Value = ddf.Value_Keyword;
								}

								if (ddf.Value_Type == "FIELD")
								{
									FormFields first = null;
									////foreach (var r in fParameters)
									//foreach (var r in AllFields)
									//{
									//    if (r.RID == ddf.Value_Keyword)
									//    {
									//        first = r;
									//        break;
									//    }
									//}

									first = AllFields.FirstOrDefault(r => r.RID == ddf.Value_Keyword);

									if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
									{
										ddf.Value = first.FieldDateValue.ToLocalTime().toDateTime().ToString("dd-MMM-yyyy");
									}
									else
									{
										ddf.Value = first.FieldValue;
									}
								}

								//values[i] = ddf.Value;
								//added at 24-06-2023
								if (ddf.Value.isNullOrEmpty())
								{
									values[i] = "";
								}
								else
								{
									values[i] = ddf.Value;
								}
								i += 1;

								if (editRecord.isNullOrEmpty())
								{
									editRecord = ddf.Value;
								}
								else
								{
									editRecord = string.Format(@"{0}~{1}", editRecord, ddf.Value);
								}
							}

							#region Prepare SQL

							if (ddFilList.Count == 1)
							{
								sql = string.Format(QuerySource, values[0]);
							}

							if (ddFilList.Count == 2)
							{
								sql = string.Format(QuerySource, values[0], values[1]);
							}

							if (ddFilList.Count == 3)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2]);
							}

							if (ddFilList.Count == 4)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3]);
							}

							if (ddFilList.Count == 5)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4]);
							}

							if (ddFilList.Count == 6)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5]);
							}

							if (ddFilList.Count == 7)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6]);
							}

							if (ddFilList.Count == 8)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7]);
							}

							if (ddFilList.Count == 9)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7], values[8]);
							}

							if (ddFilList.Count == 10)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7], values[8], values[9]);
							}

							if (ddFilList.Count == 11)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7], values[8], values[9], values[10]);
							}

							if (ddFilList.Count == 12)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7], values[8], values[9], values[10], values[11]);
							}

							if (ddFilList.Count == 13)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7], values[8], values[9], values[10], values[11],
									values[12]);
							}

							if (ddFilList.Count == 14)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7], values[8], values[9], values[10], values[11],
									values[12], values[13]);
							}

							if (ddFilList.Count == 15)
							{
								sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4],
									values[5], values[6], values[7], values[8], values[9], values[10], values[11],
									values[12], values[13], values[14]);
							}

							#endregion

							fMaster.AddConsoleLog($@"Starting Execute Find Query");
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
							ffDt = getDataTable_Ext(sql, fMaster);
							fMaster.AddConsoleLog($@"Successfully Execute Find Query");
						}
						else //if SP/Query does not has any parameter
						{
							fMaster.AddConsoleLog($@"Starting Execute Find Query with out Parameter");
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
							//ffDt = getDataTable_Ext(sql, fMaster);//Commented by zaman at 24-Sep-2024 query has no parameter.
							ffDt = getDataTable_Ext(QuerySource, fMaster);
							fMaster.AddConsoleLog($@"Successfully Execute Find Query with out Parameter");
						}



						if (fMaster.ExtentionFormYN == "N")
						{
							if (ffDt.hasRow())
							{
								if (ffDt.Columns.Count > 0)
								{
									//string localSql = $@"exec dwsp_get_local_values '{value}','{fMaster.FormID}'";

									if (fMaster.hasLocalValue_YN == "Y")//this condition added at 30-11-2023
									{
										string localSql = $@"SELECT * FROM FX_Form_LocalValues WHERE formid = '{fMaster.FormID}' AND ref_no = '{value}'";

										fMaster.AddConsoleLog($@"Starting Execute Get Local Values");
										fMaster.AddConsoleLog($@"Query Executing as: ");
										fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
										DataTable localValue_dt = getDataTable_Ext(localSql, fMaster);
										fMaster.AddConsoleLog($@"Successfully Execute Get Local Values");

										if (localValue_dt.hasRow())
										{
											var l_List = fParameters.Where(r => r.CoreFieldYN == "N").ToList();

											foreach (DataRow lr in localValue_dt.Rows)
											{
												string l_rid = lr["RID"].toString();
												string l_value = lr["f_value"].toString();
												foreach (var p in l_List)
												{
													if (l_rid == p.RID)
													{
														if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
														{
															//p.FieldDateValue = l_value.toDateTime().ToLocalTime();
															fParameters.FirstOrDefault(r => r.RID == p.RID).FieldDateValue = l_value.toDateTime().ToLocalTime();
														}
														else
														{
															//p.FieldValue = l_value.toString();
															fParameters.FirstOrDefault(r => r.RID == p.RID).FieldValue = l_value.toString();
														}

														//if (p.Control_Type == "DD")
														//{
														//    LoadDropDown(p, fMaster, fParameters, ParamValuesList);
														//}


														break;
													}
												}
											}
										}
									}

									foreach (DataColumn dc in ffDt.Columns)
									{
										var p = fParameters.FirstOrDefault(r => r.ColName.toUpper() == dc.ColumnName.toUpper() && r.CoreFieldYN == "Y");
										if (p != null)
										{
											if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
											{
												p.FieldDateValue = ffDt.Rows[0][dc.ColumnName].toDateTime().ToLocalTime();
											}
											else
											{
												p.FieldValue = ffDt.Rows[0][dc.ColumnName].toString();
											}

											//if (p.Control_Type == "DD")
											//{
											//    LoadDropDown(p, fMaster, fParameters, ParamValuesList);
											//}
										}
										else
										{
											List<FormFields> ppList = fParameters.Where(r => r.tbl_col_name.toUpper() == dc.ColumnName.toUpper() && r.CoreFieldYN == "Y").ToList();
											foreach (FormFields a in ppList)
											{
												if (a != null)
												{
													if (a.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
													{
														a.FieldDateValue = ffDt.Rows[0][dc.ColumnName].toDateTime().ToLocalTime();
													}
													else
													{
														a.FieldValue = ffDt.Rows[0][dc.ColumnName].toString();
													}
												}
											}
										}


										/* previous working code commented
                                  foreach (FormFields p in fParameters)
                                   {

                                       if (p.CoreFieldYN == "N")
                                       {
                                           continue;
                                       }
                                       else
                                       {
                                           if (p.ColName.toUpper() == dc.ColumnName.toUpper())
                                           {
                                               if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
                                               {
                                                   p.FieldDateValue = ffDt.Rows[0][dc.ColumnName].toDateTime().ToLocalTime();
                                               }
                                               else
                                               {
                                                   p.FieldValue = ffDt.Rows[0][dc.ColumnName].toString();
                                               }

                                               if (p.Control_Type == "DD")
                                               {
                                                   LoadDropDown(p, fMaster, fParameters, ParamValuesList);
                                               }

                                               break;
                                           }
                                       }



                                   }
                                       */



									}

									rvList[0] = editRecord;
								}
								else
								{
									rvList.Add("No record found.");
									return rvList;
								}



							}
							else
							{
								rvList.Add("No record found.");
								return rvList;
							}
						}
						else
						{
							foreach (DataColumn dc in ffDt.Columns)
							{
								var p = fParameters.FirstOrDefault(r => r.ColName.toUpper() == dc.ColumnName.toUpper() && r.CoreFieldYN == "N");
								if (p != null)
								{
									if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
									{
										p.FieldDateValue = ffDt.Rows[0][dc.ColumnName].toDateTime().ToLocalTime();
									}
									else
									{
										p.FieldValue = ffDt.Rows[0][dc.ColumnName].toString();
									}

									//if (p.Control_Type == "DD")
									//{
									//    LoadDropDown(p, fMaster, fParameters, ParamValuesList);
									//}
								}

								/*
                                foreach (FormFields p in fParameters)
                                {

                                    if (p.ColName.toUpper() == dc.ColumnName.toUpper())
                                    {
                                        if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
                                        {
                                            p.FieldDateValue = ffDt.Rows[0][dc.ColumnName].toDateTime().ToLocalTime();
                                        }
                                        else
                                        {
                                            p.FieldValue = ffDt.Rows[0][dc.ColumnName].toString();
                                        }
                                        if (p.Control_Type == "DD")
                                        {
                                            LoadDropDown(p, fMaster, fParameters, ParamValuesList);
                                        }
                                        break;
                                    }

                                }
                                */
							}

							rvList[0] = editRecord;

						}

					}
					else
					{
						rvList.Add("No Trigger Found for FIND operation");
						return rvList;
					}
				}
				else
				{
					/*
                    AssemblyName assemblyName = new AssemblyName();

                    if (File.Exists(fMaster.DLL_Path))
                    {
                        assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                    }
                    else
                    {
                        Assembly currentAssem = Assembly.GetExecutingAssembly();
                        string currntPath = currentAssem.Location;
                        string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
                        var path = Path.Combine(dllPath, fMaster.DLL_Path);
                        assemblyName = AssemblyLoadContext.GetAssemblyName(path);
                    }
                    //var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                    var assembly = Assembly.Load(assemblyName);
                    var type = assembly.GetType(fMaster.Logic_Class);
                    object instance = Activator.CreateInstance(type);
                    MethodInfo method = type.GetMethod(fMaster.Find_Func_Name);
                    string rvStr = (string)method.Invoke(instance, new object[] { value, fMaster, fParameters });
                    rvList.Add(rvStr);
                    */

					fMaster.AddConsoleLog($@"Starting Custome Find Operation with value as >> {value}");



					/* Commented at 05-08-2023

					AssemblyName assemblyName = new AssemblyName();

					if (File.Exists(fMaster.DLL_Path))
					{
						assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
					}
					else
					{
						Assembly currentAssem = Assembly.GetExecutingAssembly();
						string currntPath = currentAssem.Location;
						string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
						var path = Path.Combine(dllPath, fMaster.DLL_Path);
						assemblyName = AssemblyLoadContext.GetAssemblyName(path);
					}
					//var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
					var assembly = Assembly.Load(assemblyName);
					var type = assembly.GetType(fMaster.Logic_Class);
					object instance = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod(fMaster.Find_Func_Name);
					//string value, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList
					rvList = (List<string>)method.Invoke(instance, new object[] { value, fMaster, fParameters, mSession, ParamValuesList });


					*/


					DMC_All_Class objInput = new DMC_All_Class();
					objInput.FormID = fMaster.FormID;
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.Edit_RID = "";
					objInput.ChargeVoucherInfo = "";
					objInput.MarginVoucherInfo = "";
					objInput.paramValuesList = ParamValuesList;
					objInput.CommonVoucherInfo = "";
					objInput.mSession = mSession;
					objInput.OperationName = "DOFIND";
					objInput.DoFind_Text = value;


					DMC_All_Class apiResponseObj = GetApiResponse_SAVE(objInput);

					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);
						fParametersSource.CopyPropertiesTo(f);
					}
					apiResponseObj.fMaster.CopyPropertiesTo(fMaster);
					ParamValuesList.Clear();
					foreach (FieldValues f in apiResponseObj.paramValuesList)
					{
						ParamValuesList.Add(f);
					}
					rvList = apiResponseObj.DoFind_ReturnMessageList;


					apiResponseObj.DoFind_Text.CopyPropertiesTo(value);



					fMaster.AddConsoleLog($@"Ending Custome Save Operation with result as >> {rvList}");

				}


				#region Local jobs

				if (fMaster.hasDoFind_LocalJobs_YN == "Y")//this condition added at 30-11-2023
				{
					string Fsql = "";

					string tableName = fMaster.TblName;

					Fsql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = 'DOFIND'",
						fMaster.FormID);

					fMaster.AddConsoleLog($@"Starting Execute Local jobs");
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");

					DataTable jobList_DT = getDataTable_Ext(Fsql, DMC_DB);
					fMaster.AddConsoleLog($@"Successfully Execute Local jobs");

					if (jobList_DT.hasRow())
					{
						foreach (DataRow dr in jobList_DT.Rows)
						{
							string spName = "";
							spName = dr["sp_name"].toString();

							string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, $"LOCAL_JOB_SP~{value}");
							Fsql = string.Format(@"exec {0} {1}", spName, values);

							fMaster.AddConsoleLog($@"Starting Execute Find Local Data with Job SP");
							fMaster.AddConsoleLog($@"Query Executing as: ");
							fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
							DataTable rvDT = getDataTable_Ext(Fsql, fMaster);
							fMaster.AddConsoleLog($@"Successfully Execute Find Local Data with Job SP");

							if (rvDT.hasRow())
							{
								if (rvDT.Columns.Count > 0)
								{
									foreach (DataColumn dc in rvDT.Columns)
									{
										if (!rvDT.Rows[0][dc.ColumnName].toString().isNullOrEmpty())
										{
											foreach (FormFields p in fParameters)
											{
												if (p.ColName.toUpper() == dc.ColumnName.toUpper())
												{
													if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
													{
														p.FieldDateValue = rvDT.Rows[0][dc.ColumnName].toDateTime().ToLocalTime();
													}
													else
													{
														p.FieldValue = rvDT.Rows[0][dc.ColumnName].toString();
													}

													break;
												}
											}
										}
									}
								}


							} // rvDT.hasRow()



						}//foreach (DataRow dr in jobList_DT.Rows)


					}//if (jobList_DT.hasRow())
				}

				#endregion




				//string typesql = $@"exec dwsp_get_Fmaster_LcType_Code '{value}','{fMaster.FormID}'";


				string typesql = "";
				if (mSession.appSettings.ApplicationType == "FX")
				{
					typesql = $@"exec dwsp_get_Fmaster_LcType_Code '{value}','{fMaster.FormID}'";
					fMaster.AddConsoleLog($@"Starting Execute get Lc Type");
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");

					DataTable lcType_DT = getDataTable_Ext(typesql, fMaster);
					fMaster.AddConsoleLog($@"Successfully Execute get Lc Type");
					if (lcType_DT.hasRow())
					{
						fMaster.lc_type_code = lcType_DT.Rows[0]["lc_type_code"].toString();
					}

				}







				#region after Do Find ( DoFind ) Sub Job

				//sql = $@"exec dwsp_get_DoFind_SubJobs '{fMaster.FormID}'";

				//-- if value of sort_order is Zero or negetive then those job treat as inactive jobs

				if (fMaster.hasDoFind_SubJobs_YN == "Y")
				{
					if (mSession.appSettings.DatabaseType.toUpper() == "ORACLE")
					{
						sql = $@"SELECT * FROM {DMC_DB}.Form_Operation_sub_job 
	                    WHERE FormID = '{fMaster.FormID}' 
	                    AND FormOperation = 'DOFIND'
	                    AND sort_order > 0";
					}
					else
					{
						sql = $@"SELECT * FROM {DMC_DB}.dbo.Form_Operation_sub_job 
	                    WHERE FormID = '{fMaster.FormID}' 
	                    AND FormOperation = 'DOFIND'
	                    AND sort_order > 0";
					}



					fMaster.AddConsoleLog($@"Starting Execute get DoFind Sub Jobs");
					fMaster.AddConsoleLog($@"Query Executing as: ");
					fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
					DataTable SubJob_Dt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog($@"Successfully Execute get Do Find Sub Jobs");
					if (SubJob_Dt.hasRow())
					{
						foreach (DataRow subDr in SubJob_Dt.Rows)
						{
							string logic_type = subDr["logic_type"].toString();

							if (logic_type == "SQL")
							{
								//If Logic Type SQL
								string sp_name = subDr["sp_name"].toString();


								sql = $@"exec {sp_name} '{fMaster.FormID}'";

								fMaster.AddConsoleLog($@"Starting Execute Do Find Sub Jobs SP");
								fMaster.AddConsoleLog($@"Query Executing as: ");
								fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
								DataTable sub_ruteen_dt = getDataTable_Ext(sql, fMaster);
								fMaster.AddConsoleLog($@"Successfully Execute Do Find Sub Jobs SP");
								if (sub_ruteen_dt.hasRow())
								{
									if (sub_ruteen_dt.Columns.Contains("VCODE"))
									{
										string sub_ruteen_vCode = sub_ruteen_dt.Rows[0]["vCode"].toString();
										string sub_ruteen_vMsg = sub_ruteen_dt.Rows[0]["vMsg"].toString();

										//fMaster.vCode = sub_ruteen_vCode;
										//fMaster.vMsg = sub_ruteen_vMsg;


										//if (sub_ruteen_vCode.isNullOrEmpty())
										//{
										//    rv = "";
										//}
										//else
										//{
										//    rv = $"{sub_ruteen_vCode}:{sub_ruteen_vMsg}";
										//}

										//return rv;

									}
									else
									{
										bool NeedClearDropDown = true;

										foreach (DataRow dr in sub_ruteen_dt.Rows)
										{
											string rid = dr["RID"].toString();
											string property_name = dr["property_name"].toString();
											string field_value = dr["field_value"].toString();

											if (property_name == "DD")
											{
												if (NeedClearDropDown)
												{
													NeedClearDropDown = false;
													ParamValuesList.RemoveAll(x => x.RID == rid);
												}
												FieldValues fv = new FieldValues();
												fv.RID = rid;
												fv.DataText = dr["DataText"].toString();
												fv.DataValue = dr["DataValue"].toString();
												ParamValuesList.Add(fv);
											}
											else
											{
												#region Setting FieldValue

												if (property_name == "FieldCaption")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption = field_value;
												}
												else if (property_name == "FieldCaption_Islamic")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption_Islamic = field_value;
												}
												else if (property_name == "FieldDataType")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType = field_value;
												}
												else if (property_name == "FieldDataTypeLength")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldDataTypeLength = field_value.toInt32();
												}
												else if (property_name == "LengthAfterDecimal")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).LengthAfterDecimal = field_value.toInt32();
												}
												else if (property_name == "enableYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).enableYN = field_value;
												}
												//else if (property_name == "SessionValueToken")
												//{
												//    fParameters.SingleOrDefault(r => r.RID == rid).SessionValueToken = field_value;
												//}
												else if (property_name == "CheckValueYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).CheckValueYN = field_value;
												}
												//else if (property_name == "ColName")
												//{
												//    fParameters.SingleOrDefault(r => r.RID == rid).ColName = field_value;
												//}
												else if (property_name == "VisibleYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).VisibleYN = field_value;
												}
												else if (property_name == "DefaultValues")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).DefaultValues = field_value;
												}
												else if (property_name == "UniqueYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).UniqueYN = field_value;
												}
												else if (property_name == "NullYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).NullYN = field_value;
												}
												else if (property_name == "FindYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FindYN = field_value;
												}
												else if (property_name == "AutoCompleteTable")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteTable = field_value;
												}
												else if (property_name == "AutoCompleteColumn")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteColumn = field_value;
												}
												else if (property_name == "AutoCompleteMultiSelectYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteMultiSelectYN = field_value;
												}
												else if (property_name == "AutoCompleteEnableFilterYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteEnableFilterYN = field_value;
												}
												else if (property_name == "EncryptYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).EncryptYN = field_value;
												}
												else if (property_name == "ShowReportYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).ShowReportYN = field_value;
												}
												else if (property_name == "Ref_Field_YN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Ref_Field_YN = field_value;
												}
												else if (property_name == "SortOrder")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).SortOrder = field_value.toInt32();
												}
												else if (property_name == "TabID")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).TabID = field_value.toInt32();
												}
												else if (property_name == "AutoCompleteQuery")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteQuery = field_value;
												}
												else if (property_name == "Change_Event_YN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Change_Event_YN = field_value;
												}
												else if (property_name == "Update_Col_YN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Update_Col_YN = field_value;
												}
												else if (property_name == "TBL_NAME")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).TBL_NAME = field_value;
												}
												else if (property_name == "Find_Query")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Find_Query = field_value;
												}
												else if (property_name == "Left_Right")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Left_Right = field_value;
												}
												else if (property_name == "Control_Type")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Control_Type = field_value;
												}
												else if (property_name == "btn_excelYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).btn_excelYN = field_value;
												}
												//else if (property_name == "tbl_col_name")
												//{
												//    fParameters.SingleOrDefault(r => r.RID == rid).tbl_col_name = field_value;
												//}
												else if (property_name == "Field_Value")
												{
													if (fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
													{
														try
														{
															fParameters.SingleOrDefault(r => r.RID == rid).FieldDateValue = field_value.toDateTime();
														}
														catch (Exception ex)
														{
															fMaster.AddConsoleLog($@"DoFind setting Field_Value block Error: {ex.Message}.");
														}
													}
													else
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldValue = field_value;
													}
												}
												else if (property_name == "FieldValue_Lable")
												{
													string s = onValueChanged(fParameters.SingleOrDefault(r => r.RID == rid), fParameters, fMaster, ParamValuesList, "", "", mSession);
												}
												#endregion
											}

										}

									}
								}
								else
								{
									// do nothing
								}



							}

						}
					}

				}


				#endregion after Do Find ( DoFind ) Sub Job



				foreach (var a in fParameters)
				{
					if (a.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
					{
						DateTime dateValue = a.FieldDateValue.toDateTime();
						a.old_value = dateValue.Year < 1950 ? "" : dateValue.ToString("dd-MMM-yyyy");
					}
					else
					{
						a.old_value = a.FieldValue;
					}

					if (a.Control_Type.In("CUS", "GLNO", "ACNO", "GLNO_ACNO", "USER_CODE", "ATYPECODE", "ACNO_OWN", "BRANCHCODE", "RM", "LCNO", "BIC_CODE"))
					{
						// Comment By Shafaet 22-Dec_2024 
						//string rvLossFocus = onValueChanged(a, fParameters, fMaster, ParamValuesList, "", "", mSession);

						string rv_Control_Msg = DoControlLossFocus(a, fParameters, fMaster, ParamValuesList);
					}


				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service DoFind Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"DoFind Error: {ex.Message}.");
				rvList.Add(ex.Message);
			}


			if (fMaster.hasModifyField_YN == "Y")
			{
				if (rvList.Count == 1)
				{
					List<FormFields> modifyFieldList = getAllowedFieldsForModify(fMaster, fParameters);
					if (modifyFieldList != null && modifyFieldList.Count > 0)
					{
						fMaster.showModifyIcon_YN = "Y";
						fMaster.showModifyApplyIcon_YN = "N";
					}
					else
					{
						fMaster.showModifyIcon_YN = "N";
						fMaster.showModifyApplyIcon_YN = "N";
					}
				}
			}

			fMaster.AddConsoleLog($@"Successfully Find Function From DMC Service");
			return rvList;
		}

		//public string onValueChanged(ref FormFields p, ref List<FormFields> fParameters, ref FormMaster fMaster, ref List<FieldValues> ParamValuesList, ref string vCode, ref string vMsg)
		//{
		//    string rv = "";

		//    try
		//    {
		//        #region Working but commented

		//        if (!fMaster.Lost_Focus_Func_Name.isNullOrEmpty())
		//        {
		//            var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
		//            var assembly = Assembly.Load(assemblyName);
		//            var type = assembly.GetType(fMaster.Logic_Class);
		//            object instance = Activator.CreateInstance(type);
		//            MethodInfo method = type.GetMethod(fMaster.Lost_Focus_Func_Name);
		//            var res = (DMC_All_Class)method.Invoke(instance, new object[] { p, fParameters, fMaster, ParamValuesList, vCode, vMsg });

		//            p = res.Fields;
		//            fParameters = res.Fields_List;
		//            fMaster = res.fMaster;
		//            ParamValuesList = res.paramValuesList;
		//            vCode = res.vCode;
		//            vMsg = res.vMsg;

		//        }


		//        #endregion

		//        //var a = new LC_Service().onValueChanged(ref p, ref fParameters, ref fMaster, ref ParamValuesList, ref vCode, ref vMsg);

		//    }
		//    catch (Exception ex)
		//    {
		//        throw ex;
		//    }



		//    return rv;
		//}

		public string onValueChanged(FormFields p, List<FormFields> fParameters, FormMaster fMaster, List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
		{
			p.LossFocus_UserDefinePopup_ShowYN = "N";
			p.UserDefinePopupAttribute = new ShowConfirmationDialogModal_Entity();

			fMaster.AddConsoleLog($@"Loss Focus Event has been triggered by field {p.FieldCaption}({p.RID})");

			if (fMaster.ConsoleWithDataYN == "Y")
			{
				fMaster.AddConsoleLog($@"Loss Focus Event Executing with following data");
				fMaster.AddConsoleLog("====================Data Collection Start=====================");
				fMaster.AddConsoleLog($@"FormFields p >> {JsonConvert.SerializeObject(p)}");
				fMaster.AddConsoleLog($@"List<FormFields> fParameters >> {JsonConvert.SerializeObject(fParameters)}");
				fMaster.AddConsoleLog($@"FormMaster fMaster >> {JsonConvert.SerializeObject(fMaster)}");
				fMaster.AddConsoleLog($@"List<FieldValues> ParamValuesList >> {JsonConvert.SerializeObject(ParamValuesList)}");
				fMaster.AddConsoleLog($@"string vCode >> {vCode}");
				fMaster.AddConsoleLog($@"string vMsg >> {vMsg}");
				fMaster.AddConsoleLog($@"MySession mSession >> {mSession}");
				fMaster.AddConsoleLog($@"Value collection complete");
				fMaster.AddConsoleLog("====================Data Collection End=====================");
			}



			string sql = "";
			DMC_All_Class API_res = new DMC_All_Class();

			if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
			{
				fMaster.AddConsoleLog($@"On Change Event Initiated for the field {p.FieldCaption}({p.RID}) with value ({p.FieldDateValue.ToString("dd-MMM-yyyy")})");
			}
			else
			{
				fMaster.AddConsoleLog($@"On Change Event Initiated for the field {p.FieldCaption}({p.RID}) with value ({p.FieldValue})");
			}

			string rv = "";

			string QuerySource = "";
			string triggerID = "";
			DataTable rvDt = new DataTable();

			try
			{
				string fileNameRid = "";
				if (!p.FieldValue.isNullOrEmpty())
				{
					string TempFile_Name_sql = $@"SELECT Form_Id, Temp_file_name_rid FROM FX_Form_TempFile_Name_RID WHERE Form_Id = '{fMaster.FormID}'";

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(TempFile_Name_sql.DoEncrypt_Log());
					DataTable TempFile_Name_dt = getDataTable_Ext(TempFile_Name_sql, DMC_DB);
					fMaster.AddConsoleLog("Query execute Successfully");
					if (TempFile_Name_dt.hasRow())
					{
						fileNameRid = TempFile_Name_dt.Rows[0]["Temp_file_name_rid"].toString();
					}
				}

				// fill partial saving data
				if (p.RID == fileNameRid)
				{
					string tempValueSql = "";
					tempValueSql = $@"select * from FX_Form_Partial_Save_Info WHERE temp_file_name = '{p.FieldValue}' 
                                        AND user_code = {fMaster.mSession.CurrentUser.user_code}  AND form_id = '{fMaster.FormID}'";

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(tempValueSql.DoEncrypt_Log());
					DataTable tempValueDt = getDataTable_Ext(tempValueSql, DMC_DB);
					fMaster.AddConsoleLog("Query execute Successfully");
					if (tempValueDt.hasRow())
					{
						foreach (DataRow r in tempValueDt.Rows)
						{
							string rid = r["rid"].toString();
							string f_value = r["f_value"].toString();

							if (fParameters.FirstOrDefault(x => x.RID == rid).FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
							{
								try
								{
									if (f_value.isNullOrEmpty())
									{
										fParameters.FirstOrDefault(x => x.RID == rid).FieldDateValue = DateTime.MinValue;
										fParameters.FirstOrDefault(x => x.RID == rid).FieldValue = "";
									}
									else
									{
										fParameters.FirstOrDefault(x => x.RID == rid).FieldDateValue = f_value.toDateTime();
									}
								}
								catch (Exception ex)
								{
									//Do nothing...
								}
							}
							else
							{
								fParameters.FirstOrDefault(x => x.RID == rid).FieldValue = f_value;
							}
						}
					}
				}
				else
				{
					//if not partial saving data

					#region previous working code commented by 26-Dec-2024

					//if (p.Control_Type == "CUS")
					//{
					//    #region for validate Custmer Field

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable cusDt = new FB_Common_Validation().ValidateCustomer(p.FieldValue, fMaster, fParameters);
					//    if (cusDt.hasRow())
					//    {
					//        string vCode_cus = cusDt.Rows[0]["vCode"].toString();
					//        string vMsg_cus = cusDt.Rows[0]["vMsg"].toString();
					//        if (vCode_cus == "1")
					//        {
					//            string lableValue = cusDt.Rows[0]["sub_head_name"].toString();
					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_cus}~{vMsg_cus}";
					//            return rv;
					//        }
					//    }


					//    #endregion for validate Custmer Field
					//}

					//if (p.Control_Type == "GLNO")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable glDt = new FB_Common_Validation().ValidateGLAccountNo(p.FieldValue, fMaster, fParameters);
					//    if (glDt.hasRow())
					//    {
					//        string vCode_gl = glDt.Rows[0]["vCode"].toString();
					//        string vMsg_gl = glDt.Rows[0]["vMsg"].toString();
					//        if (vCode_gl == "1")
					//        {
					//            string lableValue = glDt.Rows[0]["account_name"].toString();
					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_gl}~{vMsg_gl}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "ACNO")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable glDt = new FB_Common_Validation().ValidateCustomerAccountNo(p.FieldValue, fMaster, fParameters);
					//    if (glDt.hasRow())
					//    {
					//        string vCode_gl = glDt.Rows[0]["vCode"].toString();
					//        string vMsg_gl = glDt.Rows[0]["vMsg"].toString();
					//        if (vCode_gl == "1")
					//        {
					//            string lableValue = glDt.Rows[0]["acname"].toString();
					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_gl}~{vMsg_gl}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "CUS_ACNO")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().ValidateCustomer_Or_AccountNo(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            string InfoType = resDt.Rows[0]["InfoType"].toString();

					//            if (InfoType == "CUS")
					//            {
					//                string lableValue = resDt.Rows[0]["sub_head_name"].toString();
					//                fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//            }
					//            else if (InfoType == "ACNO")
					//            {
					//                string lableValue = resDt.Rows[0]["acname"].toString();
					//                fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//            }
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "GLNO_ACNO")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().ValidateGL_Or_AccountNo(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            string InfoType = resDt.Rows[0]["InfoType"].toString();

					//            if (InfoType == "GLNO")
					//            {
					//                string lableValue = resDt.Rows[0]["account_name"].toString();
					//                fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//            }
					//            else if (InfoType == "ACNO")
					//            {
					//                string lableValue = resDt.Rows[0]["acname"].toString();
					//                fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//            }
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "USER_CODE")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().Validate_UserCode(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            string username = resDt.Rows[0]["username"].toString();
					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = username;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "DIGIT")
					//{
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().Validate_UserInputAsNumber(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res != "1")
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "ATYPECODE")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().Validate_ATYPECODE(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            string glhead = resDt.Rows[0]["glhead"].toString();
					//            string CloseYN = resDt.Rows[0]["CloseYN"].toString();
					//            string fullText = "";
					//            if (CloseYN == "Y")
					//            {
					//                fullText = $@"{glhead} >> <span style=""color:red;"">CLOSED</span>";
					//            }
					//            else
					//            {
					//                fullText = $@"{glhead}";
					//            }

					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "ACNO_OWN")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().ValidateAccountNo_OwnBranchOnly(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            //string InfoType = resDt.Rows[0]["InfoType"].toString();

					//            string lableValue = resDt.Rows[0]["acname"].toString();
					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "BRANCHCODE")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().Validate_BRANCHCODE(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            string pub_bank_branch = resDt.Rows[0]["pub_bank_branch"].toString();
					//            string fullText = $@"{pub_bank_branch}";

					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}

					//if (p.Control_Type == "RM")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().Validate_RM(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            string rm_name = resDt.Rows[0]["rm_name"].toString();
					//            string fullText = $@"{rm_name}";

					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}
					//if (p.Control_Type == "LCNO")
					//{

					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
					//    fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

					//    DataTable resDt = new FB_Common_Validation().Validate_LCNo(p.FieldValue, fMaster, fParameters);
					//    if (resDt.hasRow())
					//    {
					//        string vCode_res = resDt.Rows[0]["vCode"].toString();
					//        string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					//        if (vCode_res == "1")
					//        {
					//            string lcLable_Text = resDt.Rows[0]["lclabelValue"].toString();
					//            string fullText = $@"{lcLable_Text}";

					//            fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					//        }
					//        else
					//        {
					//            rv = $@"{vCode_res}~{vMsg_res}";
					//            return rv;
					//        }
					//    }


					//}


					#endregion previous working code commented by 26-Dec-2024

					if (!p.Control_Type.isNullOrEmpty())
					{
						string rv_Control_Msg = DoControlLossFocus(p, fParameters, fMaster, ParamValuesList);


						if (rv_Control_Msg != "1")
						{
							rv = rv_Control_Msg;
							return rv;
						}

					}

					#region Label Value

					fMaster.AddConsoleLog($@"Starting getting Label Value");

					try
					{
						if (p.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
						{
							#region Label value date field

							if (p.FieldDateValue.isNullOrEmpty() || p.FieldDateValue == DateTime.MinValue || p.FieldDateValue.Year < 1950)
							{
								fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
							}
							else
							{
								sql =
									string.Format(
										@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = {1} AND Trigger_Type = 'LABELVALUE'",
										p.FormID, p.FieldIndex);
								fMaster.AddConsoleLog($@"executing query as");
								fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");

								DataTable dt = getDataTable(sql);

								fMaster.AddConsoleLog($@"Query executed successfully");

								if (dt.hasRow())
								{
									fMaster.AddConsoleLog($@"Query return {dt.Rows.Count} rows.");

									QuerySource = dt.Rows[0]["AutoFill_Source"].toString();
									triggerID = dt.Rows[0]["Trigger_ID"].toString();
								}

								if (!QuerySource.isNullOrEmpty())
								{
									dt = new DataTable();
									string tSql = string.Format(@"SELECT * FROM wv_Form_AutoFill_Parameters WHERE RID = '{0}'",
										triggerID);
									fMaster.AddConsoleLog($@"going to execute query as.");
									fMaster.AddConsoleLog($@"{tSql.DoEncrypt_Log()}");


									dt = getDataTable(tSql);
									fMaster.AddConsoleLog($@"Query executed successfully.");

									if (dt.hasRow())
									{
										fMaster.AddConsoleLog($@"Query retured {dt.Rows.Count} rows.");
										string[] values = new string[15];
										List<Form_AutoFill_Parameters> afpList = new List<Form_AutoFill_Parameters>();
										afpList = dt.ToConvetList<Form_AutoFill_Parameters>();

										#region getting querySource and parameter value

										int i = 0;
										foreach (Form_AutoFill_Parameters afp in afpList)
										{
											fMaster.AddConsoleLog($@"Loop started for parameter values");

											if (afp.Value_Type == "SESSION")
											{
												string paraValue = mSession.getSessionValueByToken(mSession, afp.Value_Keyword);
												afp.Value = paraValue;
												fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (SESSION) and Value Keyword is ({afp.Value_Keyword}) and Value as ({paraValue})");
											}

											if (afp.Value_Type == "INPUT")
											{

												//afp.Value = p.FieldValue;

												if (p.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
												{
													afp.Value = p.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
													fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (INPUT) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
												}
												else
												{
													afp.Value = p.FieldValue;
													fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (INPUT) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
												}

											}

											if (afp.Value_Type == "STATIC")
											{
												afp.Value = afp.Value_Keyword;
												fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (STATIC) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
											}

											if (afp.Value_Type == "FIELD")
											{
												FormFields first = null;
												foreach (var r in fParameters)
												{
													if (r.RID == afp.Value_Keyword)
													{
														first = r;
														break;
													}
												}

												if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
												{
													afp.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
												}
												else
												{
													afp.Value = first.FieldValue;
												}

												fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (FIELD) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
											}

											//values[i] = afp.Value;
											//added at 24-06-2023
											if (afp.Value.isNullOrEmpty())
											{
												values[i] = "";
											}
											else
											{
												values[i] = afp.Value;
											}
											i += 1;
										}

										#endregion

										#region Prepare SQL

										if (afpList.Count == 1)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"));
										}

										if (afpList.Count == 2)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
										}

										if (afpList.Count == 3)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
										}

										if (afpList.Count == 4)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
										}

										if (afpList.Count == 5)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
										}

										if (afpList.Count == 6)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"));
										}

										if (afpList.Count == 7)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
										}

										if (afpList.Count == 8)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
										}

										if (afpList.Count == 9)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
										}

										if (afpList.Count == 10)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
										}

										if (afpList.Count == 11)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
										}

										if (afpList.Count == 12)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^").Replace(",", "^"));
										}

										if (afpList.Count == 13)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"));
										}

										if (afpList.Count == 14)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
										}

										if (afpList.Count == 15)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
										}

										#endregion

										fMaster.AddConsoleLog($@"Going to execute query as.");
										fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");


										rvDt = getDataTable_Ext(sql, fMaster);
										fMaster.AddConsoleLog($@"Query execution successfull.");
										if (rvDt.hasRow())
										{
											fMaster.AddConsoleLog($@"Query returned {rvDt.Rows.Count} rows");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = rvDt.Rows[0][0].toString();
											fMaster.AddConsoleLog($@"Lable value return as {rvDt.Rows[0][0].toString()}");
											if (rvDt.Columns.Count > 1)
											{
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = rvDt.Rows[0][1].toString();
												fMaster.AddConsoleLog($@"Lable Reference as {rvDt.Rows[0][1].toString()}");
											}


										}
										else
										{
											fMaster.AddConsoleLog($@"Query does not returned any rows");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
										}
									}
									else
									{
										fMaster.AddConsoleLog($@"Query does not retured any rows. Query does not has any parameter");

										string inputValue = "";
										if (p.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
										{
											inputValue = p.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
										}
										else
										{
											inputValue = p.FieldValue;
										}

										fMaster.AddConsoleLog($@"Going to execute Query as");

										sql = string.Format(QuerySource, inputValue);

										fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");

										rvDt = getDataTable_Ext(sql, fMaster);
										fMaster.AddConsoleLog($@"Query executed successfully");

										if (rvDt.hasRow())
										{
											fMaster.AddConsoleLog($@"Query returned {rvDt.Rows.Count} rows");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = rvDt.Rows[0][0].toString();
											fMaster.AddConsoleLog($@"Lable value return as {rvDt.Rows[0][0].toString()}");
											if (rvDt.Columns.Count > 1)
											{
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = rvDt.Rows[0][1].toString();
												fMaster.AddConsoleLog($@"Lable Reference as {rvDt.Rows[0][1].toString()}");
											}

										}
										else
										{
											fMaster.AddConsoleLog($@"Query does not return any row");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
										}

									}
								}
								else
								{
									fMaster.AddConsoleLog($@"QuerySource for the trigger is empty.");
								}

							}
							#endregion Label value date field
						}
						else
						{
							#region Lable value for string/int field
							if (p.FieldValue.isNullOrEmpty())
							{
								fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
							}
							else
							{
								sql =
									string.Format(
										@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = {1} AND Trigger_Type = 'LABELVALUE'",
										p.FormID, p.FieldIndex);
								fMaster.AddConsoleLog($@"executing query as");
								fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");

								DataTable dt = getDataTable(sql);

								fMaster.AddConsoleLog($@"Query executed successfully");

								if (dt.hasRow())
								{
									fMaster.AddConsoleLog($@"Query return {dt.Rows.Count} rows.");

									QuerySource = dt.Rows[0]["AutoFill_Source"].toString();
									triggerID = dt.Rows[0]["Trigger_ID"].toString();
								}

								if (!QuerySource.isNullOrEmpty())
								{
									dt = new DataTable();
									string tSql = string.Format(@"SELECT * FROM wv_Form_AutoFill_Parameters WHERE RID = '{0}'",
										triggerID);
									fMaster.AddConsoleLog($@"going to execute query as.");
									fMaster.AddConsoleLog($@"{tSql.DoEncrypt_Log()}");


									dt = getDataTable(tSql);
									fMaster.AddConsoleLog($@"Query executed successfully.");

									if (dt.hasRow())
									{
										fMaster.AddConsoleLog($@"Query retured {dt.Rows.Count} rows.");
										string[] values = new string[15];
										List<Form_AutoFill_Parameters> afpList = new List<Form_AutoFill_Parameters>();
										afpList = dt.ToConvetList<Form_AutoFill_Parameters>();

										#region getting querySource and parameter value

										int i = 0;
										foreach (Form_AutoFill_Parameters afp in afpList)
										{
											fMaster.AddConsoleLog($@"Loop started for parameter values");

											if (afp.Value_Type == "SESSION")
											{
												string paraValue = mSession.getSessionValueByToken(mSession, afp.Value_Keyword);
												afp.Value = paraValue;
												fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (SESSION) and Value Keyword is ({afp.Value_Keyword}) and Value as ({paraValue})");
											}

											if (afp.Value_Type == "INPUT")
											{

												//afp.Value = p.FieldValue;

												if (p.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
												{
													afp.Value = p.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
													fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (INPUT) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
												}
												else
												{
													afp.Value = p.FieldValue;
													fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (INPUT) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
												}

											}

											if (afp.Value_Type == "STATIC")
											{
												afp.Value = afp.Value_Keyword;
												fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (STATIC) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
											}

											if (afp.Value_Type == "FIELD")
											{
												FormFields first = null;
												foreach (var r in fParameters)
												{
													if (r.RID == afp.Value_Keyword)
													{
														first = r;
														break;
													}
												}

												if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
												{
													afp.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
												}
												else
												{
													afp.Value = first.FieldValue;
												}

												fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is (FIELD) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");
											}

											//values[i] = afp.Value;
											//added at 24-06-2023
											if (afp.Value.isNullOrEmpty())
											{
												values[i] = "";
											}
											else
											{
												values[i] = afp.Value;
											}
											i += 1;
										}

										#endregion

										#region Prepare SQL

										if (afpList.Count == 1)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"));
										}

										if (afpList.Count == 2)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
										}

										if (afpList.Count == 3)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
										}

										if (afpList.Count == 4)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
										}

										if (afpList.Count == 5)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
										}

										if (afpList.Count == 6)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"));
										}

										if (afpList.Count == 7)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
										}

										if (afpList.Count == 8)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
										}

										if (afpList.Count == 9)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
										}

										if (afpList.Count == 10)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
										}

										if (afpList.Count == 11)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
										}

										if (afpList.Count == 12)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^").Replace(",", "^"));
										}

										if (afpList.Count == 13)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"));
										}

										if (afpList.Count == 14)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
										}

										if (afpList.Count == 15)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
										}

										#endregion

										fMaster.AddConsoleLog($@"Going to execute query as.");
										fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");


										rvDt = getDataTable_Ext(sql, fMaster);
										fMaster.AddConsoleLog($@"Query execution successfull.");
										if (rvDt.hasRow())
										{
											fMaster.AddConsoleLog($@"Query returned {rvDt.Rows.Count} rows");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = rvDt.Rows[0][0].toString();
											fMaster.AddConsoleLog($@"Lable value return as {rvDt.Rows[0][0].toString()}");
											if (rvDt.Columns.Count > 1)
											{
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = rvDt.Rows[0][1].toString();
												fMaster.AddConsoleLog($@"Lable Reference as {rvDt.Rows[0][1].toString()}");
											}


										}
										else
										{
											fMaster.AddConsoleLog($@"Query does not returned any rows");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
										}
									}
									else
									{
										fMaster.AddConsoleLog($@"Query does not retured any rows. Query does not has any parameter");

										string inputValue = "";
										if (p.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
										{
											inputValue = p.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
										}
										else
										{
											inputValue = p.FieldValue;
										}

										fMaster.AddConsoleLog($@"Going to execute Query as");

										sql = string.Format(QuerySource, inputValue);

										fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");

										rvDt = getDataTable_Ext(sql, fMaster);
										fMaster.AddConsoleLog($@"Query executed successfully");

										if (rvDt.hasRow())
										{
											fMaster.AddConsoleLog($@"Query returned {rvDt.Rows.Count} rows");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = rvDt.Rows[0][0].toString();
											fMaster.AddConsoleLog($@"Lable value return as {rvDt.Rows[0][0].toString()}");
											if (rvDt.Columns.Count > 1)
											{
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = rvDt.Rows[0][1].toString();
												fMaster.AddConsoleLog($@"Lable Reference as {rvDt.Rows[0][1].toString()}");
											}

										}
										else
										{
											fMaster.AddConsoleLog($@"Query does not return any row");

											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
										}

									}
								}
								else
								{
									fMaster.AddConsoleLog($@"QuerySource for the trigger is empty.");
								}

							}

							#endregion Lable value for string/int field
						}
					}
					catch (Exception ex)
					{
						fMaster.AddConsoleLog($@"LossFocus Event > Label Value block return error with the message as >> {ex.Message}");

						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = ex.Message;
						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

						QueryExecution.InsertError2DB("", ex.Message, $"DMC Service onValueChanged Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
					}


					#endregion Label Value

					#region Screening Label Value

					if (p.ScreeningYN == "Y")
					{
						fMaster.AddConsoleLog($@"Screening Started");

						try
						{
							if (p.FieldValue.isNullOrEmpty())
							{
								fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
							}
							else
							{
								sql =
									string.Format(
										@"SELECT * FROM wv_FormTrigger WHERE FormID = '{0}' AND FieldIndex = {1} AND Trigger_Type = 'SCREENING'",
										p.FormID, p.FieldIndex);

								fMaster.AddConsoleLog($@"Query executing as");
								fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");
								DataTable dt = getDataTable(sql);

								fMaster.AddConsoleLog($@"Query execution successfull");

								if (dt.hasRow())
								{
									fMaster.AddConsoleLog($@"Query returned {dt.Rows.Count} rows");
									QuerySource = dt.Rows[0]["AutoFill_Source"].toString();
									triggerID = dt.Rows[0]["Trigger_ID"].toString();
								}

								if (!QuerySource.isNullOrEmpty())
								{
									fMaster.AddConsoleLog($@"QuerySource found as {QuerySource.DoEncrypt_Log()}");

									dt = new DataTable();
									string tSql = string.Format(@"SELECT * FROM wv_Form_AutoFill_Parameters WHERE RID = '{0}'",
										triggerID);

									fMaster.AddConsoleLog($@"Query executing as");
									fMaster.AddConsoleLog($@"{tSql.DoEncrypt_Log()}");

									dt = getDataTable(tSql);
									fMaster.AddConsoleLog($@"Query execution successfull");

									if (dt.hasRow())
									{
										fMaster.AddConsoleLog($@"Query returned {dt.Rows.Count} rows");
										string[] values = new string[15];
										List<Form_AutoFill_Parameters> afpList = new List<Form_AutoFill_Parameters>();
										afpList = dt.ToConvetList<Form_AutoFill_Parameters>();

										#region getting querySource and parameter value

										int i = 0;
										foreach (Form_AutoFill_Parameters afp in afpList)
										{
											fMaster.AddConsoleLog($@"Loop Started for Parameter values");

											if (afp.Value_Type == "SESSION")
											{
												afp.Value = mSession.getSessionValueByToken(mSession, afp.Value_Keyword);
											}

											if (afp.Value_Type == "INPUT")
											{

												//afp.Value = p.FieldValue;

												if (p.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
												{
													afp.Value = p.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
												}
												else
												{
													afp.Value = p.FieldValue;
												}

											}

											if (afp.Value_Type == "STATIC")
											{
												afp.Value = afp.Value_Keyword;
											}

											if (afp.Value_Type == "FIELD")
											{
												FormFields first = null;
												foreach (var r in fParameters)
												{
													if (r.RID == afp.Value_Keyword)
													{
														first = r;
														break;
													}
												}

												if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
												{
													afp.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
												}
												else
												{
													afp.Value = first.FieldValue;
												}
											}


											fMaster.AddConsoleLog($@"Parameter Index of ({i}) value type is ({afp.Value_Type}) and Value Keyword is ({afp.Value_Keyword}) and Value as ({afp.Value})");


											//values[i] = afp.Value;
											//added at 24-06-2023
											if (afp.Value.isNullOrEmpty())
											{
												values[i] = "";
											}
											else
											{
												values[i] = afp.Value;
											}
											i += 1;
										}

										#endregion

										#region Prepare SQL

										if (afpList.Count == 1)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"));
										}

										if (afpList.Count == 2)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
										}

										if (afpList.Count == 3)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
										}

										if (afpList.Count == 4)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
										}

										if (afpList.Count == 5)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
										}

										if (afpList.Count == 6)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"));
										}

										if (afpList.Count == 7)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
										}

										if (afpList.Count == 8)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
										}

										if (afpList.Count == 9)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
										}

										if (afpList.Count == 10)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
										}

										if (afpList.Count == 11)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
										}

										if (afpList.Count == 12)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^").Replace(",", "^"));
										}

										if (afpList.Count == 13)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"));
										}

										if (afpList.Count == 14)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
										}

										if (afpList.Count == 15)
										{
											sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"),
												values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"),
												values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
										}

										#endregion

										fMaster.AddConsoleLog($@"Going to execute query as.");
										fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");

										rvDt = getDataTable_Ext(sql, fMaster);

										fMaster.AddConsoleLog($@"Query Executed Successfull");

										if (rvDt.hasRow())
										{
											fMaster.AddConsoleLog($@"Query retured {rvDt.Rows.Count} rows");

											string vCode_ss = rvDt.Rows[0]["vCode"].toString();
											string vMsg_ss = rvDt.Rows[0]["vMsg"].toString();

											DMC_SacntionScreening dmc_screening = rvDt.ToConvetList<DMC_SacntionScreening>()[0];
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().screening = rvDt.ToConvetList<DMC_SacntionScreening>()[0];
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().screening.Screening_Result = rvDt;

											if (dmc_screening.vCode == "OK")
											{
												string LableText = $@"Score: {dmc_screening.Score}, RefId : {dmc_screening.RefId}";

												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = LableText;
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = dmc_screening.RefId.toString();
											}
											else
											{
												string LableText = $@"error: {dmc_screening.vMsg}";

												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = LableText;
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
											}

											fMaster.AddConsoleLog($@"Screening result as > Score: {dmc_screening.Score}, RefId : {dmc_screening.RefId} vCode : {dmc_screening.vCode}, vMsg : {dmc_screening.vMsg}");

										}
										else
										{
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().screening = new DMC_SacntionScreening();
										}
									}
									else
									{
										string inputValue = "";
										if (p.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
										{
											inputValue = p.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
										}
										else
										{
											inputValue = p.FieldValue;
										}

										sql = string.Format(QuerySource, inputValue);
										rvDt = getDataTable_Ext(sql, fMaster);

										if (rvDt.hasRow())
										{
											string vCode_ss = rvDt.Rows[0]["vCode"].toString();
											string vMsg_ss = rvDt.Rows[0]["vMsg"].toString();

											DMC_SacntionScreening dmc_screening = rvDt.ToConvetList<DMC_SacntionScreening>()[0];
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().screening = rvDt.ToConvetList<DMC_SacntionScreening>()[0];

											if (dmc_screening.vCode == "OK")
											{
												string LableText = $@"Score: {dmc_screening.Score}, RefId : {dmc_screening.RefId}";

												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = LableText;
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = dmc_screening.RefId.toString();
											}
											else
											{
												string LableText = $@"error: {dmc_screening.vMsg}";

												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = LableText;
												fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
											}

											fMaster.AddConsoleLog($@"Screening result as > Score: {dmc_screening.Score}, RefId : {dmc_screening.RefId} vCode : {dmc_screening.vCode}, vMsg : {dmc_screening.vMsg}");
										}
										else
										{
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
											fParameters.Where(r => r.RID == p.RID).FirstOrDefault().screening = new DMC_SacntionScreening();
										}

									}
								}


							}
						}
						catch (Exception ex)
						{
							fMaster.AddConsoleLog($@"LossFocus Event Screeing block retrun Error as >> {ex.Message}");
							fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = ex.Message;
							fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";
							fParameters.Where(r => r.RID == p.RID).FirstOrDefault().screening = new DMC_SacntionScreening();
							QueryExecution.InsertError2DB("", ex.Message, $"DMC Service onValueChanged Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
						}

						fMaster.AddConsoleLog($@"Screeing process Ended");

					}


					#endregion Screening Label Value



					#region  Comment By Shafaet 12-Dec-2023


					//if (!fMaster.Lost_Focus_Func_Name.isNullOrEmpty())
					//{
					//    fMaster.AddConsoleLog($@"Customize Lost Focus Event Raised");






					//    /*
					//    AssemblyName assemblyName = new AssemblyName();

					//    if (File.Exists(fMaster.DLL_Path))
					//    {
					//        assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
					//    }
					//    else
					//    {
					//        Assembly currentAssem = Assembly.GetExecutingAssembly();
					//        string currntPath = currentAssem.Location;
					//        string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
					//        var path = Path.Combine(dllPath, fMaster.DLL_Path);
					//        assemblyName = AssemblyLoadContext.GetAssemblyName(path);
					//    }


					//    var assembly = Assembly.Load(assemblyName);
					//    var type = assembly.GetType(fMaster.Logic_Class);
					//    object instance = Activator.CreateInstance(type);
					//    MethodInfo method = type.GetMethod(fMaster.Lost_Focus_Func_Name);
					//    API_res = (DMC_All_Class)method.Invoke(instance, new object[] { p, fParameters, fMaster, ParamValuesList, vCode, vMsg, mSession });

					//    */




					//    DMC_All_Class objInput = new DMC_All_Class();
					//    objInput.Fields = p;
					//    objInput.fMaster = fMaster;
					//    objInput.Fields_List = fParameters;
					//    objInput.paramValuesList = ParamValuesList;
					//    objInput.vCode = vCode;
					//    objInput.vMsg = vMsg;
					//    objInput.mSession = mSession;
					//    objInput.OperationName = "LOSSFOCUS";


					//    API_res = GetApiResponse_LossFocus(objInput);

					//    API_res.Fields.CopyPropertiesTo(p);
					//    foreach (FormFields f in fParameters)
					//    {
					//        FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

					//        fParametersSource.CopyPropertiesTo(f);

					//    }
					//    API_res.fMaster.CopyPropertiesTo(fMaster);

					//    //API_res.paramValuesList.CopyPropertiesTo(ParamValuesList);
					//    //ParamValuesList = API_res.paramValuesList.DeepCopy();//this line is not working 24-07-2023

					//    //ParamValuesList = API_res.paramValuesList.GetRange(0, API_res.paramValuesList.Count);

					//    //ParamValuesList = (List<FieldValues>)API_res.paramValuesList.DeepClone();

					//    ParamValuesList.Clear();
					//    foreach (FieldValues f in API_res.paramValuesList)
					//    {
					//        ParamValuesList.Add(fMaster);
					//    }


					//    vCode = API_res.vCode;
					//    vMsg = API_res.vMsg;

					//    //p = res.Fields;
					//    //fParameters = res.Fields_List;
					//    //fMaster = res.fMaster;
					//    //ParamValuesList = res.paramValuesList;
					//    //vCode = res.vCode;
					//    //vMsg = res.vMsg;

					//    //fParameters.FirstOrDefault(r => r.RID == "NEWLC162").FieldValue = "Testing";//this line working





					//    fMaster.vCode = API_res.vCode;
					//    fMaster.vMsg = API_res.vMsg;


					//    if (API_res.vCode.isNullOrEmpty())
					//    {
					//        rv = "";
					//    }
					//    else
					//    {
					//        rv = $"{API_res.vCode}:{API_res.vMsg}";
					//    }
					//}

					#endregion

					if (!fMaster.Lost_Focus_Func_Name.isNullOrEmpty())
					{
						fMaster.AddConsoleLog($@"Customize Lost Focus Event Raised");







						AssemblyName assemblyName = new AssemblyName();

						if (File.Exists(fMaster.DLL_Path))
						{
							assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
						}
						else
						{
							Assembly currentAssem = Assembly.GetExecutingAssembly();
							string currntPath = currentAssem.Location;
							string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
							var path = Path.Combine(dllPath, fMaster.DLL_Path);
							assemblyName = AssemblyLoadContext.GetAssemblyName(path);
						}


						var assembly = Assembly.Load(assemblyName);
						var type = assembly.GetType(fMaster.Logic_Class);
						object instance = Activator.CreateInstance(type);
						MethodInfo method = type.GetMethod(fMaster.Lost_Focus_Func_Name);
						if (method != null)
						{
							API_res = (DMC_All_Class)method.Invoke(instance, new object[] { p, fParameters, fMaster, ParamValuesList, vCode, vMsg, mSession });
						}
						else
						{
							rv = $@"0~Function Missing !!!";
							return rv;
						}


						/*
                        DMC_All_Class objInput = new DMC_All_Class();
                        objInput.Fields = p;
                        objInput.fMaster = fMaster;
                        objInput.Fields_List = fParameters;
                        objInput.paramValuesList = ParamValuesList;
                        objInput.vCode = vCode;
                        objInput.vMsg = vMsg;
                        objInput.mSession = mSession;
                        objInput.OperationName = "LossFocus";

                        API_res = GetApiResponse_LossFocus(objInput);
                        */


						//p = res.Fields;
						//fParameters = res.Fields_List;
						//fMaster = res.fMaster;
						//ParamValuesList = res.paramValuesList;
						//vCode = res.vCode;
						//vMsg = res.vMsg;

						//fParameters.FirstOrDefault(r => r.RID == "NEWLC162").FieldValue = "Testing";//this line working





						fMaster.vCode = API_res.vCode;
						fMaster.vMsg = API_res.vMsg;


						if (API_res.vCode.isNullOrEmpty())
						{
							rv = "";
						}
						else
						{
							rv = $"{API_res.vCode}~{API_res.vMsg}";
						}

						try
						{
							if (API_res.vCode.In("1", "2", "OK"))
							{
								ShowConfirmationDialogModal_Entity modalAttribute = getUserDefineComponentInfo($@"AFTER_LOSS_FOCUS_POPUP~{p.RID}", fMaster, fParameters, "", "", ParamValuesList, "", mSession);
								if (modalAttribute != null && !modalAttribute.DMC_COMPONENT_NAME.isNullOrEmpty())
								{
									p.LossFocus_UserDefinePopup_ShowYN = "Y";
									p.UserDefinePopupAttribute = modalAttribute;
								}

								//string PopSql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND RID = '{p.RID}' AND FormOperation = 'AFTER_LOSS_FOCUS_POPUP'";

								//DataTable popDt = PopSql.getDataTable(DMC_DB);

								//if(popDt.hasRow())
								//{
								//	string  dfasdfasdfasdf
								//}

							}
						}
						catch (Exception ex)
						{
							fMaster.AddConsoleLog($@"Error on AFTER_LOSS_FOCUS_POPUP job >> {ex.Message}");
						}


					}


					#region Lost Focus Sub Job

					sql = $@"exec dwsp_get_ValueChange_SubJobs '{fMaster.FormID}','{p.RID}'";
					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					DataTable SubJob_Dt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog("Query execute Successfully");
					if (SubJob_Dt.hasRow())
					{
						foreach (DataRow subDr in SubJob_Dt.Rows)
						{
							string logic_type = subDr["logic_type"].toString();

							if (logic_type == "SQL")
							{
								//If Logic Type SQL
								string sp_name = subDr["sp_name"].toString();


								string fvalue_str = "";

								foreach (FormFields f in fParameters)
								{


									string fieldValue = "";
									if (f.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
									{
										if (f.FieldDateValue == null || f.FieldDateValue.Year < 1901 || f.FieldDateValue == DateTime.MinValue)
										{
											fieldValue = "";
										}
										else
										{
											fieldValue = f.FieldDateValue.ToString("dd-MMM-yyyy");
										}
									}
									else
									{
										fieldValue = f.FieldValue;
									}
									if (!fieldValue.isNullOrEmpty())
									{
										fieldValue = fieldValue.Replace(",", "^");
									}
									else
									{
										fieldValue = "";
									}

									//if (fvalue_str.isNullOrEmpty())
									//{
									//    fvalue_str = $@"RID>{f.RID}~enableYN>{f.enableYN}~VisibleYN>{f.VisibleYN}~NullYN>{f.NullYN}~Field_Value>{fieldValue}";
									//}
									//else
									//{
									//    fvalue_str = $@"{fvalue_str}#RID>{f.RID}~enableYN>{f.enableYN}~VisibleYN>{f.VisibleYN}~NullYN>{f.NullYN}~Field_Value>{fieldValue}";
									//}
									if (fvalue_str.isNullOrEmpty())
									{
										fvalue_str = $@"RID>{f.RID}~Field_Value>{fieldValue}";
									}
									else
									{
										fvalue_str = $@"{fvalue_str}#RID>{f.RID}~Field_Value>{fieldValue}";
									}
								}

								string pValue = "";
								if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
								{
									if (p.FieldDateValue == null || p.FieldDateValue.Year < 1901 || p.FieldDateValue == DateTime.MinValue)
									{
										pValue = "";
									}
									else
									{
										pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
									}
								}
								else
								{
									pValue = p.FieldValue;
								}

								if (!pValue.isNullOrEmpty())
								{
									pValue = pValue.Replace(",", "^");
								}


								//fvalue_str = fvalue_str.Replace("'", "''");

								sql = $@"exec {sp_name} '{fMaster.FormID}','{p.RID}','{pValue}','{fvalue_str}',
                                        {fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}',
                                '{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

								fMaster.AddConsoleLog("executing Query as");
								fMaster.AddConsoleLog(sql.DoEncrypt_Log());
								DataTable sub_ruteen_dt = getDataTable_Ext(sql, fMaster);
								fMaster.AddConsoleLog("Query execute Successfully");
								if (sub_ruteen_dt.hasRow())
								{
									if (sub_ruteen_dt.Columns.Contains("VCODE"))
									{
										string sub_ruteen_vCode = sub_ruteen_dt.Rows[0]["vCode"].toString();
										string sub_ruteen_vMsg = sub_ruteen_dt.Rows[0]["vMsg"].toString();

										fMaster.vCode = sub_ruteen_vCode;
										fMaster.vMsg = sub_ruteen_vMsg;


										if (sub_ruteen_vCode.isNullOrEmpty())
										{
											rv = "";
										}
										else
										{
											rv = $"{sub_ruteen_vCode}~{sub_ruteen_vMsg}";
										}

										if (sub_ruteen_dt.Columns.Contains("RID") && sub_ruteen_dt.Columns.Contains("property_name") && sub_ruteen_dt.Columns.Contains("field_value"))
										{
											bool NeedClearDropDown = true;
											string dd_rid = "";

											foreach (DataRow dr in sub_ruteen_dt.Rows)
											{
												string rid = dr["RID"].toString();
												string property_name = dr["property_name"].toString();
												string field_value = dr["field_value"].toString();

												if (rid != dd_rid)
												{
													NeedClearDropDown = true;
												}

												if (property_name == "DD")
												{
													dd_rid = rid;
													if (NeedClearDropDown)
													{
														NeedClearDropDown = false;
														ParamValuesList.RemoveAll(x => x.RID == rid);
													}
													FieldValues fv = new FieldValues();
													fv.RID = rid;
													fv.DataText = dr["DataText"].toString();
													fv.DataValue = dr["DataValue"].toString();
													ParamValuesList.Add(fv);
												}
												else if (property_name == "DD_CLEAR")
												{
													dd_rid = rid;
													ParamValuesList.RemoveAll(x => x.RID == rid);
												}
												else
												{
													#region Setting FieldValue

													if (property_name == "FieldCaption")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption = field_value;
													}
													else if (property_name == "FieldCaption_Islamic")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption_Islamic = field_value;
													}
													else if (property_name == "FieldDataType")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType = field_value;
													}
													else if (property_name == "FieldDataTypeLength")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldDataTypeLength = field_value.toInt32();
													}
													else if (property_name == "LengthAfterDecimal")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).LengthAfterDecimal = field_value.toInt32();
													}
													else if (property_name == "enableYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).enableYN = field_value;
													}
													//else if (property_name == "SessionValueToken")
													//{
													//    fParameters.SingleOrDefault(r => r.RID == rid).SessionValueToken = field_value;
													//}
													else if (property_name == "CheckValueYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).CheckValueYN = field_value;
													}
													//else if (property_name == "ColName")
													//{
													//    fParameters.SingleOrDefault(r => r.RID == rid).ColName = field_value;
													//}
													else if (property_name == "VisibleYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).VisibleYN = field_value;
													}
													else if (property_name == "DefaultValues")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).DefaultValues = field_value;
													}
													else if (property_name == "UniqueYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).UniqueYN = field_value;
													}
													else if (property_name == "NullYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).NullYN = field_value;
													}
													else if (property_name == "FindYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FindYN = field_value;
													}
													else if (property_name == "AutoCompleteTable")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteTable = field_value;
													}
													else if (property_name == "AutoCompleteColumn")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteColumn = field_value;
													}
													else if (property_name == "AutoCompleteMultiSelectYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteMultiSelectYN = field_value;
													}
													else if (property_name == "AutoCompleteEnableFilterYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteEnableFilterYN = field_value;
													}
													else if (property_name == "EncryptYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).EncryptYN = field_value;
													}
													else if (property_name == "ShowReportYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).ShowReportYN = field_value;
													}
													else if (property_name == "Ref_Field_YN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).Ref_Field_YN = field_value;
													}
													else if (property_name == "SortOrder")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).SortOrder = field_value.toInt32();
													}
													else if (property_name == "TabID")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).TabID = field_value.toInt32();
													}
													else if (property_name == "AutoCompleteQuery")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteQuery = field_value;
													}
													else if (property_name == "Change_Event_YN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).Change_Event_YN = field_value;
													}
													else if (property_name == "Update_Col_YN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).Update_Col_YN = field_value;
													}
													else if (property_name == "TBL_NAME")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).TBL_NAME = field_value;
													}
													else if (property_name == "Find_Query")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).Find_Query = field_value;
													}
													else if (property_name == "Left_Right")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).Left_Right = field_value;
													}
													else if (property_name == "Control_Type")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).Control_Type = field_value;
													}
													else if (property_name == "btn_excelYN")
													{
														fParameters.SingleOrDefault(r => r.RID == rid).btn_excelYN = field_value;
													}
													//else if (property_name == "tbl_col_name")
													//{
													//    fParameters.SingleOrDefault(r => r.RID == rid).tbl_col_name = field_value;
													//}
													else if (property_name == "Field_Value")
													{
														if (fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
														{
															try
															{
																fParameters.SingleOrDefault(r => r.RID == rid).FieldDateValue = field_value.toDateTime();
															}
															catch (Exception ex)
															{

															}
														}
														else
														{
															fParameters.SingleOrDefault(r => r.RID == rid).FieldValue = field_value;
														}
													}
													#endregion
												}

											}
										}


										return rv;
									}
									else
									{
										bool NeedClearDropDown = true;
										string dd_rid = "";

										foreach (DataRow dr in sub_ruteen_dt.Rows)
										{
											string rid = dr["RID"].toString();
											string property_name = dr["property_name"].toString();
											string field_value = dr["field_value"].toString();

											if (rid != dd_rid)
											{
												NeedClearDropDown = true;
											}



											if (property_name == "DD")
											{
												dd_rid = rid;

												if (NeedClearDropDown)
												{
													NeedClearDropDown = false;
													ParamValuesList.RemoveAll(x => x.RID == rid);
												}
												FieldValues fv = new FieldValues();
												fv.RID = rid;
												fv.DataText = dr["DataText"].toString();
												fv.DataValue = dr["DataValue"].toString();
												ParamValuesList.Add(fv);
											}
											else if (property_name == "DD_CLEAR")
											{
												dd_rid = rid;
												ParamValuesList.RemoveAll(x => x.RID == rid);
											}
											else
											{
												#region Setting FieldValue

												if (property_name == "FieldCaption")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption = field_value;
												}
												else if (property_name == "FieldCaption_Islamic")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldCaption_Islamic = field_value;
												}
												else if (property_name == "FieldDataType")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType = field_value;
												}
												else if (property_name == "FieldDataTypeLength")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FieldDataTypeLength = field_value.toInt32();
												}
												else if (property_name == "LengthAfterDecimal")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).LengthAfterDecimal = field_value.toInt32();
												}
												else if (property_name == "enableYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).enableYN = field_value;
												}
												//else if (property_name == "SessionValueToken")
												//{
												//    fParameters.SingleOrDefault(r => r.RID == rid).SessionValueToken = field_value;
												//}
												else if (property_name == "CheckValueYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).CheckValueYN = field_value;
												}
												//else if (property_name == "ColName")
												//{
												//    fParameters.SingleOrDefault(r => r.RID == rid).ColName = field_value;
												//}
												else if (property_name == "VisibleYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).VisibleYN = field_value;
												}
												else if (property_name == "DefaultValues")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).DefaultValues = field_value;
												}
												else if (property_name == "UniqueYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).UniqueYN = field_value;
												}
												else if (property_name == "NullYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).NullYN = field_value;
												}
												else if (property_name == "FindYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).FindYN = field_value;
												}
												else if (property_name == "AutoCompleteTable")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteTable = field_value;
												}
												else if (property_name == "AutoCompleteColumn")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteColumn = field_value;
												}
												else if (property_name == "AutoCompleteMultiSelectYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteMultiSelectYN = field_value;
												}
												else if (property_name == "AutoCompleteEnableFilterYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteEnableFilterYN = field_value;
												}
												else if (property_name == "EncryptYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).EncryptYN = field_value;
												}
												else if (property_name == "ShowReportYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).ShowReportYN = field_value;
												}
												else if (property_name == "Ref_Field_YN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Ref_Field_YN = field_value;
												}
												else if (property_name == "SortOrder")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).SortOrder = field_value.toInt32();
												}
												else if (property_name == "TabID")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).TabID = field_value.toInt32();
												}
												else if (property_name == "AutoCompleteQuery")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).AutoCompleteQuery = field_value;
												}
												else if (property_name == "Change_Event_YN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Change_Event_YN = field_value;
												}
												else if (property_name == "Update_Col_YN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Update_Col_YN = field_value;
												}
												else if (property_name == "TBL_NAME")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).TBL_NAME = field_value;
												}
												else if (property_name == "Find_Query")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Find_Query = field_value;
												}
												else if (property_name == "Left_Right")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Left_Right = field_value;
												}
												else if (property_name == "Control_Type")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).Control_Type = field_value;
												}
												else if (property_name == "btn_excelYN")
												{
													fParameters.SingleOrDefault(r => r.RID == rid).btn_excelYN = field_value;
												}
												//else if (property_name == "tbl_col_name")
												//{
												//    fParameters.SingleOrDefault(r => r.RID == rid).tbl_col_name = field_value;
												//}
												else if (property_name == "Field_Value")
												{
													if (fParameters.SingleOrDefault(r => r.RID == rid).FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
													{
														try
														{
															fParameters.SingleOrDefault(r => r.RID == rid).FieldDateValue = field_value.toDateTime();
														}
														catch (Exception ex)
														{

														}
													}
													else
													{
														fParameters.SingleOrDefault(r => r.RID == rid).FieldValue = field_value;
													}
												}
												#endregion
											}

										}

									}
								}
								else
								{
									// do nothing
								}



							}
							else
							{
								//If Logic Type C# Class

								string DLL_Path = subDr["DLL_Path"].toString();
								string Logic_Class = subDr["Logic_Class"].toString();
								string Function_Name = subDr["Function_Name"].toString();

								//string dllPath = Path.GetFullPath(DLL_Path);



								DMC_All_Class objInput = new DMC_All_Class();
								objInput.Fields = p;
								objInput.fMaster = fMaster;
								objInput.Fields_List = fParameters;
								objInput.paramValuesList = ParamValuesList;
								objInput.vCode = vCode;
								objInput.vMsg = vMsg;
								objInput.mSession = mSession;
								objInput.OperationName = "LOSSFOCUS_SUBJOB";

								objInput.DLL_Path = DLL_Path;
								objInput.Logic_Class = Logic_Class;
								objInput.Function_Name = Function_Name;

								API_res = GetApiResponse_LossFocus(objInput);



								API_res.Fields.CopyPropertiesTo(p);
								foreach (FormFields f in fParameters)
								{
									FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);
									fParametersSource.CopyPropertiesTo(f);
								}
								API_res.fMaster.CopyPropertiesTo(fMaster);

								ParamValuesList.Clear();
								foreach (FieldValues f in API_res.paramValuesList)
								{
									ParamValuesList.Add(f);
								}

								vCode = API_res.vCode;
								vMsg = API_res.vMsg;

								fMaster.vCode = API_res.vCode;
								fMaster.vMsg = API_res.vMsg;



								/* commented at 26-07-2023
								if (System.IO.File.Exists(dllPath))
								{
									Assembly dll = Assembly.LoadFrom(dllPath);
									Type classType = dll.GetType(Logic_Class);
									if (classType != null)
									{
										var classInst = Activator.CreateInstance(classType);
										var dMethod = classType.GetMethod(Function_Name);

										if (dMethod != null)
										{
											//public string onValueChanged(FormFields p, List<FormFields> fParameters, FormMaster fMaster, List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)

											var a = dMethod.GetParameters();
											object[] param = new object[a.Length];

											param[0] = p;
											param[1] = fParameters;
											param[2] = fMaster;
											param[3] = ParamValuesList;
											param[4] = vCode;
											param[5] = vMsg;
											param[6] = mSession;

											var res = (DMC_All_Class)dMethod.Invoke(classInst, param);

											if (res.vCode.isNullOrEmpty())
											{
												rv = "";
											}
											else
											{
												rv = $"{res.vCode}:{res.vMsg}";
											}


										}
									}
								}
								*/
							}
						}
					}


					#endregion Lost Focus Sub Job


					#region Showing Grid
					string gridSpName = $@"dwsp_showGrid_{p.RID}";
					string GridCheckSql = $@"SELECT * FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{gridSpName.toUpper()}'";
					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(GridCheckSql.DoEncrypt_Log());
					DataTable GridSP_dt = getDataTable_Ext(GridCheckSql, fMaster);
					fMaster.AddConsoleLog("Query execute Successfully");
					if (GridSP_dt.hasRow())
					{
						try
						{
							string fvalue = "";
							if (p.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
							{
								fvalue = p.FieldDateValue.ToString("dd-MMM-yyyy");
							}
							else
							{
								fvalue = p.FieldValue;
							}

							if (!fvalue.isNullOrEmpty())
							{
								fvalue = fvalue.Replace(",", "^");
							}

							sql = $@"exec dwsp_showGrid_{p.RID} '{fvalue}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

							fMaster.AddConsoleLog("executing Query as");
							fMaster.AddConsoleLog(GridCheckSql.DoEncrypt_Log());
							DataTable dt = getDataTable_Ext(sql, fMaster);
							fMaster.AddConsoleLog("Query execute Successfully");

							string tabName = p.TabName;
							var a = fMaster.ShowGridInfo.FirstOrDefault(r => r.TabName == tabName);
							fMaster.ShowGridInfo.Remove(a);

							InFormGrid gridInfo = new InFormGrid();
							gridInfo.TabName = tabName;
							gridInfo.GridDataSource = dt;

							fMaster.ShowGridInfo.Add(gridInfo);
						}
						catch (Exception ex)
						{
							fMaster.AddConsoleLog($@"LossFocus Event > Error while executing Query for Grid of RID ({p.RID})");
							fMaster.AddConsoleLog($@"Error as >> {ex.Message}");
							QueryExecution.InsertError2DB("", ex.Message, $"DMC Service onValueChanged Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
						}
					}


					#endregion Showing Grid

					//var a = new LC_Service().onValueChanged(ref p, ref fParameters, ref fMaster, ref ParamValuesList, ref vCode, ref vMsg);
				}


				List<FieldValues> DD_Field_List = ParamValuesList.DistinctBy(r => r.RID).ToList();
				foreach (FieldValues ddField in DD_Field_List)
				{
					string controlType = fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type;
					if (controlType.isNullOrEmpty())
					{
						fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type = "DD";
					}
					else
					{
						string[] controlTypeArray = controlType.Split(">>");

						if (fParameters.Any(r => r.RID == controlTypeArray[0]))
						{
							//fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type = "DD";
						}
						else
						{
							fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type = "DD";
						}
					}
				}

			}
			catch (Exception ex)
			{
				string errorMsg = $@"{ex.Message} | {ex.InnerException.Message}";
				fMaster.AddConsoleLog($@"LossFocus Event Error >> {errorMsg}");
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service onValueChanged Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				//throw ex;
				rv = errorMsg;
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Changed Value");

			return rv;
		}


		public string DoControlLossFocus(FormFields p, List<FormFields> fParameters, FormMaster fMaster, List<FieldValues> ParamValuesList)
		{
			string rv = "1";

			if (p.Control_Type == "CUS")
			{
				#region for validate Custmer Field

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable cusDt = new FB_Common_Validation().ValidateCustomer(p.FieldValue, fMaster, fParameters);
				if (cusDt.hasRow())
				{
					string vCode_cus = cusDt.Rows[0]["vCode"].toString();
					string vMsg_cus = cusDt.Rows[0]["vMsg"].toString();
					if (vCode_cus == "1")
					{
						string lableValue = cusDt.Rows[0]["sub_head_name"].toString();
						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					}
					else
					{
						rv = $@"{vCode_cus}~{vMsg_cus}";
						return rv;
					}
				}


				#endregion for validate Custmer Field
			}

			else if (p.Control_Type == "GLNO")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable glDt = new FB_Common_Validation().ValidateGLAccountNo(p.FieldValue, fMaster, fParameters);
				if (glDt.hasRow())
				{
					string vCode_gl = glDt.Rows[0]["vCode"].toString();
					string vMsg_gl = glDt.Rows[0]["vMsg"].toString();
					if (vCode_gl == "1")
					{
						string lableValue = glDt.Rows[0]["account_name"].toString();
						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					}
					else
					{
						rv = $@"{vCode_gl}~{vMsg_gl}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "ACNO")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable glDt = new FB_Common_Validation().ValidateCustomerAccountNo(p.FieldValue, fMaster, fParameters);
				if (glDt.hasRow())
				{
					string vCode_gl = glDt.Rows[0]["vCode"].toString();
					string vMsg_gl = glDt.Rows[0]["vMsg"].toString();
					if (vCode_gl == "1")
					{
						string lableValue = glDt.Rows[0]["acname"].toString();
						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					}
					else
					{
						rv = $@"{vCode_gl}~{vMsg_gl}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "CUS_ACNO")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().ValidateCustomer_Or_AccountNo(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string InfoType = resDt.Rows[0]["InfoType"].toString();

						if (InfoType == "CUS")
						{
							string lableValue = resDt.Rows[0]["sub_head_name"].toString();
							fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
						}
						else if (InfoType == "ACNO")
						{
							string lableValue = resDt.Rows[0]["acname"].toString();
							fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
						}
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "GLNO_ACNO")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().ValidateGL_Or_AccountNo(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string InfoType = resDt.Rows[0]["InfoType"].toString();

						if (InfoType == "GLNO")
						{
							string lableValue = resDt.Rows[0]["account_name"].toString();
							fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
						}
						else if (InfoType == "ACNO")
						{
							string lableValue = resDt.Rows[0]["acname"].toString();
							fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
						}
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "USER_CODE")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().Validate_UserCode(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string username = resDt.Rows[0]["username"].toString();
						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = username;
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "DIGIT")
			{
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().Validate_UserInputAsNumber(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res != "1")
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "ATYPECODE")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().Validate_ATYPECODE(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string glhead = resDt.Rows[0]["glhead"].toString();
						string CloseYN = resDt.Rows[0]["CloseYN"].toString();
						string fullText = "";
						if (CloseYN == "Y")
						{
							fullText = $@"{glhead} >> <span style=""color:red;"">CLOSED</span>";
						}
						else
						{
							fullText = $@"{glhead}";
						}

						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "ACNO_OWN")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().ValidateAccountNo_OwnBranchOnly(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						//string InfoType = resDt.Rows[0]["InfoType"].toString();

						string lableValue = resDt.Rows[0]["acname"].toString();
						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = lableValue;
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "BRANCHCODE")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().Validate_BRANCHCODE(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string pub_bank_branch = resDt.Rows[0]["pub_bank_branch"].toString();
						string fullText = $@"{pub_bank_branch}";

						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "RM")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().Validate_RM(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string rm_name = resDt.Rows[0]["rm_name"].toString();
						string fullText = $@"{rm_name}";

						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "LCNO")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().Validate_LCNo(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string lcLable_Text = resDt.Rows[0]["lclabelValue"].toString();
						string fullText = $@"{lcLable_Text}";

						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}

			else if (p.Control_Type == "BIC_CODE")
			{

				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = "";
				fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable_Ref = "";

				DataTable resDt = new FB_Common_Validation().Validate_BIC_Code(p.FieldValue, fMaster, fParameters);
				if (resDt.hasRow())
				{
					string vCode_res = resDt.Rows[0]["vCode"].toString();
					string vMsg_res = resDt.Rows[0]["vMsg"].toString();
					if (vCode_res == "1")
					{
						string bank_name_address = resDt.Rows[0]["bank_name_address"].toString();
						string fullText = $@"{bank_name_address}";

						fParameters.Where(r => r.RID == p.RID).FirstOrDefault().FieldValue_Lable = fullText;
					}
					else
					{
						rv = $@"{vCode_res}~{vMsg_res}";
						return rv;
					}
				}


			}
			return rv;
		}

		public string DoCommand(string value, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList, string vCode, string vMsg)
		{
			string rv = "";

			try
			{
				if (!fMaster.Command_Func_Name.isNullOrEmpty())
				{
					AssemblyName assemblyName = new AssemblyName();

					if (File.Exists(fMaster.DLL_Path))
					{
						assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
					}
					else
					{
						Assembly currentAssem = Assembly.GetExecutingAssembly();
						string currntPath = currentAssem.Location;
						string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
						var path = Path.Combine(dllPath, fMaster.DLL_Path);
						assemblyName = AssemblyLoadContext.GetAssemblyName(path);
					}
					//var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
					var assembly = Assembly.Load(assemblyName);
					var type = assembly.GetType(fMaster.Logic_Class);
					object instance = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod(fMaster.Command_Func_Name);
					if (method == null)
					{
						rv = $@"Function Missing !!!";
						return rv;
					}
					var res = (object)method.Invoke(instance, new object[] { value, fMaster, fParameters, ParamValuesList, vCode, vMsg });

				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service DoCommand Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"DoCommand With Error: {ex.Message}.");
				throw ex;
			}

			return rv;
		}


		public DataTable getFormList(string SearchKey, FormMaster fMaster)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = string.Format(@"SELECT RID , FormID 'FormID',FormName 'Form Name',NumberOfColumns Col FROM wv_FormMstr WHERE FormID LIKE '%{0}%' OR FormName LIKE '%{0}%' ", SearchKey);
				//string apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

				//rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				rvDt = getDataTable(sql);

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getFormList Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFormList Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}




		#region Voucher
		public async Task<List<Tuple<string, string>>> Get_ddOperationType(FormMaster fMaster, List<FormFields> fParameters)
		{
			List<Tuple<string, string>> rvList = new List<Tuple<string, string>>();

			try
			{
				//if (fMaster.Voucher_Class.isNullOrEmpty())
				//{
				string sql = string.Format(@"SELECT a.operation_type, a.operation_name Operation_Name FROM wv_FormVoucherList a 
                                                    WHERE a.FormID = '{0}'", fMaster.FormID);
				//string apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

				//DataTable dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				DataTable dt = getDataTable(sql);

				if (dt.hasRow())
				{
					foreach (DataRow dr in dt.Rows)
					{
						Tuple<string, string> p = new Tuple<string, string>(dr["operation_Type"].toString(), dr["Operation_Name"].toString());
						rvList.Add(p);
					}
				}
				else
				{
					Tuple<string, string> p = new Tuple<string, string>("0", "Please Select Voucher Type");
					rvList.Add(p);
				}
				//}
				//else
				//{
				//    var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.Voucher_DLL_Path);
				//    var assembly = Assembly.Load(assemblyName);
				//    var type = assembly.GetType(fMaster.Voucher_Class);
				//    object instance = Activator.CreateInstance(type);
				//    MethodInfo method = type.GetMethod("Get_ddOperationType");
				//    rvList = (List<Tuple<string, string>>)method.Invoke(instance, new object[] { fMaster, fParameters });

				//}






			}
			catch (Exception ex)
			{
				Tuple<string, string> p = new Tuple<string, string>("0", "Error While loading Voucher Type");
				rvList.Add(p);
				fMaster.AddConsoleLog($@"Get_ddOperationType Error: {ex.Message}.");
			}

			return rvList;// Task.FromResult(rvList);
		}

		//public async Task<List<FormVoucherList>> getFomVoucherTabList(FormMaster fMaster, List<FormFields> fParameters)
		//{
		//    List<FormVoucherList> rvList = new List<FormVoucherList>();

		//    try
		//    {
		//        string sql = $@"SELECT a.FormID ,
		//        a.operation_Type ,
		//        a.Status ,
		//        a.Show_In_Tab_YN ,
		//        b.Operation_Name FROM wv_FormVoucherList a, Operation b
		//            WHERE a.operation_Type = b.Operation_Type
		//        AND a.FormID = '{fMaster.FormID}'";

		//        //string apiUrl = GetApiUrl();
		//        //apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
		//        //SpExecute_Entity pObj = new SpExecute_Entity(); 
		//        //pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

		//        //DataTable dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

		//        DataTable dt = getDataTable(sql);

		//        if (dt.hasRow())
		//        {
		//            rvList = dt.ToConvetList<FormVoucherList>();
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        rvList = new List<FormVoucherList>();
		//    }

		//    return rvList;
		//}



		public async Task<Liability_Voucher_Entity> getLiabilityVoucherInfo(FormMaster fMaster, List<FormFields> fParameters, string ddSelectedValue)
		{
			Liability_Voucher_Entity rv = new Liability_Voucher_Entity();

			try
			{
				if (fMaster.Voucher_Class.isNullOrEmpty())
				{

				}
				else
				{

					/*
					AssemblyName assemblyName = new AssemblyName();

					if (File.Exists(fMaster.Voucher_DLL_Path))
					{
						assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.Voucher_DLL_Path);
					}
					else
					{
						Assembly currentAssem = Assembly.GetExecutingAssembly();
						string currntPath = currentAssem.Location;
						string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
						var path = Path.Combine(dllPath, fMaster.Voucher_DLL_Path);
						assemblyName = AssemblyLoadContext.GetAssemblyName(path);
					}
					//var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.Voucher_DLL_Path);
					var assembly = Assembly.Load(assemblyName);
					var type = assembly.GetType(fMaster.Voucher_Class);
					object instance = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod("getLiabilityVoucherInfo");
					rv = (Liability_Voucher_Entity)method.Invoke(instance, new object[] { fMaster, fParameters, ddSelectedValue });

					*/


					DMC_All_Class objInput = new DMC_All_Class();
					objInput.FormID = fMaster.FormID;
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.Edit_RID = "";
					objInput.ChargeVoucherInfo = "";
					objInput.MarginVoucherInfo = "";
					//objInput.paramValuesList = ParamValuesList;
					objInput.CommonVoucherInfo = "";
					//objInput.mSession = mSession;
					objInput.OperationName = "GET_LIABILITY_VOUCHER_INFO";
					objInput.VoucherOperationType = ddSelectedValue;


					DMC_All_Class apiResponseObj = GetApiResponse_DoVoucher(objInput);

					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);
						fParametersSource.CopyPropertiesTo(f);
					}
					apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

					apiResponseObj.liability_Voucher.CopyPropertiesTo(rv);


				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getLiabilityVoucherInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getLiabilityVoucherInfo Error: {ex.Message}.");
				rv = new Liability_Voucher_Entity();
			}

			return rv;
		}

		/* commented by zaman at 20-09-2022 for implementing new code from hira
        public async Task<DataTable> DoLiabilityVoucher(Liability_Voucher_Entity liability)
        {
            DataTable dt = new DataTable();

            try
            {
                //if (fMaster.Del_Func_Name.isNullOrEmpty())
                //{
                //    rv = _doDelete(fMaster, fParameters, Edit_RID);
                //}
                //else
                //{
                //    var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                //    var assembly = Assembly.Load(assemblyName);
                //    var type = assembly.GetType(fMaster.Logic_Class);
                //    object instance = Activator.CreateInstance(type);
                //    MethodInfo method = type.GetMethod(fMaster.Del_Func_Name);
                //    rv = (string)method.Invoke(instance, new object[] { fMaster, fParameters, Edit_RID });

                //}



                string sql = "dwsp_ins_vou_import_export_trn";
                Dictionary<string, object> para = new Dictionary<string, object>();
                para.Add("@bill_no", liability.bill_no);
                para.Add("@Branch_code", liability.Branch_code);
                para.Add("@customer", liability.customer);
                para.Add("@user_code", liability.user_code);
                para.Add("@Sub_Module_Code", liability.Sub_Module_Code);
                para.Add("@Module_Type", liability.Module_Type);
                para.Add("@Operation_Type", liability.Operation_Type);
                para.Add("@gl_dr_accountno", liability.gl_dr_accountno);
                para.Add("@gl_cr_accountno", liability.gl_cr_accountno);
                para.Add("@Lc_No", liability.Lc_No);
                para.Add("@Tdate", liability.Tdate);
                para.Add("@refdate", liability.refdate);
                para.Add("@trn_code", liability.trn_code);
                para.Add("@amount_tk", liability.amount_tk);
                para.Add("@curr_code", liability.curr_code);
                para.Add("@Amount_fc", liability.Amount_fc);
                para.Add("@fcrate", liability.fcrate);
                //para.Add("@Module", liability.Module);
                para.Add("@Module", "GL");
                para.Add("@textremarks", liability.textremarks);




                string apiUrl = GetApiUrl();
                apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySp_Ext");
                SpExecute_Entity pObj = new SpExecute_Entity(); 
                pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
                pObj.pDic = para;
                dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }

            return dt;
        }
        */


		public async Task<DataTable> DoLiabilityVoucher(Liability_Voucher_Entity liability, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList, string IslamicYN)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of DoLiabilityVoucher");
			DataTable dt = new DataTable();

			try
			{

				string sql = $@"exec dwsp_ins_vou_import_export_trn '{liability.bill_no}','{liability.Branch_code}',
'{liability.customer}',{fMaster.mSession.CurrentUser.user_code},'{liability.Sub_Module_Code}','{liability.Module_Type}','{liability.Operation_Type}',
     '{liability.gl_dr_accountno}','{liability.gl_cr_accountno}','{liability.Lc_No}','{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}','{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}','{liability.trn_code}',{liability.amount_tk}
     ,'{liability.curr_code}',{liability.Amount_fc},{liability.fcrate},'GL','{liability.textremarks}'";

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, "");
				fMaster.AddConsoleLog("Query execute Successfully");

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service DoLiabilityVoucher Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"DoLiabilityVoucher Error: {ex.Message}.");
				dt = new DataTable();
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of DoLiabilityVoucher");
			return dt;
		}
		public async Task<List<Charge_Voucher_UI_Entity>> getVoucherInfo(FormMaster fMaster, List<FormFields> fParameters, string operation_type, Voucher_Common_Entity vCom)
		{
			List<Charge_Voucher_UI_Entity> rvList = new List<Charge_Voucher_UI_Entity>();
			try
			{
				fMaster.AddConsoleLog($@"try to retrive voucher information");
				//string sql = string.Format(@"exec dwsp_fe_parameter_voucher_info_with_amt '{0}','{1}','{2}','{3}'", vCom.LC_Type_Code, vCom.module_type, vCom.Curr_Code, vCom.Operation_Type);
				//string sql = string.Format(@"exec dwsp_fe_vou_info_with_amt '{0}','{1}','{2}','{3}','{4}'", vCom.LC_Type_Code, vCom.module_type, vCom.Curr_Code, vCom.Operation_Type);

				string sql = $@"exec dwsp_fe_vou_info_with_amt '{vCom.LC_Type_Code}','{vCom.module_type}','{vCom.Curr_Code}','{vCom.Operation_Type}','{vCom.LC_Reference_No}','{vCom.Bill_Ac_No}','{fMaster.mSession.generalInfo.branch_code}'";


				fMaster.AddConsoleLog($@"Query executed as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());

				//string apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

				//DataTable dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				DataTable dt = getDataTable_Ext(sql, fMaster);

				fMaster.AddConsoleLog($@"Query executed successfully. {dt.Rows.Count} rows retruned.");

				rvList = dt.ToConvetList<Charge_Voucher_UI_Entity>();


				string gl_Accounts = "";
				string dp_ln_accounts = "";


				foreach (DataRow dr in dt.Rows)
				{
					string Accountno = dr["Accountno"].toString().toTrim();
					string moduule = dr["Module"].toString().toTrim();

					if (!Accountno.isNullOrEmpty())
					{
						if (moduule == "GL")
						{
							if (gl_Accounts.isNullOrEmpty())
							{
								gl_Accounts = $@"'{Accountno}'";
							}
							else
							{
								gl_Accounts = $@"{gl_Accounts},'{Accountno}'";
							}
						}
						else
						{
							if (dp_ln_accounts.isNullOrEmpty())
							{
								dp_ln_accounts = $@"'{Accountno}'";
							}
							else
							{
								dp_ln_accounts = $@"{dp_ln_accounts},'{Accountno}'";
							}
						}
					}
				}


				DataTable gl_dt = new DataTable();
				DataTable dp_ln_dt = new DataTable();


				if (!gl_Accounts.isNullOrEmpty())
				{
					sql = $@"SELECT accountno,curr_code FROM glhead WHERE accountno IN ({gl_Accounts})";
					fMaster.AddConsoleLog("executing GL Account Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					gl_dt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog("GL Account Query execute Successfully");
				}

				if (!dp_ln_accounts.isNullOrEmpty())
				{
					fMaster.AddConsoleLog("executing DP Account Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					sql = $@"SELECT accountno,curr_code FROM cus_ac_1 WHERE accountno IN ({dp_ln_accounts})";
					dp_ln_dt = getDataTable_Ext(sql, fMaster);
					fMaster.AddConsoleLog("DP Account Query execute Successfully");
				}


				if (gl_dt.hasRow())
				{
					foreach (DataRow dr in gl_dt.Rows)
					{
						string curr_code = dr["curr_code"].toString().toTrim();
						string accountno = dr["accountno"].toString().toTrim();

						if (curr_code.In("BDT", "TK"))
						{
							rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).fcyn = "N";
							//rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).input_rate_yn = "N";
						}
						else
						{
							rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).fcyn = "Y";
							//rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).input_rate_yn = "Y";
						}
					}
				}

				if (dp_ln_dt.hasRow())
				{
					foreach (DataRow dr in gl_dt.Rows)
					{
						string curr_code = dr["curr_code"].toString().toTrim();
						string accountno = dr["accountno"].toString().toTrim();

						if (curr_code.In("BDT", "TK"))
						{
							rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).fcyn = "N";
							//rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).input_rate_yn = "N";
						}
						else
						{
							rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).fcyn = "Y";
							//rvList.FirstOrDefault(r => r.Accountno.toTrim() == accountno).input_rate_yn = "Y";
						}
					}
				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getVoucherInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getVoucherInfo Erorr >> {ex.Message}");

			}

			fMaster.AddConsoleLog($@"Successfully Execute try to retrive voucher information");
			return rvList;
		}

		public async Task<DataTable> DoChargeVoucher(Voucher_Common_Entity vCom, FormMaster fMaster)
		{
			DataTable rvDt = new DataTable();
			try
			{
				if (vCom.CustomerRemark.isNullOrEmpty())
				{
					vCom.CustomerRemark = "";
				}

				//dwsp is not used due to  begin trsansaction and rollback is not used in dwsp

				/*
                string sql = $@"EXEC dwsp_auto_trn_insert_with_remark '{vCom.Branch_Code}','{vCom.Server_Date.ToString("dd-MMM-yyyy")}',{vCom.User_Code},
                                        '{vCom.LC_Reference_No.Replace(',', '^')}','{vCom.LC_Type_Code}','{vCom.module_type}','{vCom.Bill_Ac_No.Replace(',', '^')}',
                                        {vCom.Amount_FC},'{vCom.Curr_Code}',{vCom.FC_Rate},'{vCom.Operation_Type}','{vCom.FCRate_Type}','{vCom.Customer}',
                                        '{vCom.Bank_Code}','{vCom.VoucherInfo}','{vCom.CustomerRemark.Replace(',', '^')}',
                                        '{vCom.AddMoreRemarkYN}','{vCom.Current_FCRate_AppliedYN}','{vCom.Account_Wise_CurrencyYN}'";
                */

				string sql = $@"EXEC dwsp_auto_trn_insert_with_remark '{vCom.Branch_Code}','{vCom.Server_Date.ToString("dd-MMM-yyyy")}',{vCom.User_Code},
                                        '{vCom.LC_Reference_No.Replace(',', '^')}','{vCom.LC_Type_Code}','{vCom.module_type}','{vCom.Bill_Ac_No.Replace(',', '^')}',
                                        {vCom.Amount_FC},'{vCom.Curr_Code}',{vCom.FC_Rate},'{vCom.Operation_Type}','{vCom.FCRate_Type}','{vCom.Customer}',
                                        '{vCom.Bank_Code}','{vCom.VoucherInfo}','{vCom.CustomerRemark.Replace(',', '^')}',
                                        'T','{vCom.Current_FCRate_AppliedYN}','{vCom.Account_Wise_CurrencyYN}'";

				fMaster.AddConsoleLog($"Going to execute query >> {sql}");

				rvDt = getDataTable_Ext(sql, "");

			}
			catch (Exception ex)
			{
				//select -99 as Transaction_Status, ERROR_MESSAGE() as Transaction_Msg, '' as batchno
				DataRow dr = rvDt.NewRow();
				dr["Transaction_Status"] = -1;
				dr["Transaction_Msg"] = ex.Message;
				dr["batchno"] = "";
				rvDt.Rows.Add(dr);

			}

			return rvDt;
		}


		public async Task<Voucher_Common_Entity> getVoucherReferenceNumber(FormMaster fMaster, List<FormFields> fParameters, string ddSelectedValue)
		{
			Voucher_Common_Entity vCom = new Voucher_Common_Entity();

			if (fMaster.Voucher_Class.isNullOrEmpty())
			{

			}
			else
			{
				/*
				AssemblyName assemblyName = new AssemblyName();

				if (File.Exists(fMaster.Voucher_DLL_Path))
				{
					assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.Voucher_DLL_Path);
				}
				else
				{
					Assembly currentAssem = Assembly.GetExecutingAssembly();
					string currntPath = currentAssem.Location;
					string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
					var path = Path.Combine(dllPath, fMaster.Voucher_DLL_Path);
					assemblyName = AssemblyLoadContext.GetAssemblyName(path);
				}
				//var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.Voucher_DLL_Path);
				var assembly = Assembly.Load(assemblyName);
				var type = assembly.GetType(fMaster.Voucher_Class);
				object instance = Activator.CreateInstance(type);
				MethodInfo method = type.GetMethod("getVoucherReferenceNumber");
				vCom = (Voucher_Common_Entity)method.Invoke(instance, new object[] { fMaster, fParameters, ddSelectedValue });
				*/


				DMC_All_Class objInput = new DMC_All_Class();
				objInput.FormID = fMaster.FormID;
				objInput.fMaster = fMaster;
				objInput.Fields_List = fParameters;
				objInput.Edit_RID = "";
				objInput.ChargeVoucherInfo = "";
				objInput.MarginVoucherInfo = "";
				//objInput.paramValuesList = ParamValuesList;
				objInput.CommonVoucherInfo = "";
				//objInput.mSession = mSession;//getVoucherReferenceNumber
				objInput.OperationName = "GET_VOUCHER_REF_NO";
				objInput.VoucherOperationType = ddSelectedValue;


				DMC_All_Class apiResponseObj = GetApiResponse_DoVoucher(objInput);

				foreach (FormFields f in fParameters)
				{
					FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);
					fParametersSource.CopyPropertiesTo(f);
				}
				apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

				apiResponseObj.voucher_Common_Info.CopyPropertiesTo(vCom);



			}

			return vCom;
		}

		public async Task<DataTable> temporary_transaction_Status(string batchno, string Reference_No)
		{
			DataTable rvDt = new DataTable();

			//string sql = $@"SELECT dbo.ALLTRIM(dbo.FB_NUMBER_TO_STRING(traceno)) as traceno, dr_cr,GLAccountName,accountno,
			//                        Amount_fc,fcrate,amount_tk,Tdate,curr_code,remark,customer,trn_code,refdate,Cheque_no,cheque_date,batchno,Operation_Type 
			//                        FROM temporary_transaction WHERE batchno=dbo.ALLTRIM('{batchno}')AND Reference_No=dbo.ALLTRIM('{Reference_No}')";

			string sql = $@"exec dwsp_Batch_Info_From_Temp_Trn '{batchno}', '{Reference_No}'";

			//string apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
			//SpExecute_Entity pObj = new SpExecute_Entity(); 
			//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

			//rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

			rvDt = getDataTable_Ext(sql, "");

			return rvDt;
		}

		public async Task<DataTable> getFullTransactionLegs(Voucher_Common_Entity vCom, string batchNo)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = $@"SELECT dbo.alltrim(DBO.FBSUBSTR(traceno,16,0)) as traceno, dr_cr,accountno,
                     Amount_fc,fcrate,amount_tk,Tdate,curr_code,remark,customer,trn_code,refdate,Cheque_no,cheque_date,batchno,Operation_Type 
                     FROM fe_lc_import_export_trn WHERE batchno='{batchNo}' AND Reference_No='{vCom.LC_Reference_No}' 
                                                        AND bill_no='{vCom.Bill_Ac_No}' AND Tdate='{vCom.Server_Date.ToString("dd-MMM-yyyy")}'";

				//string apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;

				//rvDt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				rvDt = getDataTable_Ext(sql, "");

			}
			catch (Exception ex)
			{
				rvDt = new DataTable();
			}

			return rvDt;
		}


		public async Task<DataTable> TrnApply(Voucher_Common_Entity vCom, string batchNo, FormMaster fMaster)
		{
			DataTable rvDt = new DataTable();
			try
			{
				/* commented at 14-09-2022
                //dwsp is not used due to  begin trsansaction and rollback is not used in dwsp
                string sql = $@"EXEC sp_Multiple_trn_apply '{vCom.Branch_Code}','{vCom.Server_Date.ToString("dd-MMM-yyyy")}', '{batchNo}',
                                '{vCom.LC_Type_Code}','{vCom.Operation_Type}','{vCom.LC_Reference_No.Replace(',', '^')}','{vCom.Bill_Ac_No.Replace(',', '^')}','{vCom.Customer}'";
                */

				string sql = $@"EXEC dwsp_TF_Transaction_Apply '{vCom.Branch_Code}','{vCom.Server_Date.ToString("dd-MMM-yyyy")}', '{batchNo}',
                                '{vCom.LC_Type_Code}','{vCom.Operation_Type}','{vCom.LC_Reference_No.Replace(',', '^')}',
                                '{vCom.Bill_Ac_No.Replace(',', '^')}','{vCom.Customer}Y'";


				rvDt = getDataTable_Ext(sql, "");

			}
			catch (Exception ex)
			{
				//Transaction_Status, @tpmsg as Transaction_Msg
				DataRow dr = rvDt.NewRow();
				dr["Transaction_Status"] = -1;
				dr["Transaction_Msg"] = ex.Message;

				rvDt.Rows.Add(dr);
			}

			return rvDt;
		}


		public async Task<DataTable> DoTrnAndAppy(Voucher_Common_Entity vCom)
		{
			DataTable rvDt = new DataTable();

			try
			{
				string sql = $@"EXEC dwsp_fx_trn_and_apply '{vCom.Branch_Code}','{vCom.Server_Date.ToString("dd-MMM-yyyy")}',{vCom.User_Code},
                                        '{vCom.LC_Reference_No.Replace(',', '^')}','{vCom.LC_Type_Code}','{vCom.module_type}','{vCom.Bill_Ac_No.Replace(',', '^')}',
                                        {vCom.Amount_FC},'{vCom.Curr_Code}',{vCom.FC_Rate},'{vCom.Operation_Type}','{vCom.FCRate_Type}','{vCom.Customer}Y',
                                        '{vCom.Bank_Code}','{vCom.VoucherInfo}','{vCom.CustomerRemark.Replace(',', '^')}',
                                        'T','{vCom.Current_FCRate_AppliedYN}','{vCom.Account_Wise_CurrencyYN}'";


				rvDt = getDataTable_Ext(sql, "");

			}
			catch (Exception ex)
			{
				//select -99 as Transaction_Status, ERROR_MESSAGE() as Transaction_Msg, '' as batchno
				rvDt = new DataTable();
				rvDt.Columns.Add("vCode");
				rvDt.Columns.Add("vMsg");

				DataRow dr = rvDt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;

				rvDt.Rows.Add(dr);
			}

			return rvDt;
		}




		#endregion Voucher


		public async Task<DataTable> getFormOperations(FormMaster fMaster, List<FormFields> fParameters)
		{
			DataTable dt = new DataTable();
			try
			{
				if (fMaster.ExtentionFormYN == "N")
				{
					if (Form_Operation_CacheYN == "Y")
					{
						//string APPID = "APPID".getSettingsValue();
						//bool ax = APPID.doCache_Form_Operation();

						//var op_list = fMaster.FormID.getForm_Operation();
						//if (op_list != null)
						//{
						//	dt = op_list.ToDataTable();
						//}
					}
					else
					{
						string Csql = string.Format(
							@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}'", fMaster.FormID);
						//string apiUrl = GetApiUrl();
						//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
						//SpExecute_Entity pObj3 = new SpExecute_Entity();
						//pObj3.sp_name = Csql;
						//dt = apiUrl.PostAsync<DataTable>(pObj3);


						dt = getDataTable(Csql, DMC_DB);
					}

				}
				else
				{
					if (FX_Form_Operation_CacheYN == "Y")
					{
						//string APPID = "APPID".getSettingsValue();
						//bool ax = APPID.doCache_FX_Form_Operation();

						//var op_list = fMaster.FormID.getFX_Form_Operation();
						//if (op_list != null)
						//{
						//	dt = op_list.ToDataTable();
						//}
					}
					else
					{
						string Csql = string.Format(
							@"SELECT * FROM FX_Form_Operation WHERE FormID = '{0}'", fMaster.FormID);
						dt = getDataTable_Ext(Csql, DMC_DB);
					}
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getFormOperations Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFormOperations Error: {ex.Message}.");
				dt = new DataTable();
			}


			return dt;
		}


		/* working code commented by zaman  at 20-Jan-2024
        public async Task<DataTable> getUnAuthList(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, MySession mSession)
        {
            DataTable rvDt = new DataTable();
            try
            {
                string sql1 = $@"SELECT * FROM wv_FormOperation WHERE FormID = '{fMaster.FormID}'";

                DataTable dt = sql1.getDataTable(DMC_DB);
                if (dt.hasRow())
                {
                    fOperation = dt.ToConvetList<Form_Operation>();
                }

                string spName = fOperation.FirstOrDefault(r => r.FormOperation == "UNAUTHLIST").sp_name;

                string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
                string sql = string.Format(@"exec {0} {1}", spName, values);

                rvDt = getDataTable_Ext(sql, fMaster);
            }
            catch (Exception ex)
            {
                QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getUnAuthList Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
                fMaster.AddConsoleLog($@"getUnAuthList Error: {ex.Message}.");
                rvDt = new DataTable();
            }

            return rvDt;
        }
        */


		public async Task<DataTable> getUnAuthList(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, MySession mSession)
		{
			DataTable rvDt = new DataTable();

			try
			{
				string sql = "";

				sql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'UNAUTH_LIST'";
				DataTable dtOp = sql.getDataTable(DMC_DB);

				if (dtOp.hasRow())
				{
					var logic_type = dtOp.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting Custome Authorize Operation.");

					if (logic_type == "CLASS")
					{
						//logic_type == "CLASS"

						string DBdllPath = dtOp.Rows[0]["DLL_Path"].toString();
						string className = dtOp.Rows[0]["Logic_Class"].toString();
						string methodName = dtOp.Rows[0]["Function_Name"].toString();

						AssemblyName assemblyName = new AssemblyName();
						if (File.Exists(DBdllPath))
						{
							assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
						}
						else
						{
							Assembly currentAssem = Assembly.GetExecutingAssembly();
							string currntPath = currentAssem.Location;
							string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
							var path = Path.Combine(dllPath, DBdllPath);
							assemblyName = AssemblyLoadContext.GetAssemblyName(path);
						}


						var assembly = Assembly.Load(assemblyName);
						var type = assembly.GetType(className);
						object instance = Activator.CreateInstance(type);
						MethodInfo method = type.GetMethod(methodName);

						rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fParameters });


					}//end class logic
					else
					{
						//logic_type == "SQL"

						string spName = dtOp.Rows[0]["sp_name"].toString();
						string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
						sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);
					}
				}
				else
				{
					//same as previous
					string sql1 = $@"SELECT * FROM wv_FormOperation WHERE FormID = '{fMaster.FormID}'";

					DataTable dt = sql1.getDataTable(DMC_DB);
					if (dt.hasRow())
					{
						fOperation = dt.ToConvetList<Form_Operation>();
					}

					string spName = fOperation.FirstOrDefault(r => r.FormOperation == "UNAUTHLIST").sp_name;

					string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
					sql = string.Format(@"exec {0} {1}", spName, values);

					rvDt = getDataTable_Ext(sql, fMaster);
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getUnAuthList Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getUnAuthList Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}
		public async Task<DataTable> doAuthorize(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = "";
				string moudule = "";
				string SelectedFormId = "";

				if (fMaster.FormID == "ALL_AUTH")
				{
					DataRow[] drs = fMaster.unAuthDt.Select($@"Accountno = '{AuthorizeKey}'");
					if (drs != null && drs.Length > 0)
					{
						moudule = drs[0]["Module"].toString();
						SelectedFormId = drs[0]["FormId"].toString();
					}


					sql = $@"exec dwsp_get_Auth_Main_Routine '{SelectedFormId}','{fMaster.lc_type_code}','{fMaster.Module}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

				}
				else
				{
					sql = $@"exec dwsp_get_Auth_Main_Routine '{fMaster.FormID}','{fMaster.lc_type_code}','{fMaster.Module}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

				}
				DataTable dt = getDataTable_Ext(sql, fMaster);
				if (dt.hasRow())
				{
					// for Authorize Class







					var logic_type = dt.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting Custome Authorize Operation.");

					if (logic_type == "CLASS")
					{
						//logic_type == "CLASS"


						/* commented at 18-10-2022
                        //string dllPath = dt.Rows[0]["DLL_Path"].toString();
                        //var assemblyName = AssemblyLoadContext.GetAssemblyName(dllPath);
                        //var assembly = Assembly.Load(assemblyName);
                        //var type = assembly.GetType(dt.Rows[0]["Logic_Class"].toString());//assembly.GetType(fMaster.Logic_Class);
                        //object instance = Activator.CreateInstance(type);
                        //MethodInfo method = type.GetMethod(dt.Rows[0]["Function_Name"].toString());//type.GetMethod(fMaster.Save_Func_Name);

                        string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
                        AssemblyName assemblyName = new AssemblyName();
                        if (File.Exists(DBdllPath))
                        {
                            assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
                        }
                        else
                        {
                            Assembly currentAssem = Assembly.GetExecutingAssembly();
                            string currntPath = currentAssem.Location;
                            string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
                            var path = Path.Combine(dllPath, DBdllPath);
                            assemblyName = AssemblyLoadContext.GetAssemblyName(path);
                        }

                        var assembly = Assembly.Load(assemblyName);
                        var type = assembly.GetType(dt.Rows[0]["Logic_Class"].toString());//assembly.GetType(fMaster.Logic_Class);
                        object instance = Activator.CreateInstance(type);
                        MethodInfo method = type.GetMethod(dt.Rows[0]["Function_Name"].toString());//type.GetMethod(fMaster.Save_Func_Name);


                        rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fParameters, fOperation, AuthorizeKey, mSession });
                        */




						//FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession

						/* live and working 01-01-2024
                        DMC_All_Class objInput = new DMC_All_Class();
                        objInput.fMaster = fMaster;
                        objInput.Fields_List = fParameters;
                        objInput.fOperation = fOperation;
                        //objInput.AuthorizeKey = AuthorizeKey;
                        objInput.AuthorizeKey = AuthorizeKey.Replace(",", "^");
                        objInput.mSession = mSession;
                        objInput.OperationName = "AUTH";
                        objInput.dt = dt;

                        rvDt = GetApiResponse_AUTH(objInput);


                        if (rvDt.hasRow())
                        {
                            fMaster.AddConsoleLog($@"Ending Custome Authorize Operation with result as >> vCode({rvDt.Rows[0]["vCode"]}) and vMsg({rvDt.Rows[0]["vMsg"]})");
                        }
                        else
                        {
                            fMaster.AddConsoleLog($@"Ending Custome Authorize Operation with result as >> nothing returned");
                        }
                        */

						DMC_All_Class objInput = new DMC_All_Class();
						objInput.fMaster = fMaster;
						objInput.Fields_List = fParameters;
						objInput.fOperation = fOperation;
						//objInput.AuthorizeKey = AuthorizeKey;
						objInput.AuthorizeKey = AuthorizeKey.Replace(",", "^");
						objInput.mSession = mSession;
						objInput.OperationName = "AUTH";
						objInput.dt = dt;

						DMC_All_Class apiResponseObj = GetApiResponse_General(objInput, "DoAuth_FromEntryScreen");

						apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

						rvDt = apiResponseObj.Auth_rvDt;
						if (rvDt.hasRow())
						{
							fMaster.AddConsoleLog($@"Ending Custome Authorize Operation with result as >> vCode({rvDt.Rows[0]["vCode"]}) and vMsg({rvDt.Rows[0]["vMsg"]})");
						}
						else
						{
							fMaster.AddConsoleLog($@"Ending Custome Authorize Operation with result as >> nothing returned");
						}

					}
					else
					{
						//logic_type == "SQL"
						string spName = dt.Rows[0]["sp_name"].toString();

						//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
						string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
						sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);

					}
				}
				else
				{
					if (fMaster.FormID == "ALL_AUTH")
					{
						List<Form_Operation> fOpe = new List<Form_Operation>();
						sql = $@"SELECT * FROM Form_Operation WHERE FormID='{SelectedFormId}'";
						dt = sql.getDataTable(DMC_DB);
						if (dt.hasRow())
						{
							fOpe = dt.ToConvetList<Form_Operation>();
						}

						if (fOpe.Any(r => r.FormOperation == "AUTH_EXT"))
						{
							//New Authorize sp execution
							string spName = fOpe.FirstOrDefault(r => r.FormOperation == "AUTH_EXT").sp_name;

							//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
							string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
							sql = string.Format(@"exec {0} {1}", spName, values);

							rvDt = getDataTable_Ext(sql, fMaster);

						}
						else
						{
							//OLD Authorize SP Execution with fixed parameter

							string tDAteValue = mSession.getSessionValueByToken(mSession, "TDATE");

							string spName = fOpe.FirstOrDefault(r => r.FormOperation == "AUTH").sp_name;
							//string sql = $@"exec {spName} '{AuthorizeKey}',{mSession.CurrentUser.user_code},'{mSession.CurrentUser.branch_code}','{tDAteValue}'";
							//sql = $@"exec {spName} '{AuthorizeKey}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{tDAteValue}'";
							sql = $@"exec {spName} '{AuthorizeKey.Replace(",", "^")}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{tDAteValue}'";

							rvDt = getDataTable_Ext(sql, fMaster);
						}

					}
					else
					{
						// As previous (OLD process)
						if (fOperation.Any(r => r.FormOperation == "AUTH_EXT"))
						{
							//New Authorize sp execution
							string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTH_EXT").sp_name;

							//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
							string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
							sql = string.Format(@"exec {0} {1}", spName, values);

							rvDt = getDataTable_Ext(sql, fMaster);

						}
						else
						{
							//OLD Authorize SP Execution with fixed parameter

							if (fOperation.Any(r => r.FormOperation == "AUTH"))
							{
								string tDAteValue = mSession.getSessionValueByToken(mSession, "TDATE");

								string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTH").sp_name;
								//string sql = $@"exec {spName} '{AuthorizeKey}',{mSession.CurrentUser.user_code},'{mSession.CurrentUser.branch_code}','{tDAteValue}'";
								//sql = $@"exec {spName} '{AuthorizeKey}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{tDAteValue}'";
								sql = $@"exec {spName} '{AuthorizeKey.Replace(",", "^")}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{tDAteValue}'";

								rvDt = getDataTable_Ext(sql, fMaster);
							}
						}

					}



					try
					{
						#region Local Find Data
						/* commented due to implement DB transaction uisng moudle(FrontEnd)
                        if (rvDt.hasRow())
                        {
                            string vCode_auth = rvDt.Rows[0]["vCode"].toString();
                            string vMsg_auth = rvDt.Rows[0]["vMsg"].toString();


                            if (vCode_auth == "1")
                            {


                                string Fsql = "";

                                string tableName = fMaster.TblName;

                                Fsql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation in ('AUTH','AUTH_EXT')",
                                    fMaster.FormID);


                                DataTable jobList_DT = getDataTable_Ext(Fsql);

                                if (jobList_DT.hasRow())
                                {
                                    foreach (DataRow dr in jobList_DT.Rows)
                                    {
                                        string spName = "";
                                        spName = dr["sp_name"].toString();

                                        string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, $"LOCAL_JOB_SP~{AuthorizeKey}");
                                        Fsql = string.Format(@"exec {0} {1}", spName, values);

                                        DataTable local_dt = getDataTable_Ext(Fsql);

                                    }//foreach (DataRow dr in jobList_DT.Rows)


                                }//if (jobList_DT.hasRow())




                            }
                        }
                        */
						#endregion
					}
					catch (Exception ex)
					{
						fMaster.AddConsoleLog($@"doAuthorize LocalFindData Block Error: {ex.Message}.");
					}

				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service doAuthorize Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"doAuthorize Error: {ex.Message}.");

				rvDt = new DataTable();
				rvDt.Columns.Add("vCode");
				rvDt.Columns.Add("vMsg");
				DataRow dr = rvDt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;
				rvDt.Rows.Add(dr);
			}

			#region Process Alert

			try
			{
				if (rvDt.hasRow())
				{
					string sql = "";
					string auth_vCode = rvDt.Rows[0]["vCode"].toString();
					if (auth_vCode == "1")
					{
						DataTable dtTemp = new FB_Common_Logics().SendAlert(AuthorizeKey, fMaster, fParameters);
					}
				}
			}
			catch (Exception exx)
			{
				fMaster.AddConsoleLog($@"doAuthorize process alert block has Error: {exx.Message}.");
				exx.Message.toWriteLog();
			}

			#endregion Process Alert

			return rvDt;
		}
		public async Task<DataTable> doUnAuthorize(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{

				string sql = "";

				sql = $@"exec dwsp_get_unAuth_Main_Routine '{fMaster.FormID}','{fMaster.lc_type_code}','{fMaster.Module}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";
				DataTable dt = getDataTable_Ext(sql, fMaster);
				if (dt.hasRow())
				{
					// for UnAuthorize Class

					var logic_type = dt.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting Custome Authorize Operation.");

					if (logic_type == "CLASS")
					{
						//logic_type == "CLASS"


						/* commented at 18-10-2022
                        //var assemblyName = dt.Rows[0]["DLL_Path"].toString();
                        string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
                        AssemblyName assemblyName = new AssemblyName();
                        if (File.Exists(DBdllPath))
                        {
                            assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
                        }
                        else
                        {
                            Assembly currentAssem = Assembly.GetExecutingAssembly();
                            string currntPath = currentAssem.Location;
                            string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
                            var path = Path.Combine(dllPath, DBdllPath);
                            assemblyName = AssemblyLoadContext.GetAssemblyName(path);
                        }

                        var assembly = Assembly.Load(assemblyName);
                        var type = assembly.GetType(dt.Rows[0]["Logic_Class"].toString());//assembly.GetType(fMaster.Logic_Class);
                        object instance = Activator.CreateInstance(type);
                        MethodInfo method = type.GetMethod(dt.Rows[0]["Function_Name"].toString());//type.GetMethod(fMaster.Save_Func_Name);


                        rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fParameters, fOperation, AuthorizeKey, mSession });
                        */


						/* live and working 01-01-2024
                        DMC_All_Class objInput = new DMC_All_Class();
                        objInput.fMaster = fMaster;
                        objInput.Fields_List = fParameters;
                        objInput.fOperation = fOperation;
                        //objInput.AuthorizeKey = AuthorizeKey;
                        objInput.AuthorizeKey = AuthorizeKey.Replace(",", "^");
                        objInput.mSession = mSession;
                        objInput.OperationName = "UNAUTH";
                        objInput.dt = dt;

                        rvDt = GetApiResponse_AUTH(objInput);




                        if (rvDt.hasRow())
                        {
                            fMaster.AddConsoleLog($@"Ending Custome Authorize Operation with result as >> vCode({rvDt.Rows[0]["vCode"]}) and vMsg({rvDt.Rows[0]["vMsg"]})");
                        }
                        else
                        {
                            fMaster.AddConsoleLog($@"Ending Custome Authorize Operation with result as >> nothing returned");
                        }
                        */


						DMC_All_Class objInput = new DMC_All_Class();
						objInput.fMaster = fMaster;
						objInput.Fields_List = fParameters;
						objInput.fOperation = fOperation;
						//objInput.AuthorizeKey = AuthorizeKey;
						objInput.AuthorizeKey = AuthorizeKey.Replace(",", "^");
						objInput.mSession = mSession;
						objInput.OperationName = "UNAUTH";
						objInput.dt = dt;

						DMC_All_Class apiResponseObj = GetApiResponse_General(objInput, "DoAuth_FromEntryScreen");

						apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

						rvDt = apiResponseObj.Auth_rvDt;
						if (rvDt.hasRow())
						{
							fMaster.AddConsoleLog($@"Ending Custome UnAuthorize Operation with result as >> vCode({rvDt.Rows[0]["vCode"]}) and vMsg({rvDt.Rows[0]["vMsg"]})");
						}
						else
						{
							fMaster.AddConsoleLog($@"Ending Custome UnAuthorize Operation with result as >> nothing returned");
						}


					}
					else
					{
						//logic_type == "SQL"
						string spName = dt.Rows[0]["sp_name"].toString();

						//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
						string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
						sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);

					}
				}
				else
				{
					// As previous (OLD process)



					if (fOperation.Any(r => r.FormOperation == "UNAUTH_EXT"))
					{
						//New Authorize sp execution
						string spName = fOperation.FirstOrDefault(r => r.FormOperation == "UNAUTH_EXT").sp_name;

						//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
						string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
						sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);

					}
					else
					{
						//OLD Authorize SP Execution with fixed parameter

						if (fOperation.Any(r => r.FormOperation == "UNAUTH"))
						{

							string tDAteValue = mSession.getSessionValueByToken(mSession, "TDATE");

							string spName = fOperation.FirstOrDefault(r => r.FormOperation == "UNAUTH").sp_name;
							//sql = $@"exec {spName} '{AuthorizeKey}',{mSession.CurrentUser.user_code},'{mSession.CurrentUser.branch_code}','{tDAteValue}'";
							//sql = $@"exec {spName} '{AuthorizeKey}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{tDAteValue}'";
							sql = $@"exec {spName} '{AuthorizeKey.Replace(",", "^")}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{tDAteValue}'";

							rvDt = getDataTable_Ext(sql, fMaster);
						}
					}


					try
					{
						#region Local Find Data
						if (rvDt.hasRow())
						{
							string vCode_auth = rvDt.Rows[0]["vCode"].toString();
							string vMsg_auth = rvDt.Rows[0]["vMsg"].toString();


							if (vCode_auth == "1")
							{


								string Fsql = "";

								string tableName = fMaster.TblName;

								Fsql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation in ('UNAUTH','UNAUTH_EXT')",
									fMaster.FormID);


								DataTable jobList_DT = getDataTable_Ext(Fsql, DMC_DB);

								if (jobList_DT.hasRow())
								{
									foreach (DataRow dr in jobList_DT.Rows)
									{
										string spName = "";
										spName = dr["sp_name"].toString();

										//string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, $"LOCAL_JOB_SP~{AuthorizeKey}");
										string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, $"LOCAL_JOB_SP~{AuthorizeKey.Replace(",", "^")}");
										Fsql = string.Format(@"exec {0} {1}", spName, values);

										DataTable local_dt = getDataTable_Ext(Fsql, fMaster);

									}//foreach (DataRow dr in jobList_DT.Rows)


								}//if (jobList_DT.hasRow())




							}
						}
						#endregion
					}
					catch (Exception ex)
					{
						QueryExecution.InsertError2DB("", ex.Message, $"DMC Service doUnAuthorize Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
						fMaster.AddConsoleLog($@"doUnAuthorize execute local job block Error: {ex.Message}.");
					}
				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, "DMC Service doUnAuthorize Method");
				fMaster.AddConsoleLog($@"doUnAuthorize Error: {ex.Message}.");

				rvDt = new DataTable();
				rvDt.Columns.Add("vCode");
				rvDt.Columns.Add("vMsg");
				DataRow dr = rvDt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;
				rvDt.Rows.Add(dr);
			}

			return rvDt;
		}

		/* working code commented by zaman at 20-Jan-2024
        public async Task<DataTable> getAuthPreviewInfo(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
        {
            DataTable rvDt = new DataTable();
            try
            {
                if (fOperation.Any(r => r.FormOperation == "AUTHINFO_EXT"))
                {
                    //New Authorize sp execution
                    string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHINFO_EXT").sp_name;

                    //string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
                    string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
                    string sql = string.Format(@"exec {0} {1}", spName, values);

                    rvDt = getDataTable_Ext(sql, fMaster);

                }
                else
                {
                    //OLD Authorize SP Execution with fixed parameter

                    string tDAteValue = mSession.getSessionValueByToken(mSession, "TDATE");

                    string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHINFO").sp_name;

                    string sql = $@"exec {spName} '{AuthorizeKey.Replace(",", "^")}'";

                    rvDt = getDataTable_Ext(sql, fMaster);
                }
            }
            catch (Exception ex)
            {
                QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getAuthPreviewInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
                fMaster.AddConsoleLog($@"getAuthPreviewInfo Error: {ex.Message}.");
                rvDt = new DataTable();
            }

            return rvDt;
        }
        */

		public async Task<DataTable> getAuthPreviewInfo(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sqlOp = "";

				sqlOp = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'AUTH_PREVIEW_INFO'";
				DataTable dtOp = sqlOp.getDataTable(DMC_DB);

				if (dtOp.hasRow())
				{
					var logic_type = dtOp.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting Custome Authorize Operation.");

					if (logic_type == "CLASS")
					{
						//logic_type == "CLASS"

						string DBdllPath = dtOp.Rows[0]["DLL_Path"].toString();
						string className = dtOp.Rows[0]["Logic_Class"].toString();
						string methodName = dtOp.Rows[0]["Function_Name"].toString();

						AssemblyName assemblyName = new AssemblyName();
						if (File.Exists(DBdllPath))
						{
							assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
						}
						else
						{
							Assembly currentAssem = Assembly.GetExecutingAssembly();
							string currntPath = currentAssem.Location;
							string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
							var path = Path.Combine(dllPath, DBdllPath);
							assemblyName = AssemblyLoadContext.GetAssemblyName(path);
						}


						var assembly = Assembly.Load(assemblyName);
						var type = assembly.GetType(className);
						object instance = Activator.CreateInstance(type);
						MethodInfo method = type.GetMethod(methodName);

						rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fParameters, AuthorizeKey });


					}//end class logic
					else
					{
						//logic_type == "SQL"

						string spName = dtOp.Rows[0]["sp_name"].toString();
						string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
						sqlOp = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sqlOp, fMaster);
					}
				}
				else
				{
					if (fOperation.Any(r => r.FormOperation == "AUTHINFO_EXT"))
					{
						//New Authorize sp execution
						string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHINFO_EXT").sp_name;

						//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
						string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
						string sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);

					}
					else
					{
						//OLD Authorize SP Execution with fixed parameter

						string tDAteValue = mSession.getSessionValueByToken(mSession, "TDATE");

						string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHINFO").sp_name;

						string sql = $@"exec {spName} '{AuthorizeKey.Replace(",", "^")}'";

						rvDt = getDataTable_Ext(sql, fMaster);
					}

					string sql_Entry = $@"SELECT * FROM Form_Meta_Info WHERE Status = 1 and Meta_Key = 'AUTH_ENTRY_SCREEN' and Meta_ID = '{fMaster.FormID}'";
					DataTable dt_entry = sql_Entry.getDataTable(DMC_DB);
					if (dt_entry.hasRow())
					{
						fMaster.EntryFormID = dt_entry.Rows[0]["Meta_Value"].toString();
						fMaster.EntryFormDoFindText = AuthorizeKey;
						fMaster.ReloadEntryFormYN = "Y";
					}
				}


				#region Extra Tab info

				try
				{
					fMaster.AuthFormTabList = new List<AuthorizeFormTabEntity>();


					string spName = $@"dwsp_auth_tabList_{fMaster.FormID}";
					string spValues = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
					string sql = $@"exec {spName} {spValues}";
					DataTable dt = sql.getDataTable();
					if (dt.hasRow())
					{
						foreach (DataRow dr in dt.Rows)
						{
							string Tab_Name = dr["Tab_Name"].toString();
							string TabShowYN = dr["TabShowYN"].toString();
							string QueryText = dr["QueryText"].toString();

							DataTable gridDt = QueryText.getDataTable();
							if (gridDt.hasRow())
							{

								if (fMaster.AuthFormTabList.Any(r => r.Tab_Name == Tab_Name))
								{
									fMaster.AuthFormTabList.FirstOrDefault(r => r.Tab_Name == Tab_Name).gridDtList.Add(gridDt);
								}
								else
								{
									AuthorizeFormTabEntity tabInfo = new AuthorizeFormTabEntity();
									tabInfo.Tab_Name = Tab_Name;
									tabInfo.TabShowYN = TabShowYN;
									tabInfo.gridDtList.Add(gridDt);

									fMaster.AuthFormTabList.Add(tabInfo);
								}
							}
						}
					}
				}
				catch (Exception ex1)
				{
					QueryExecution.InsertError2DB("", ex1.Message, $"DMC Service getAuthPreviewInfo <Extra Tab info Block> Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
					fMaster.AddConsoleLog($@"getAuthPreviewInfo <Extra Tab info Block> Error: {ex1.Message}.");
					ex1.Message.toWriteLog();
				}

				#endregion Extra Tab info


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getAuthPreviewInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getAuthPreviewInfo Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}

		/* working code commented by zaman at 20-Jan-2024
        public async Task<DataTable> getAuthImportantPreviewInfo(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
        {
            DataTable rvDt = new DataTable();
            try
            {
                if (fOperation.Any(r => r.FormOperation == "AUTHIMPINFO_EXT"))
                {
                    //New Authorize sp execution
                    string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHIMPINFO_EXT").sp_name;

                    //string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
                    string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
                    string sql = string.Format(@"exec {0} {1}", spName, values);

                    rvDt = getDataTable_Ext(sql, fMaster);

                }
                else
                {
                    //OLD Authorize SP Execution with fixed parameter

                    string tDAteValue = mSession.getSessionValueByToken(mSession, "TDATE");

                    string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHIMPINFO").sp_name;
                    string sql = $@"exec {spName} '{AuthorizeKey.Replace(",", "^")}'";

                    rvDt = getDataTable_Ext(sql, fMaster);
                }
            }
            catch (Exception ex)
            {
                QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getAuthImportantPreviewInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
                fMaster.AddConsoleLog($@"getAuthImportantPreviewInfo Error: {ex.Message}.");
                rvDt = new DataTable();
            }

            return rvDt;
        }
        */

		public async Task<DataTable> getAuthImportantPreviewInfo(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{

				string sqlOp = "";

				sqlOp = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'AUTH_PREVIEW_IMP_INFO'";
				DataTable dtOp = sqlOp.getDataTable(DMC_DB);

				if (dtOp.hasRow())
				{
					var logic_type = dtOp.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting Custome Authorize Operation.");

					if (logic_type == "CLASS")
					{
						//logic_type == "CLASS"

						string DBdllPath = dtOp.Rows[0]["DLL_Path"].toString();
						string className = dtOp.Rows[0]["Logic_Class"].toString();
						string methodName = dtOp.Rows[0]["Function_Name"].toString();

						AssemblyName assemblyName = new AssemblyName();
						if (File.Exists(DBdllPath))
						{
							assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
						}
						else
						{
							Assembly currentAssem = Assembly.GetExecutingAssembly();
							string currntPath = currentAssem.Location;
							string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
							var path = Path.Combine(dllPath, DBdllPath);
							assemblyName = AssemblyLoadContext.GetAssemblyName(path);
						}


						var assembly = Assembly.Load(assemblyName);
						var type = assembly.GetType(className);
						object instance = Activator.CreateInstance(type);
						MethodInfo method = type.GetMethod(methodName);

						rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fParameters, AuthorizeKey });


					}//end class logic
					else
					{
						//logic_type == "SQL"

						string spName = dtOp.Rows[0]["sp_name"].toString();
						string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
						sqlOp = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sqlOp, fMaster);
					}
				}
				else
				{
					if (fOperation.Any(r => r.FormOperation == "AUTHIMPINFO_EXT"))
					{
						//New Authorize sp execution
						string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHIMPINFO_EXT").sp_name;

						//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
						string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey.Replace(",", "^"), "", "", mSession, "");
						string sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);

					}
					else
					{
						//OLD Authorize SP Execution with fixed parameter

						string tDAteValue = mSession.getSessionValueByToken(mSession, "TDATE");

						string spName = fOperation.FirstOrDefault(r => r.FormOperation == "AUTHIMPINFO").sp_name;
						string sql = $@"exec {spName} '{AuthorizeKey.Replace(",", "^")}'";

						rvDt = getDataTable_Ext(sql, fMaster);
					}
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getAuthImportantPreviewInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getAuthImportantPreviewInfo Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}

		//Form Load OnLoad doFormLoad page load Page_load
		public string ExecuteUserDefineLoadEvent(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
		{
			string rv = "";
			try
			{
				if (!fMaster.Load_Func_Name.isNullOrEmpty())
				{
					DMC_All_Class API_res = new DMC_All_Class();
					//fMaster, fParameters, paramValuesList, vCode, vMsg, mSession
					DMC_All_Class objInput = new DMC_All_Class();
					objInput.Fields = new FormFields();
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.paramValuesList = paramValuesList;
					objInput.vCode = vCode;
					objInput.vMsg = vMsg;
					objInput.mSession = mSession;
					objInput.OperationName = "FORMLOAD";

					API_res = GetApiResponse_LossFocus(objInput);

					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

						fParametersSource.CopyPropertiesTo(f);
					}
					API_res.fMaster.CopyPropertiesTo(fMaster);

					paramValuesList.Clear();
					foreach (FieldValues f in API_res.paramValuesList)
					{
						paramValuesList.Add(f);
					}

					vCode = API_res.vCode;
					vMsg = API_res.vMsg;

					fMaster.vCode = vCode;
					fMaster.vMsg = vMsg;


					/* commented at 26-07-2023
					AssemblyName assemblyName = new AssemblyName();

					if (File.Exists(fMaster.DLL_Path))
					{
						assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
					}
					else
					{
						Assembly currentAssem = Assembly.GetExecutingAssembly();
						string currntPath = currentAssem.Location;
						string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
						var path = Path.Combine(dllPath, fMaster.DLL_Path);
						assemblyName = AssemblyLoadContext.GetAssemblyName(path);
					}
					//var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
					var assembly = Assembly.Load(assemblyName);
					var type = assembly.GetType(fMaster.Logic_Class);
					object instance = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod(fMaster.Load_Func_Name);
					var res = (DMC_All_Class)method.Invoke(instance, new object[] { fMaster, fParameters, paramValuesList, vCode, vMsg, mSession });

					*/


					/* Privious Code Commented 
					string path = "";
					string codeBase = Assembly.GetExecutingAssembly().CodeBase;
					UriBuilder uri = new UriBuilder(codeBase);
					string currntPath = Uri.UnescapeDataString(uri.Path);
					currntPath = Path.GetDirectoryName(currntPath);


					string dllPath = currntPath.Replace("DMC.dll", "");
					path = Path.Combine(dllPath, fMaster.DLL_Path);

					var asl = new AssemblyLoader();
					var asm = asl.LoadFromAssemblyPath(path);


					var type = asm.GetType(fMaster.Logic_Class);
					if (type == null)
					{
						var allTypes = asm.GetSuccesfullyLoadedTypes();
						if (allTypes != null)
						{
							type = allTypes.FirstOrDefault(r => r.FullName == fMaster.Logic_Class);
						}
					}

					object instance = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod(fMaster.Load_Func_Name);
					//var res = (DMC_All_Class)method.Invoke(instance, new object[] { fMaster, fParameters, paramValuesList, vCode, vMsg, mSession });

					var res = method.Invoke(instance, new object[] { fMaster, fParameters, paramValuesList, vCode, vMsg, mSession });
                    */

				}

				/* commented at 16-01-2025
				List<FieldValues> DD_Field_List = paramValuesList.DistinctBy(r => r.RID).ToList();
				foreach (FieldValues ddField in DD_Field_List)
				{
					fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type = "DD";
				}
				*/

				List<FieldValues> DD_Field_List = paramValuesList.DistinctBy(r => r.RID).ToList();
				foreach (FieldValues ddField in DD_Field_List)
				{
					string controlType = fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type;
					if (controlType.isNullOrEmpty())
					{
						fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type = "DD";
					}
					else
					{
						string[] controlTypeArray = controlType.Split(">>");

						if (fParameters.Any(r => r.RID == controlTypeArray[0]))
						{
							//fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type = "DD";
						}
						else
						{
							fParameters.FirstOrDefault(r => r.RID == ddField.RID).Control_Type = "DD";
						}
					}
				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service ExecuteUserDefineLoadEvent Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"ExecuteUserDefineLoadEvent Error: {ex.Message}.");

			}

			return rv;
		}



		#region for other modules using physical form to save

		public string getSaveSQL(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";

			string apiUrl = "";


			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";

				string tableName = fMaster.TblName;

				sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'SAVE'",
					fMaster.FormID);

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj1 = new SpExecute_Entity();
				//pObj1.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj1);

				FormOperationDT = getDataTable(sql);


				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();

				string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ""); //Its also working
				insertSql = string.Format(@"exec {0} {1}", spName, values);

				rv = insertSql;
			}

			return rv;
		}
		public string getUpdateSQL(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";

			string apiUrl = "";


			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";

				string tableName = fMaster.TblName;

				sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'UPDATE'",
					fMaster.FormID);

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				////apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj1 = new SpExecute_Entity();
				//pObj1.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj1);

				FormOperationDT = getDataTable(sql);


				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();

				string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ""); //Its also working
				insertSql = string.Format(@"exec {0} {1}", spName, values);

				rv = insertSql;
			}

			return rv;
		}

		#endregion


		#region Report
		public DataTable getLoadReportData(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, MySession mSession)
		{
			DataTable rvDT = new DataTable();

			DataTable FormOperationDT = new DataTable();
			string insertSql = "";

			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";

				string tableName = fMaster.TblName;
				if (fMaster.ExtentionFormYN == "N")
				{
					sql = string.Format(@"SELECT * FROM wv_FormOperation WHERE FormID = '{0}' AND FormOperation = 'LOAD_REPORT'",
						fMaster.FormID);
					FormOperationDT = getDataTable(sql);
				}
				else
				{
					sql = string.Format(@"SELECT * FROM FX_Form_Operation WHERE FormID = '{0}' AND FormOperation = 'LOAD_REPORT'",
						fMaster.FormID);
					FormOperationDT = getDataTable_Ext(sql, DMC_DB);
				}

				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();

				string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
				insertSql = string.Format(@"exec {0} {1}", spName, values);

				if (fMaster.SecondConnectionYN == "Y")
				{
					rvDT = getDataTable_Ext_2ndCon(insertSql, fMaster);
				}
				else
				{
					rvDT = getDataTable_Ext(insertSql, fMaster);
				}

			}

			return rvDT;
		}


		public DataTable getReportFormList(string filterText, MySession mSession, FormMaster fMaster)
		{
			DataTable rv = new DataTable();
			try
			{
				string sql = $@"EXEC dwsp_getReportFormList '{filterText}',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}'";

				rv = getDataTable_Ext(sql, fMaster);

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getReportFormList Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getReportFormList Error: {ex.Message}.");
				rv = new DataTable();
			}
			return rv;
		}



		#endregion



		public List<AutoCompleteFilter> getAutoCompleteFilterDt(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList,
			MySession mSession, FormFields p)
		{
			List<AutoCompleteFilter> rvList = new List<AutoCompleteFilter>();
			try
			{
				string sql = "";
				string spname = p.AutoCompleteQuery.Split(" ").Length >= 2 ? p.AutoCompleteQuery.Split(" ")[1] : "";

				if (p.AutoCompleteEnableFilterYN == "Y" && !spname.isNullOrEmpty())
				{
					sql = $@"exec dwsp_getSearchFilterParam '{fMaster.FormID}','{p.RID}','{spname}'";
					DataTable dt = getDataTable_Ext(sql, fMaster);
					if (dt.hasRow())
					{
						rvList = dt.ToConvetList<AutoCompleteFilter>();
					}
					else
					{
						rvList = new List<AutoCompleteFilter>();
					}
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getAutoCompleteFilterDt Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getAutoCompleteFilterDt Error: {ex.Message}.");
				rvList = new List<AutoCompleteFilter>();
			}


			return rvList;
		}

		//fMaster, fParameters, p,mSession,AutoCompleteFilterList
		public DataTable getAutoCompleteGridDtByFilter(FormMaster fMaster, List<FormFields> fParameters, FormFields p,
			MySession mSession, List<AutoCompleteFilter> afpList)
		{
			DataTable rvDt = new DataTable();
			string sql = "";
			try
			{
				string QuerySource = p.AutoCompleteQuery;
				string[] values = new string[15];
				int i = 0;

				foreach (AutoCompleteFilter a in afpList)
				{
					if (a.FieldValue.isNullOrEmpty())
					{
						values[i] = "NULL";
					}
					else
					{
						values[i] = a.FieldValue;
					}

					i += 1;
				}

				#region Prepare SQL

				if (afpList.Count == 1)
				{
					sql = string.Format(QuerySource, values[0]);
				}
				if (afpList.Count == 2)
				{
					sql = string.Format(QuerySource, values[0], values[1]);
				}
				if (afpList.Count == 3)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2]);
				}
				if (afpList.Count == 4)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3]);
				}
				if (afpList.Count == 5)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4]);
				}
				if (afpList.Count == 6)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5]);
				}
				if (afpList.Count == 7)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
				}
				if (afpList.Count == 8)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
				}
				if (afpList.Count == 9)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8]);
				}
				if (afpList.Count == 10)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9]);
				}
				if (afpList.Count == 11)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10]);
				}
				if (afpList.Count == 12)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11]);
				}
				if (afpList.Count == 13)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12]);
				}
				if (afpList.Count == 14)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12], values[13]);
				}
				if (afpList.Count == 15)
				{
					sql = string.Format(QuerySource, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7], values[8], values[9], values[10], values[11], values[12], values[13], values[14]);
				}

				#endregion

				if (p.SecondConnectionYN == "Y")
				{
					rvDt = getDataTable_Ext_2ndCon(sql, fMaster);
				}
				else
				{
					rvDt = getDataTable_Ext(sql, fMaster);
				}
				if (rvDt.hasRow())
				{
					if (rvDt.Columns.Contains(p.AutoCompleteColumn))
					{
						rvDt.Columns.Add("DataValueField");

						foreach (DataRow dr in rvDt.Rows)
						{
							dr["DataValueField"] = dr[p.AutoCompleteColumn].toString();
						}
					}
				}
				//else
				//{
				//    rvDt.Columns.Add("EmptyDataSet");
				//    DataRow dr = rvDt.NewRow();
				//    dr["EmptyDataSet"] = "No Data Found !";
				//    rvDt.Rows.Add(dr);

				//}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service getAutoCompleteGridDtByFilter Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getAutoCompleteGridDtByFilter Error: {ex.Message}.");

				rvDt.Columns.Add("ErrorMessage");
				DataRow dr = rvDt.NewRow();
				dr["ErrorMessage"] = ex.Message;
				rvDt.Rows.Add(dr);
			}

			return rvDt;

		}





		public string saveBySP_Local(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, string vRef_Id)
		{
			string rv = "";
			string vCode = "";
			string vMsg = "";
			try
			{
				string insertSql = "";

				if (!string.IsNullOrWhiteSpace(fMaster.FormID))
				{
					string sql = "";

					string tableName = fMaster.TblName;

					sql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = 'SAVE'",
						fMaster.FormID);

					DataTable jobList_DT = getDataTable_Ext(sql, DMC_DB);

					if (jobList_DT.hasRow())
					{
						foreach (DataRow dr in jobList_DT.Rows)
						{
							string spName = "";
							spName = dr["sp_name"].toString();

							string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, $"LOCAL_JOB_SP~{vRef_Id}");
							insertSql = string.Format(@"exec {0} {1}", spName, values);

							DataTable rvDT = getDataTable_Ext(insertSql, fMaster);

							if (rvDT.hasRow())
							{
								if (rvDT.Columns.Contains("ErrorMessage"))
								{
									vCode = "-1";
									vMsg = rvDT.Rows[0]["ErrorMessage"].toString();
								}
								else
								{
									foreach (DataColumn dc in rvDT.Columns)
									{
										if (dc.ColumnName.toUpper() == "VCODE")
										{
											vCode = rvDT.Rows[0][dc.ColumnName].toString();
											continue;
										}
										else if (dc.ColumnName.toUpper() == "VMSG")
										{
											vMsg = rvDT.Rows[0][dc.ColumnName].toString();
											continue;
										}
									}
								}
							} // rvDT.hasRow()

							if (vCode != "1")
							{
								return vMsg;
							}


						}//foreach (DataRow dr in jobList_DT.Rows)


					}//if (jobList_DT.hasRow())
				}



				if (vCode.isNullOrEmpty())
				{
					vCode = "0";
				}

				if (vMsg.isNullOrEmpty())
				{
					vMsg = " ";
				}


				if (rv.isNullOrEmpty())
				{
					rv = $"{vCode}~{vMsg}";
				}
				else
				{
					rv = $"{vCode}~{vMsg} >> {rv}";
				}




			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service saveBySP_Local Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"saveBySP_Local Error: {ex.Message}.");
				rv = ex.Message;
			}


			return rv;
		}
		public string updateBySP_Local(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, string vRef_Id)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update By SP Local");

			string rv = "";
			string vCode = "";
			string vMsg = "";
			try
			{
				string insertSql = "";

				if (!string.IsNullOrWhiteSpace(fMaster.FormID))
				{
					string sql = "";

					string tableName = fMaster.TblName;

					sql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = 'UPDATE'",
						fMaster.FormID);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					DataTable jobList_DT = getDataTable_Ext(sql, DMC_DB);
					fMaster.AddConsoleLog("Query execute Successfully");

					if (jobList_DT.hasRow())
					{
						foreach (DataRow dr in jobList_DT.Rows)
						{
							string spName = "";
							spName = dr["sp_name"].toString();

							string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, $"LOCAL_JOB_SP~{vRef_Id}");
							insertSql = string.Format(@"exec {0} {1}", spName, values);

							fMaster.AddConsoleLog("executing Query as");
							fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());
							DataTable rvDT = getDataTable_Ext(insertSql, fMaster);
							fMaster.AddConsoleLog("Query execute Successfully");

							if (rvDT.hasRow())
							{
								if (rvDT.Columns.Contains("ErrorMessage"))
								{
									vCode = "-1";
									vMsg = rvDT.Rows[0]["ErrorMessage"].toString();
								}
								else
								{
									foreach (DataColumn dc in rvDT.Columns)
									{
										if (dc.ColumnName.toUpper() == "VCODE")
										{
											vCode = rvDT.Rows[0][dc.ColumnName].toString();
											continue;
										}
										else if (dc.ColumnName.toUpper() == "VMSG")
										{
											vMsg = rvDT.Rows[0][dc.ColumnName].toString();
											continue;
										}
									}
								}
							} // rvDT.hasRow()

							if (vCode != "1")
							{
								return vMsg;
							}


						}//foreach (DataRow dr in jobList_DT.Rows)


					}//if (jobList_DT.hasRow())
				}



				if (vCode.isNullOrEmpty())
				{
					vCode = "0";
				}

				if (vMsg.isNullOrEmpty())
				{
					vMsg = " ";
				}


				if (rv.isNullOrEmpty())
				{
					rv = $"{vCode}~{vMsg}";
				}
				else
				{
					rv = $"{vCode}~{vMsg} >> {rv}";
				}




			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service updateBySP_Local Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"updateBySP_Local Error: {ex.Message}.");
				rv = ex.Message;
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Update By SP Local");
			return rv;
		}
		public string deleteBySP_Local(FormMaster fMaster, List<FormFields> fParameters, MySession mSession, string vRef_Id)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete By SP Local");
			string rv = "";
			string vCode = "";
			string vMsg = "";
			try
			{
				string insertSql = "";

				if (!string.IsNullOrWhiteSpace(fMaster.FormID))
				{
					string sql = "";

					string tableName = fMaster.TblName;

					sql = string.Format(@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = 'DELETE'",
						fMaster.FormID);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					DataTable jobList_DT = getDataTable_Ext(sql, DMC_DB);
					fMaster.AddConsoleLog("Query execute Successfully");

					if (jobList_DT.hasRow())
					{
						foreach (DataRow dr in jobList_DT.Rows)
						{
							string spName = "";
							spName = dr["sp_name"].toString();

							string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, $"LOCAL_JOB_SP~{vRef_Id}");
							insertSql = string.Format(@"exec {0} {1}", spName, values);

							fMaster.AddConsoleLog("executing Query as");
							fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());
							DataTable rvDT = getDataTable_Ext(insertSql, fMaster);
							fMaster.AddConsoleLog("Query execute Successfully");

							if (rvDT.hasRow())
							{
								if (rvDT.Columns.Contains("ErrorMessage"))
								{
									vCode = "-1";
									vMsg = rvDT.Rows[0]["ErrorMessage"].toString();
								}
								else
								{
									foreach (DataColumn dc in rvDT.Columns)
									{
										if (dc.ColumnName.toUpper() == "VCODE")
										{
											vCode = rvDT.Rows[0][dc.ColumnName].toString();
											continue;
										}
										else if (dc.ColumnName.toUpper() == "VMSG")
										{
											vMsg = rvDT.Rows[0][dc.ColumnName].toString();
											continue;
										}
									}
								}
							} // rvDT.hasRow()

							if (vCode != "1")
							{
								return vMsg;
							}


						}//foreach (DataRow dr in jobList_DT.Rows)


					}//if (jobList_DT.hasRow())
				}



				if (vCode.isNullOrEmpty())
				{
					vCode = "0";
				}

				if (vMsg.isNullOrEmpty())
				{
					vMsg = " ";
				}


				if (rv.isNullOrEmpty())
				{
					rv = $"{vCode}~{vMsg}";
				}
				else
				{
					rv = $"{vCode}~{vMsg} >> {rv}";
				}




			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service deleteBySP_Local Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"deleteBySP_Local Error: {ex.Message}.");
				rv = ex.Message;
			}


			fMaster.AddConsoleLog($@"Successfully Execute Method Of Delete By SP Local");
			return rv;
		}

		/* working code commented by zaman at 20-Jan_2024
        public async Task<DataTable> getScreeningInfo(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
        {
            DataTable rvDt = new DataTable();
            try
            {
                if (fOperation.Any(r => r.FormOperation == "SCREENING_INFO"))
                {
                    string spName = fOperation.FirstOrDefault(r => r.FormOperation == "SCREENING_INFO").sp_name;
                    if (!spName.isNullOrEmpty())
                    {
                        //string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
                        string sql = string.Format(@"exec {0} '{1}'", spName, AuthorizeKey.Replace(",", "^"));

                        rvDt = getDataTable_Ext(sql, fMaster);
                    }
                }
            }
            catch (Exception ex)
            {
                QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getScreeningInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
                fMaster.AddConsoleLog($@"getScreeningInfo Error: {ex.Message}.");
                rvDt = new DataTable();
            }

            return rvDt;
        }
        */
		public async Task<DataTable> getScreeningInfo(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string SanctionScreeningYN = "SanctionScreeningYN".getSettingsValue();
				if (SanctionScreeningYN.isNullOrEmpty() || SanctionScreeningYN == "N")
				{
					return rvDt;
				}

				string sqlOp = "";

				sqlOp = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'SCREENING_INFO'";
				DataTable dtOp = sqlOp.getDataTable(DMC_DB);

				if (dtOp.hasRow())
				{
					var logic_type = dtOp.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting Custome Authorize Operation.");

					if (logic_type == "CLASS")
					{
						//logic_type == "CLASS"

						string DBdllPath = dtOp.Rows[0]["DLL_Path"].toString();
						string className = dtOp.Rows[0]["Logic_Class"].toString();
						string methodName = dtOp.Rows[0]["Function_Name"].toString();

						AssemblyName assemblyName = new AssemblyName();
						if (File.Exists(DBdllPath))
						{
							assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
						}
						else
						{
							Assembly currentAssem = Assembly.GetExecutingAssembly();
							string currntPath = currentAssem.Location;
							string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
							var path = Path.Combine(dllPath, DBdllPath);
							assemblyName = AssemblyLoadContext.GetAssemblyName(path);
						}


						var assembly = Assembly.Load(assemblyName);
						var type = assembly.GetType(className);
						object instance = Activator.CreateInstance(type);
						MethodInfo method = type.GetMethod(methodName);

						rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fParameters, AuthorizeKey });


					}//end class logic
					else
					{
						//logic_type == "SQL"

						string spName = dtOp.Rows[0]["sp_name"].toString();
						string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
						sqlOp = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sqlOp, fMaster);
					}
				}
				else
				{
					if (fOperation.Any(r => r.FormOperation == "SCREENING_INFO"))
					{
						string spName = fOperation.FirstOrDefault(r => r.FormOperation == "SCREENING_INFO").sp_name;
						if (!spName.isNullOrEmpty())
						{
							//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
							string sql = string.Format(@"exec {0} '{1}'", spName, AuthorizeKey.Replace(",", "^"));

							rvDt = getDataTable_Ext(sql, fMaster);
						}
					}
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getScreeningInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getScreeningInfo Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}


		public async Task<DataTable> getFilterResult(List<DMC_FindToolbarModalEntity> findParameterList, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg)
		{
			DataTable rvDt = new DataTable();

			try
			{
				//DMC_Service dmc = new DMC_Service();

				rvDt = await _getFilterResult(findParameterList, fMaster, fParameters, paramValuesList, vCode, vMsg);

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getFilterResult Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFilterResult Error: {ex.Message}.");
				vCode = "-1";
				vMsg = ex.Message;
				rvDt = new DataTable();
				throw ex;
			}

			return rvDt;
		}


		/* commented at 04-12-2023
        public DataTable checkUserPermission(string FormID, MySession mSession, FormMaster fMaster)
        {
            DataTable rvDt = new DataTable();
            string databaseType = "SQL";
            string sql = "";
            try
            {
                databaseType = "DatabaseType".getSettingsValue();
                string APPID = "APPID".getSettingsValue();
                if (APPID == "DMA")
                {
                    rvDt.Columns.Add("vCode", typeof(string));
                    rvDt.Columns.Add("vMsg", typeof(string));

                    DataRow dr = rvDt.NewRow();
                    dr["vCode"] = "1";
                    dr["vMsg"] = "Access Permitted";
                    rvDt.Rows.Add(dr);
                    return rvDt;
                }



                if (databaseType == "SQL")
                {
                    sql = $@"exec dwsp_chk_usr_frm_permission {mSession.CurrentUser.user_code},'{FormID}'";
                    rvDt = getDataTable_Ext(sql, fMaster);
                }
                else
                {
                    dwsp_chk_usr_frm_permission sp = new dwsp_chk_usr_frm_permission();
                    rvDt = sp.GetDt(mSession.CurrentUser.user_code, FormID);
                }

            }
            catch (Exception ex)
            {
                QueryExecution.InsertError2DB(sql, ex.Message, $@"DMC Service checkUserPermission Method with FormId {FormID}");
                fMaster.AddConsoleLog($@"checkUserPermission Error: {ex.Message}.");
                rvDt = new DataTable();
                rvDt.Columns.Add("vCode");
                rvDt.Columns.Add("vMsg");

                DataRow dr = rvDt.NewRow();
                dr["vCode"] = "-1";
                dr["vMsg"] = ex.Message;

                rvDt.Rows.Add(dr);
            }

            return rvDt;
        }
        */


		public DataTable checkUserPermission(string FormID, MySession mSession, FormMaster fMaster)
		{
			string apiUrl = "";
			DataTable dt = new DataTable();
			CheckUserPermission_Entity usr = new CheckUserPermission_Entity();



			//if (fMaster.formSettings != null && fMaster.formSettings.opendScreenList.Any(r => r.FormId == FormID))
			//{
			//    if(fMaster.formSettings.opendScreenList.FirstOrDefault(r=>r.DMC_Service_Execute_No > 1))
			//    {
			//        DateTime dt1 = fMaster.formSettings.opendScreenList.FirstOrDefault(r => r.FormId == FormID).ScreenOpenTime;
			//        DateTime dt2 = DateTime.Now;
			//        TimeSpan span = dt2 - dt1;
			//        int ms = (int)span.TotalMilliseconds;

			//        if (ms < 2500)
			//        {
			//            dt = new DataTable();
			//            dt.Columns.Add("vCode");
			//            dt.Columns.Add("vMsg");
			//            dt.Columns.Add("ACCESS_PERMISSION");

			//            DataRow dr = dt.NewRow();
			//            dr["vCode"] = "0";
			//            dr["vMsg"] = "System is too busy. Please close and reopen the screen.";
			//            dr["ACCESS_PERMISSION"] = "READONLY";

			//            dt.Rows.Add(dr);
			//            return dt;
			//        }
			//    }

			//}




			apiUrl = "FBLogApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "checkUserPermission");


			usr.FormID = FormID;
			usr.mSession = mSession;
			usr.fMaster = fMaster;

			dt = apiUrl.PostAsync<DataTable>(usr);


			return dt;

		}

		public DataTable getTabname(string op_type, FormMaster fMaster)
		{
			//string TabNameSql = $"exec dwsp_Tab_name_by_OpType '{fMaster.charge_voucher_opType}','{fMaster.FormID}'";
			//DataTable TabDt = dmcData.getDataTable_Ext(TabNameSql);

			DataTable TabDt = new DataTable();
			try
			{
				string TabNameSql = $"exec dwsp_Tab_name_by_OpType '{op_type}','{fMaster.FormID}'";
				TabDt = getDataTable_Ext(TabNameSql, fMaster);

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $@"DMC Service getTabname Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getTabname Error: {ex.Message}.");
			}

			return TabDt;

		}

		public DataTable getInnerFormList(FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{

				if (form_innerForms_CacheYN == "Y")
				{
					//string APPID = "APPID".getSettingsValue();
					//bool ax = APPID.doCache_form_innerForms();
					//List<form_innerForms> innerFormList = fMaster.FormID.getform_innerForms();
					//if (innerFormList != null && innerFormList.Count > 0)
					//{
					//	dt = innerFormList.ToDataTable();
					//}
				}
				else
				{
					fMaster.AddConsoleLog($@"going to execute query as ");
					string sql = $@"SELECT * FROM dwv_innerForms WHERE ParentFormID = '{fMaster.FormID}' ";
					fMaster.AddConsoleLog($@"{sql.DoEncrypt_Log()}");

					dt = getDataTable_Ext(sql, fMaster);

				}



				/* commented by Zaman at 25-11-2023 >> dwv_innerForms view transfared to SeegmaHMS Table and view has been altered to application database
                if (dt != null && dt.hasRow())
                {
                    if (!dt.Columns.Contains("ShowYN"))
                    {
                        dt.Columns.Add("ShowYN");
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["ShowYN"] = "Y";
                        }

                        //dt.AcceptChanges();
                    }
                }
                */
				fMaster.AddConsoleLog($@"Query executed successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getInnerFormList Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				dt = new DataTable();
				fMaster.AddConsoleLog($@"getInnerFormList Error >> ({ex.Message})");
			}

			return dt;

		}

		public DataTable getPreviewRowsNumber(FormMaster fMaster)
		{

			DataTable dt = new DataTable();
			try
			{
				//string sql = $"exec dwsp_get_Preview_Rows_Number '{fMaster.FormID}'";
				//DataTable dt = dmcData.getDataTable_Ext(sql);

				string sql = $"exec dwsp_get_Preview_Rows_Number '{fMaster.FormID}'";
				dt = getDataTable_Ext(sql, fMaster);

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getPreviewRowsNumber Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getPreviewRowsNumber Error: {ex.Message}.");
			}

			return dt;

		}

		public DataTable getBranchByUserCode(string userCode, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_getBranchByUser {userCode}";
				//dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_getBranchByUser {userCode}";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getBranchByUserCode Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getBranchByUserCode Error: {ex.Message}.");
			}

			return dt;

		}


		public DataTable varifyConsoleUser(string userCode, string passwordEncrypted, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_consoleUserVarify {userCode},'{passwordEncrypted}'";
				//dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_consoleUserVarify {userCode},'{passwordEncrypted}'";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service varifyConsoleUser Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"varifyConsoleUser Error: {ex.Message}.");
			}

			return dt;

		}


		public DataTable dwsp_Trn_Ac_No_Remap(Voucher_Common_Entity vCom, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Transaction Account No Remap");

			DataTable dt = new DataTable();
			try
			{
				//string sql = $"exec dwsp_Trn_Ac_No_Remap '{vCom.LC_Reference_No}','{vCom.Bill_Ac_No}','{vCom.LC_Type_Code}','{vCom.module_type}'";
				//DataTable tDt = dmcData.getDataTable_Ext(sql);

				string sql = $"exec dwsp_Trn_Ac_No_Remap '{vCom.LC_Reference_No}','{vCom.Bill_Ac_No}','{vCom.LC_Type_Code}','{vCom.module_type}'";

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_Trn_Ac_No_Remap Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_Trn_Ac_No_Remap Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of Transaction Account No Remap");
			return dt;

		}
		public DataTable dwsp_Trn_Amount_Remap(Voucher_Common_Entity vCom, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Transaction Amount Remap");

			DataTable dt = new DataTable();
			try
			{
				//string sql = $"exec dwsp_Trn_Ac_No_Remap '{vCom.LC_Reference_No}','{vCom.Bill_Ac_No}','{vCom.LC_Type_Code}','{vCom.module_type}'";
				//DataTable tDt = dmcData.getDataTable_Ext(sql);



				string sql = $"exec dwsp_Trn_Amount_Remap '{vCom.LC_Reference_No}','{vCom.Bill_Ac_No}','{vCom.LC_Type_Code}','{vCom.module_type}','{vCom.Branch_Code}',{vCom.Amount_FC},'{vCom.Curr_Code}',{vCom.FC_Rate},'{vCom.Operation_Type}','{vCom.FCRate_Type}','{vCom.Current_FCRate_AppliedYN}'";

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_Trn_Amount_Remap Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_Trn_Amount_Remap Error: {ex.Message}.");
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Transaction Amount Remap");
			return dt;

		}



		public DataTable dwsp_check_OfacFTDetails_Details(string refId, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_check_OfacFTDetails_Details {p.screening.RefId}";
				//dwsp_check_OfacFTDetails_Details_Dt = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_check_OfacFTDetails_Details {refId}";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_check_OfacFTDetails_Details Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_check_OfacFTDetails_Details Error: {ex.Message}.");
			}

			return dt;

		}

		public DataTable dwsp_check_OfacFTDetails_Identifications(string refId, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_check_OfacFTDetails_Identifications {p.screening.RefId}";
				//dwsp_check_OfacFTDetails_Identifications_Dt = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_check_OfacFTDetails_Identifications {refId}";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_check_OfacFTDetails_Identifications Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_check_OfacFTDetails_Identifications Error: {ex.Message}.");
			}
			return dt;
		}
		public DataTable dwsp_check_OfacFTDetails_Aliases(string RefId, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_check_OfacFTDetails_Aliases {p.screening.RefId}";
				//dwsp_check_OfacFTDetails_Aliases_Dt = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_check_OfacFTDetails_Aliases {RefId}";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_check_OfacFTDetails_Aliases Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_check_OfacFTDetails_Aliases Error: {ex.Message}.");
			}
			return dt;
		}
		public DataTable dwsp_check_OfacFTDetails_Addresses(string RefId, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_check_OfacFTDetails_Addresses {p.screening.RefId}";
				//dwsp_check_OfacFTDetails_Addresses_Dt = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_check_OfacFTDetails_Addresses {RefId}";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $@"DMC Service dwsp_check_OfacFTDetails_Addresses Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_check_OfacFTDetails_Addresses Error: {ex.Message}.");
			}
			return dt;
		}

		public DataTable getHelpDataTable(FormFields p, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_get_fieldhelpText {p.RID}";
				//helpData_dt = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_get_fieldhelpText {p.RID}";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getHelpDataTable Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getHelpDataTable Error: {ex.Message}.");
			}
			return dt;
		}

		public DataTable dwsp_get_doc_list_by_refNo(FormFields p, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//string sql = $@"exec dwsp_get_doc_list_by_refNo '{p.FieldValue}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}'";
				//existing_docs = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_get_doc_list_by_refNo '{fMaster.FormID}','{p.FieldValue}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}'";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_get_doc_list_by_refNo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_get_doc_list_by_refNo Error: {ex.Message}.");
			}
			return dt;
		}
		public DataTable dwsp_get_doc_list_by_refNo_2(string refNo, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of dwsp_get_doc_list_by_refNo_2");

			DataTable dt = new DataTable();
			try
			{
				//string sql = $@"exec dwsp_get_doc_list_by_refNo '{p.FieldValue}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}'";
				//existing_docs = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_get_doc_list_by_refNo '{fMaster.FormID}','{refNo}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}'";

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_get_doc_list_by_refNo_2 Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_get_doc_list_by_refNo_2 Error: {ex.Message}.");
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of dwsp_get_doc_list_by_refNo_2");
			return dt;
		}
		public DataTable dwsp_Save_document(string refNo, string documentTypeName, string FullfilePath, FormMaster fMaster, string docString, string uploadToDB_YN)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Save Document");
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_Save_document '{refNo}','{documentTypeName}','{FullfilePath}',
				//                        {fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}',
				//                        '{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

				//DataTable dt = dataService.getDataTable_Ext(sql);
				string sql = "";

				if (uploadToDB_YN == "Y")
				{
					sql = $@"exec dwsp_Save_document '{fMaster.FormID}','{refNo}','{documentTypeName}','{FullfilePath}',
                                        {fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}',
                                        '{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}','{docString}'";
				}
				else
				{
					sql = $@"exec dwsp_Save_document '{fMaster.FormID}','{refNo}','{documentTypeName}','{FullfilePath}',
                                        {fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}',
                                        '{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}',''";
				}
				fMaster.AddConsoleLog("executing Query as");
				//fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_Save_document Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_Save_document Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of Save Document");
			return dt;
		}
		public DataTable dwsp_Delete_document(string doc_id, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete Document");
			DataTable dt = new DataTable();
			try
			{
				//string sql = $@"exec dwsp_Delete_document {doc_id},{fMaster.mSession.CurrentUser.user_code}";
				//DataTable del_dt = dataService.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_Delete_document {doc_id},{fMaster.mSession.CurrentUser.user_code}";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_Delete_document Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_Delete_document Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of Delete Document");
			return dt;
		}

		public DataTable dwsp_getMultiWithValue_Token(FormMaster fMaster, FormFields fField)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $"exec dwsp_getMultiWithValue_Token '{fMaster.FormID}','{fField.RID}'";
				//DataTable token_Table = dmcData.getDataTable_Ext(sql);


				string sql = $"exec dwsp_getMultiWithValue_Token '{fMaster.FormID}','{fField.RID}'";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_getMultiWithValue_Token Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_getMultiWithValue_Token Error: {ex.Message}.");
			}
			return dt;
		}
		public DataTable dwsp_getMultiWithValue_Table(string Token, FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $"exec dwsp_getMultiWithValue_Table '{Token}'";
				//ui_dt = dmcData.getDataTable_Ext(sql);


				string sql = $"exec dwsp_getMultiWithValue_Table '{Token}'";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_getMultiWithValue_Table Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_getMultiWithValue_Table Error: {ex.Message}.");
			}
			return dt;
		}

		public DataTable dwsp_get_helpText(FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_get_helpText {fMaster.FormID}";
				//helpData_dt = dataService.getDataTable_Ext(sql);


				string sql = $@"exec dwsp_get_helpText {fMaster.FormID}";
				dt = getDataTable_Ext(sql, fMaster);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_get_helpText Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_get_helpText Error: {ex.Message}.");
			}
			return dt;
		}

		public DataTable dwsp_view_voucher_info(string tokenBatchNo, DateTime tokenBatch_tdate, string tokenModule, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of View Voucher Info");
			DataTable dt = new DataTable();
			try
			{
				//string sql = $@"EXEC dwsp_view_voucher_info '{tokenBatchNo}','{tokenBatch_tdate.ToString("dd-MMM-yyyy")}','{tokenModule}'";
				//DataTable lVoucherDT = dmcData.getDataTable_Ext(sql);


				string sql = $@"EXEC dwsp_view_voucher_info '{tokenBatchNo}','{tokenBatch_tdate.ToString("dd-MMM-yyyy")}','{tokenModule}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_view_voucher_info Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_view_voucher_info Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of View Voucher Info");
			return dt;
		}

		public DataTable wspr_getVoucherSingle(Voucher_SessionEntity lVoucher)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec wspr_getVoucherSingle '{lVoucher.lcNo}','{lVoucher.BillNo}','{lVoucher.Module}','{lVoucher.LcTypeCode}','{lVoucher.batchNumber}','{lVoucher.mserverdate}','{lVoucher.pub_bank_id}','{lVoucher.ActionType}','{lVoucher.OperationType}','{lVoucher.refNum}'";
				//dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec dwspr_getVoucherSingle '{lVoucher.lcNo}','{lVoucher.BillNo}','{lVoucher.Module}','{lVoucher.LcTypeCode}','{lVoucher.batchNumber}','{lVoucher.mserverdate.ToString("dd-MMM-yyyy")}','{lVoucher.pub_bank_id}','{lVoucher.ActionType}','{lVoucher.OperationType}','{lVoucher.refNum}'";
				dt = sql.getDataTable();
			}
			catch (Exception ex)
			{
			}
			return dt;
		}

		public DataTable wspr_getVoucherSingle_PreviewList(Voucher_SessionEntity lVoucher_PreviewList)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec wspr_getVoucherSingle '{lVoucher_PreviewList.lcNo}','{lVoucher_PreviewList.BillNo}','{lVoucher_PreviewList.Module}','{lVoucher_PreviewList.LcTypeCode}','{lVoucher_PreviewList.batchNumber}','{lVoucher_PreviewList.mserverdate}','{lVoucher_PreviewList.pub_bank_id}','{lVoucher_PreviewList.ActionType}','{lVoucher_PreviewList.OperationType}','{lVoucher_PreviewList.refNum}'";
				//dt = dmcData.getDataTable_Ext(sql);


				string sql = $@"exec dwspr_getVoucherSingle '{lVoucher_PreviewList.lcNo}','{lVoucher_PreviewList.BillNo}','{lVoucher_PreviewList.Module}','{lVoucher_PreviewList.LcTypeCode}','{lVoucher_PreviewList.batchNumber}','{lVoucher_PreviewList.mserverdate.ToString("dd-MMM-yyyy")}','{lVoucher_PreviewList.pub_bank_id}','{lVoucher_PreviewList.ActionType}','{lVoucher_PreviewList.OperationType}','{lVoucher_PreviewList.refNum}'";
				dt = sql.getDataTable();
			}
			catch (Exception ex)
			{
			}
			return dt;
		}
		public DataTable dwsp_getInPageVoucherInfo(FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of dwsp_getInPageVoucherInfo");

			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_getInPageVoucherInfo '{fMaster.FormID}','{fMaster.QueryString}'";
				//dt = dmcData.getDataTable_Ext(sql);


				string sql = $@"exec dwsp_getInPageVoucherInfo '{fMaster.FormID}','{fMaster.QueryString}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				fMaster.AddConsoleLog($@"dwsp_getInPageVoucherInfo Error: {ex.Message}.");
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of dwsp_getInPageVoucherInfo");
			return dt;
		}
		public DataTable dwsp_get_OperationType(string InPage_Module, string InPage_AccountNo, string tDate, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of dwsp_get_OperationType");

			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_get_OperationType '{InPage_Module}','{InPage_AccountNo}', '{tDate}'";
				//dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_get_OperationType '{InPage_Module}','{InPage_AccountNo}', '{tDate}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_get_OperationType Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_get_OperationType Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of dwsp_get_OperationType");
			return dt;
		}
		public DataTable dwsp_get_Account_Status(string AccountNO, FormMaster fMaster, string module)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Account Status");

			DataTable dt = new DataTable();
			try
			{
				//string sql = $@"exec dwsp_get_Account_Status '{AccountNO}','{fMaster.lc_type_code}','{module}'";
				//DataTable dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_get_Account_Status '{AccountNO}','{fMaster.lc_type_code}','{module}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_get_Account_Status Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_get_Account_Status Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of Account Status");
			return dt;
		}
		public DataTable dwsp_get_VoucherData(string selectedModule, string refNo, string tDate, string branchCode, string extraParam, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Voucher Data");

			DataTable dt = new DataTable();
			try
			{
				// extraParam = Operation Type
				//string sql = $@"EXEC dwsp_get_VoucherData '{selectedModule}','{refNo}','{tDate}','{branchCode}',''";
				//DataTable dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"EXEC dwsp_get_VoucherData '{selectedModule}','{refNo}','{tDate}','{branchCode}','{extraParam}','{fMaster.lc_type_code}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_get_VoucherData Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_get_VoucherData Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of Voucher Data");
			return dt;
		}

		public DataTable dwsp_getGeneretedBatch(string refNo, string selectedModule, string op_type, MySession mSession, string branchCode, string tDate, FormMaster fMaster)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Generate Batch");

			DataTable dt = new DataTable();
			try
			{
				//sql = $@"EXEC dwsp_getGeneretedBatch '{refNo}','{selectedModule}','{op_type}',{mSession.CurrentUser.user_code},'{branchCode}','{tDate}'";
				//BatchDt = dmcData.getDataTable_Ext(sql);

				string sql = $@"EXEC dwsp_getGeneretedBatch '{refNo}','{selectedModule}','{op_type}',{mSession.CurrentUser.user_code},'{branchCode}','{tDate}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_getGeneretedBatch Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_getGeneretedBatch Error: {ex.Message}.");
			}
			fMaster.AddConsoleLog($@"Successfully Execute Method Of Generate Batch");
			return dt;
		}
		public DataTable dwsp_get_VoucherData_Liabi(string selectedModule, string Liability_RefNo, string op_type, string tDate)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"EXEC dwsp_get_VoucherData_Liabi '{selectedModule}','{Liability_RefNo}','{op_type}','{tDate}'";
				//dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"EXEC dwsp_get_VoucherData_Liabi '{selectedModule}','{Liability_RefNo}','{op_type}','{tDate}'";
				dt = sql.getDataTable();
			}
			catch (Exception ex)
			{
			}
			return dt;
		}

		public DataTable dwsp_get_ItemDetails_Modules(MySession mSession)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec dwsp_get_ItemDetails_Modules {mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}'";
				//DataTable dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_get_ItemDetails_Modules {mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}'";
				dt = sql.getDataTable();
			}
			catch (Exception ex)
			{
			}
			return dt;
		}
		public DataTable getFormFields(FormMaster fMaster)
		{
			DataTable dt = new DataTable();
			try
			{
				//string sql = string.Format(@"SELECT * FROM FormFieldValues WHERE FormID = '{0}' ", fMaster.FormID);
				//DataTable dt = dataService.getDataTable(sql);

				string sql = string.Format(@"SELECT * FROM FormFieldValues WHERE FormID = '{0}' ", fMaster.FormID);
				dt = getDataTable(sql);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getFormFields Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFormFields Error: {ex.Message}.");
			}
			return dt;
		}
		public DataTable wsp_get_Trn_Modules(MySession mSession)
		{
			DataTable dt = new DataTable();
			try
			{
				//sql = $@"exec wsp_get_Trn_Modules {mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}'";
				//DataTable dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec wsp_get_Trn_Modules {mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}'";
				dt = sql.getDataTable();
			}
			catch (Exception ex)
			{
			}
			return dt;
		}







		//Local Development Start

		#region Local SAVE
		public string DoSave_LocalForm(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Save Local Form");

			string rv = "";
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";
			string querySql = "";
			string apiUrl = "";

			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string validation_res = Save_Validation_Local(fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);

				if (validation_res == "OK")
				{
					string sql = string.Format(
						@"SELECT * FROM FX_Form_Operation WHERE FormID = '{0}' AND FormOperation = 'SAVE'",
						fMaster.FormID);

					fMaster.AddConsoleLog($@"Query Executing As");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());

					FormOperationDT = getDataTable_Ext(sql, DMC_DB);
					fMaster.AddConsoleLog($@"Query Executed Successfully");
					if (FormOperationDT.hasRow())
					{
						rv = saveBySP_Local(fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);
					}
					else
					{
						rv = saveByInlineQuery_Local(fMaster, fParameters, mSession);
					}
				}
				else
				{
					rv = $@"0~{validation_res}";
				}
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Save Local Form");
			return rv;
		}

		public string Save_Validation_Local(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Save Local Validation");

			string rv = "OK";

			string sql = string.Format(
				@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = 'VALIDATE_SAVE'", fMaster.FormID);

			fMaster.AddConsoleLog("executing Query as");
			fMaster.AddConsoleLog(sql.DoEncrypt_Log());
			DataTable dt = getDataTable_Ext(sql, DMC_DB);
			fMaster.AddConsoleLog("Query execute Successfully");

			if (dt.hasRow())
			{
				foreach (DataRow dr in dt.Rows)
				{
					fMaster.AddConsoleLog("Start validating user input by SP");

					string sp_Name = dr["sp_name"].toString();
					string job_id = dr["job_id"].toString();

					string values = getSPValues(fMaster, fParameters, sp_Name, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");
					sql = string.Format(@"exec {0} {1}", sp_Name, values);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());

					DataTable rvDT = getDataTable_Ext(sql, fMaster);

					fMaster.AddConsoleLog("Query execute Successfully");


					string vCode = "";
					string vMsg = "";
					if (rvDT.hasRow())
					{
						vCode = rvDT.Rows[0]["vCode"].toString();
						vMsg = rvDT.Rows[0]["vMsg"].toString();
					}

					if (vCode != "1")
					{
						rv = $@"Validation Failed. Job ID ({job_id}) return error as >> {vMsg}";
						return rv;
					}
				}
			}

			fMaster.AddConsoleLog($@"Starting Execute Method Of Save Local Validation");
			return rv;
		}

		public string saveBySP_Local(FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Activating Save operation through SP");

			string rv = "";
			string vCode = "";
			string vMsg = "";

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";

			string apiUrl = "";


			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";

				string tableName = fMaster.TblName;

				sql = string.Format(@"SELECT * FROM FX_Form_Operation WHERE FormID = '{0}' AND FormOperation = 'SAVE'",
					fMaster.FormID);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());

				FormOperationDT = getDataTable_Ext(sql, DMC_DB);

				fMaster.AddConsoleLog($@"Query Executed Successfully");

				string spName = "";
				spName = FormOperationDT.Rows[0]["sp_name"].toString();

				//string values = getValues(fMaster, fParameters);
				string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ""); //Its also working
				insertSql = string.Format(@"exec {0} {1}", spName, values);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = insertSql;
				//DataTable rvDT = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


				DataTable rvDT = getDataTable_Ext(insertSql, fMaster);

				fMaster.AddConsoleLog($@"Query Executed Successfully");


				if (rvDT.hasRow())
				{
					foreach (DataColumn dc in rvDT.Columns)
					{
						if (dc.ColumnName.toUpper() == "VCODE")
						{
							vCode = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VMSG")
						{
							vMsg = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}

						if (rv.isNullOrEmpty())
						{
							rv = string.Format(@"{0}:{1}", dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
						else
						{
							rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
					}
				}

			}


			if (vCode.isNullOrEmpty())
			{
				vCode = "0";
			}

			if (vMsg.isNullOrEmpty())
			{
				vMsg = " ";
			}


			if (rv.isNullOrEmpty())
			{
				rv = $"{vCode}~{vMsg}";
			}
			else
			{
				rv = $"{vCode}~{vMsg} >> {rv}";
			}

			fMaster.AddConsoleLog($@"Ending Save Operation through sp Successfully");

			return rv;
		}


		public string saveByInlineQuery_Local(FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
		{
			string rv = "";
			string apiUrl = "";

			string insertSql = getInlineInsertSQL_Local(fMaster, fParameters, mSession);

			int count = 0;

			apiUrl = GetApiUrl();
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
			SpExecute_Entity pObj1 = new SpExecute_Entity();
			pObj1.sp_name = insertSql;
			count = apiUrl.PostAsync<int>(pObj1);


			if (count > 0)
			{
				//rv = string.Format(@"1~{0} Rows inserted.", count);
				rv = $@"1~Save Operation Successfull";
			}
			else
			{
				//rv = string.Format(@"0~{0} Rows inserted.", count);
				rv = $@"0~Save Operation Failed";
			}
			return rv;
		}

		public string getInlineInsertSQL_Local(FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
		{
			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			string insertSql = "";
			string sql = "";

			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{

				//string apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, mSession.customer.user_code);
				//FormParameterDT = Get<DataTable>(apiUrl);

				FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);

				//sql = $@"SELECT * FROM FX_Form_Field_Value_Template WHERE rid IN (SELECT RID FROM FX_FormFields WHERE FormID = '{fMaster.FormID}')";
				//DataTable FieldTemplate_Dt = sql.getDataTable();



				string tableName = fMaster.TblName;
				string cols = "";
				string values = "";

				#region if Insert by Inline Query

				foreach (DataRow dr in FormParameterDT.Rows)
				{
					string rid = dr["RID"].toString();
					string colName = dr["ColName"].toString();
					string datatype = dr["FieldDataType"].toString();
					string DefaultValues = dr["DefaultValues"].toString();
					string Ref_Field_YN = dr["Ref_Field_YN"].toString();
					string pValue = "";

					if (colName.toUpper() == "RID" && datatype.toUpper() == "INT")
					{
						continue;
					}

					if (!DefaultValues.isNullOrEmpty() && DefaultValues.toUpper() == "TSYSDATE")
					{
						pValue = DateTime.Now.toString(); //.ToString("dd-MMM-yyyy");
					}

					if (string.IsNullOrWhiteSpace(cols))
					{
						cols = cols + colName;
					}
					else
					{
						cols = cols + "," + colName;
					}

					//if (Ref_Field_YN == "Y")
					//{
					//    pValue = fMaster.Ref_Field_Value;
					//}


					foreach (FormFields p in fParameters)
					{
						if (p.ColName == colName)
						{
							if (p.EncryptYN == "Y")
							{
								if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
								{
									//pValue = p.FieldDateValue.ToString("dd-MMM-yyyy").ToEncrypt();
									if (p.FieldDateValue == DateTime.MinValue)
									{
										pValue = "NULL";
									}
									else
									{
										pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy").ToEncrypt();
									}

								}
								else
								{
									pValue = p.FieldValue.ToEncrypt();
								}
							}
							else
							{
								if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
								{
									//pValue = p.FieldDateValue.ToString("dd-MMM-yyyy");
									if (p.FieldDateValue == DateTime.MinValue)
									{
										pValue = "NULL";
									}
									else
									{
										pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
									}

								}
								else
								{
									pValue = p.FieldValue;
								}
							}
							break;
						}
					}




					if (string.IsNullOrWhiteSpace(pValue))
					{
						pValue = "NULL";
					}

					if (string.IsNullOrWhiteSpace(values))
					{
						if (pValue == "NULL")
						{
							values = string.Format(@"{0} {1}", values, pValue);
						}
						else
						{
							values = string.Format(@"{0} '{1}'", values, pValue);
						}
					}
					else
					{

						//bid09112021>>pValue = pValue.Replace("'", "''");

						if (pValue == "NULL")
						{
							values = string.Format(@"{0}, {1}", values, pValue);
						}
						else
						{
							values = string.Format(@"{0}, '{1}'", values, pValue);
						}
					}

				}

				#endregion  if Insert by Inline Query



				insertSql = string.Format(@"INPUT INTO {0}( {1}) values({2})", tableName, cols, values);


			}

			return insertSql;
		}



		#endregion


		#region Local UPDATE
		public string DoUpdate_Local(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update Local Update");

			string rv = "";
			string apiUrl = "";

			DataTable FormOperationDT = new DataTable();
			try
			{
				string validation_res = Update_Validation_Local(fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);

				if (validation_res == "OK")
				{
					string sql = string.Format(@"SELECT * FROM FX_Form_Operation WHERE FormID = '{0}' AND FormOperation = 'UPDATE'", fMaster.FormID);
					fMaster.AddConsoleLog($@"Query Executing As");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());

					FormOperationDT = getDataTable_Ext(sql, DMC_DB);

					fMaster.AddConsoleLog($@"Query Executed Successfully");


					string InsertTableName = fMaster.TblName;
					string ChangeTableStructureYN = fMaster.ChangeTableStructureYN;
					if (ChangeTableStructureYN.isNullOrEmpty())
					{
						ChangeTableStructureYN = "N";
					}


					if (FormOperationDT != null && FormOperationDT.Rows.Count > 0)
					{
						rv = updateBySP_Local(fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);
					}
					else
					{
						rv = updateByInlineQuery_Local(fMaster, fParameters, Edit_RID, mSession);
					}
				}
				else
				{
					rv = $@"0~{validation_res}";
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service DoUpdate_Local Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"DoUpdate_Local Error: {ex.Message}.");
				rv = ex.Message;
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Update Local Update");
			return rv;
		}

		public string Update_Validation_Local(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update Local Validation");
			string rv = "OK";

			string sql = string.Format(
				@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = 'VALIDATE_UPDATE'", fMaster.FormID);

			fMaster.AddConsoleLog("executing Query as");
			fMaster.AddConsoleLog(sql.DoEncrypt_Log());
			DataTable dt = getDataTable_Ext(sql, DMC_DB);
			fMaster.AddConsoleLog("Query execute Successfully");

			if (dt.hasRow())
			{
				foreach (DataRow dr in dt.Rows)
				{
					fMaster.AddConsoleLog("Start validating user input by SP");

					string sp_Name = dr["sp_name"].toString();
					string job_id = dr["job_id"].toString();

					string values = getSPValues(fMaster, fParameters, sp_Name, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");
					sql = string.Format(@"exec {0} {1}", sp_Name, values);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());

					DataTable rvDT = getDataTable_Ext(sql, fMaster);

					fMaster.AddConsoleLog("Query execute Successfully");


					string vCode = "";
					string vMsg = "";
					if (rvDT.hasRow())
					{
						vCode = rvDT.Rows[0]["vCode"].toString();
						vMsg = rvDT.Rows[0]["vMsg"].toString();
					}

					if (vCode != "1")
					{
						rv = $@"Validation Failed. Job ID ({job_id}) return error as >> {vMsg}";
						return rv;
					}
				}
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Update Local Validation");
			return rv;
		}

		public string updateByInlineQuery_Local(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Update By Inline Query Local");
			string rv = "";
			string apiUrl = "";
			int count = 0;
			string updateSql = getInlineUpdateSQL_ForLocal(fMaster, fParameters, Edit_RID, mSession);


			if (!updateSql.isNullOrEmpty())
			{
				apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
				SpExecute_Entity pObj2 = new SpExecute_Entity();
				pObj2.sp_name = updateSql;
				count = apiUrl.PostAsync<int>(pObj2);

				if (count > 0)
				{
					//rv = string.Format(@"1~{0} Rows Updated.", count);
					rv = $@"1~Update Operation Successfull";
				}
				else
				{
					//rv = string.Format(@"0~{0} Rows Updated.", count);
					rv = $@"0~Operation Executed but no record updated. Update Opeation Failed.";
				}
			}
			else
			{
				rv = $@"0~Fields are not allowed to update";
			}




			fMaster.AddConsoleLog($@"Successfully Execute Method Of Update By Inline Query Local");
			return rv;
		}

		public string getInlineUpdateSQL_ForLocal(FormMaster fMaster, List<FormFields> fParameters, string edit_RID, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Get Update By Inline Query Local");

			string rv = $@"UPD INTO {fMaster.TblName} set ";
			string afterSetStr = "";
			string pvalue = "";
			string whereClause = "";

			if (fParameters.Any(r => r.Update_Col_YN == "Y"))
			{
				foreach (FormFields f in fParameters)
				{
					#region getting pvalue

					if (f.FieldDataType.toUpper().In("INT", "DECIMAL", "NUMERIC", "NUMBER", "BIGINT"))
					{
						if (f.FieldValue.isNullOrEmpty())
						{
							pvalue = "NULL";
						}
						else
						{
							pvalue = f.FieldValue;
						}
					}
					else if (f.FieldDataType.toUpper().In("DATE", "DATETIME"))
					{
						if (f.FieldDateValue == DateTime.MinValue)
						{
							pvalue = "NULL";
						}
						else
						{
							pvalue = $@"'{f.FieldDateValue.ToString("dd-MMM-yyyy")}'";
						}
					}
					else
					{
						if (f.FieldValue.isNullOrEmpty())
						{
							pvalue = "NULL";
						}
						else
						{
							pvalue = $@"'{f.FieldValue}'";
						}

					}

					#endregion getting pvalue


					if (f.Update_Col_YN == "Y")//only these filed will be udpate
					{
						if (afterSetStr.isNullOrEmpty())
						{
							afterSetStr = $@" {f.ColName} = {pvalue}";
						}
						else
						{
							afterSetStr = $@" {afterSetStr},{f.ColName} = {pvalue}";
						}
					}//if update col Y end 
				}
			}
			else
			{
				rv = "";
			}

			if (!rv.isNullOrEmpty())
			{
				rv = $@"{rv} {afterSetStr} where rid = {edit_RID}";
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Get Update By Inline Query Local");
			return rv;
		}

		public string updateBySP_Local(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Activating Update Operation through SP");

			string rv = "";
			string vCode = "";
			string vMsg = "";

			DataTable FormMasterDT = new DataTable();
			DataTable FormParameterDT = new DataTable();
			DataTable FormOperationDT = new DataTable();
			string insertSql = "";
			string apiUrl = "";

			if (!string.IsNullOrWhiteSpace(fMaster.FormID))
			{
				string sql = "";

				string tableName = fMaster.TblName;

				sql = string.Format(@"SELECT * FROM FX_Form_Operation WHERE FormID = '{0}' AND FormOperation = 'UPDATE'", fMaster.FormID);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());

				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				//SpExecute_Entity pObj2 = new SpExecute_Entity();
				//pObj2.sp_name = sql;
				//FormOperationDT = apiUrl.PostAsync<DataTable>(pObj2);

				FormOperationDT = getDataTable_Ext(sql, DMC_DB);

				fMaster.AddConsoleLog($@"Query Executed Successfully");


				string spName = "";
				if (FormOperationDT.hasRow())
				{
					spName = FormOperationDT.Rows[0]["sp_name"].toString();
				}

				//string values = getValues(fMaster, fParameters);
				string values = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");

				fMaster.AddConsoleLog($@"Sp Parameter as");
				fMaster.AddConsoleLog(values.DoEncrypt_Log());



				insertSql = string.Format(@"exec {0} {1}", spName, values);

				fMaster.AddConsoleLog($@"Query Executing As");
				fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());


				//apiUrl = GetApiUrl();
				//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql_Ext");
				//SpExecute_Entity pObj = new SpExecute_Entity(); 
				//pObj.sp_name = insertSql;
				//DataTable rvDT = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

				DataTable rvDT = getDataTable_Ext(insertSql, fMaster);

				fMaster.AddConsoleLog($@"Query Executed Successfully");


				if (rvDT.hasRow())
				{
					foreach (DataColumn dc in rvDT.Columns)
					{
						if (dc.ColumnName.toUpper() == "VCODE")
						{
							vCode = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}
						else if (dc.ColumnName.toUpper() == "VMSG")
						{
							vMsg = rvDT.Rows[0][dc.ColumnName].toString();
							continue;
						}

						if (rv.isNullOrEmpty())
						{
							rv = string.Format(@"{0}:{1}", dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
						else
						{
							rv = string.Format(@" {0} >> {1}:{2}", rv, dc.ColumnName, rvDT.Rows[0][dc.ColumnName]);
						}
					}
				}


			}

			if (vCode.isNullOrEmpty())
			{
				vCode = "0";
			}

			if (vMsg.isNullOrEmpty())
			{
				vMsg = " ";
			}


			if (rv.isNullOrEmpty())
			{
				rv = $"{vCode}~{vMsg}";
			}
			else
			{
				rv = $"{vCode}~{vMsg} >> {rv}";
			}

			//fMaster.AddConsoleLog($@"Query Executing As");
			//fMaster.AddConsoleLog(insertSql.DoEncrypt_Log());
			fMaster.AddConsoleLog($@"Ending Update Operation through SP Successfully");

			return rv;
		}

		#endregion


		#region Local DELETE
		private string _doDelete_Local(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete Local");

			string rv = "";
			string apiUrl = "";
			string sql = "";
			try
			{
				string validation_res = Delete_Validation_Local(fMaster, fParameters, Edit_RID, mSession);

				if (validation_res == "OK")
				{
					sql = string.Format(@"SELECT * FROM FX_Form_Operation WHERE FormID = '{0}' AND FormOperation = 'DELETE'", fMaster.FormID);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					DataTable FormOperationDT = getDataTable_Ext(sql, DMC_DB);
					fMaster.AddConsoleLog("Query execute Successfully");

					string spName = "";
					if (FormOperationDT.hasRow())
					{
						spName = FormOperationDT.Rows[0]["sp_name"].toString();
					}

					if (spName.isNullOrEmpty() || spName == "INLINE")
					{
						rv = doDeleteByInlineSQL_Local(fMaster, fParameters, Edit_RID);
					}
					else
					{
						rv = doDeleteBySP(fMaster, fParameters, Edit_RID, mSession);
					}
				}
				else
				{
					rv = $@"0~{validation_res}";
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service _doDelete_Local Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"_doDelete_Local Error: {ex.Message}.");
				rv = ex.Message;
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Delete Local");
			return rv;
		}

		private string Delete_Validation_Local(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete Local Validation");

			string rv = "OK";

			string sql = string.Format(
				@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{0}' AND FormOperation = 'VALIDATE_DELETE'", fMaster.FormID);

			fMaster.AddConsoleLog("executing Query as");
			fMaster.AddConsoleLog(sql.DoEncrypt_Log());
			DataTable dt = getDataTable_Ext(sql, DMC_DB);
			fMaster.AddConsoleLog("Query execute Successfully");


			if (dt.hasRow())
			{
				foreach (DataRow dr in dt.Rows)
				{
					fMaster.AddConsoleLog("Start validating user input by SP");

					string sp_Name = dr["sp_name"].toString();
					string job_id = dr["job_id"].toString();

					string values = getSPValues(fMaster, fParameters, sp_Name, "", "", "", mSession, "");
					sql = string.Format(@"exec {0} {1}", sp_Name, values);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());

					DataTable rvDT = getDataTable_Ext(sql, fMaster);

					fMaster.AddConsoleLog("Query execute Successfully");


					string vCode = "";
					string vMsg = "";
					if (rvDT.hasRow())
					{
						vCode = rvDT.Rows[0]["vCode"].toString();
						vMsg = rvDT.Rows[0]["vMsg"].toString();
					}

					if (vCode != "1")
					{
						rv = $@"Validation Failed. Job ID ({job_id}) return error as >> {vMsg}";
						return rv;
					}
				}
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Delete Local Validation");
			return rv;
		}

		public string doDeleteByInlineSQL_Local(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Delete By Inline SQL Local");

			string rv = "";
			string sql = "";

			sql = $@"DEL INTO {fMaster.TblName} where rid = {Edit_RID}";

			string apiUrl = GetApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQueryReturnInt_Ext");
			SpExecute_Entity pObj2 = new SpExecute_Entity();
			pObj2.sp_name = sql;
			int count = apiUrl.PostAsync<int>(pObj2);

			if (count > 0)
			{
				rv = string.Format(@"1~{0} Rows Deleted.", count);
			}
			else
			{
				rv = string.Format(@"0~{0} Rows Deleted.", count);
			}


			fMaster.AddConsoleLog($@"Successfully Execute Method Of Delete By Inline SQL Local");
			return rv;
		}

		#endregion

		public string doHold(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			string rv = "";
			string sql = "";
			string vCode = "";
			string vMsg = "";

			DataTable dt = new DataTable();
			try
			{
				string fileNameRid = "";
				sql = $@"SELECT Form_Id, Temp_file_name_rid FROM FX_Form_TempFile_Name_RID WHERE Form_Id = '{fMaster.FormID}'";
				dt = getDataTable_Ext(sql, DMC_DB);

				if (dt.hasRow())
				{
					fileNameRid = dt.Rows[0]["Temp_file_name_rid"].toString();
					if (fParameters.Any(r => r.RID == fileNameRid))
					{
						//@temp_file_name varchar(50),
						//@user_code INT,
						//@form_id    varchar(10),
						//@data VARCHAR(3000),
						//@tdate DATETIME,
						//@branch_code VARCHAR(10)

						string temp_file_name = fParameters.FirstOrDefault(r => r.RID == fileNameRid).FieldValue;
						int user_code = fMaster.mSession.CurrentUser.user_code;
						string form_id = fMaster.FormID;
						string tdate_str = fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy");
						string branch_code = fMaster.mSession.generalInfo.branch_code;
						string data = "";

						foreach (FormFields p in fParameters)
						{
							string pValue = "";

							if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
							{
								if (p.FieldDateValue == null || p.FieldDateValue == DateTime.MinValue)
								{
									pValue = "";
								}
								else
								{
									pValue = p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy");
								}
							}
							else
							{
								if (!p.FieldValue.isNullOrEmpty())
								{
									pValue = p.FieldValue.Replace(",", "^");
								}
							}


							if (data.isNullOrEmpty())
							{
								data = $@"{p.RID}#{pValue}";
							}
							else
							{
								data = $@"{data}~{p.RID}#{pValue}";
							}
						}

						//data = data.Replace(",", "^");

						sql = $@"exec dwsp_save_partialSaveInfo '{temp_file_name}',{user_code},'{form_id}','{data}','{tdate_str}','{branch_code}'";
						DataTable res_dt = new DataTable();
						res_dt = getDataTable_Ext(sql, fMaster);
						if (res_dt.hasRow())
						{
							vCode = res_dt.Rows[0]["vCode"].toString();
							vMsg = res_dt.Rows[0]["vMsg"].toString();

							if (vCode == "1")
							{
								rv = $@"1~{vMsg}";
								return rv;
							}
							else
							{
								rv = $@"0~{vMsg}";
								return rv;
							}
						}
						else
						{
							rv = $@"Partial Save Function does not return anything.";
							return rv;
						}
					}
					else
					{
						rv = $@"Mapped field ({fileNameRid}) does not exist in form field list.";
						return rv;
					}

				}
				else
				{
					rv = $@"File Name Field Mapping information not found for this Form({fMaster.FormID})";
					return rv;
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service doHold Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"doHold Error: {ex.Message}.");
				rv = ex.Message;
				return rv;
			}

			return rv;
		}

		public DataTable TrnCancel(Voucher_Common_Entity vCom, string batchNo)
		{
			DataTable rvDt = new DataTable();
			try
			{
				//dwsp is not used due to  begin trsansaction and rollback is not used in dwsp
				string sql = $@"EXEC dwsp_Multiple_trn_cancel '{vCom.Branch_Code}','{batchNo}','{vCom.LC_Reference_No.Replace(',', '^')}'";
				rvDt = sql.getDataTable();

			}
			catch (Exception ex)
			{
				DataRow dr = rvDt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;

				rvDt.Rows.Add(dr);
			}

			return rvDt;
		}

		public DataTable checkBatchNo(string batchNo, DateTime tDate)
		{
			DataTable rvDt = new DataTable();
			try
			{
				//dwsp is not used due to  begin trsansaction and rollback is not used in dwsp
				string sql = $@"EXEC dwsp_checkBatch4Preview '{batchNo}','{tDate.ToString("dd-MMM-yyyy")}'";
				rvDt = sql.getDataTable();

			}
			catch (Exception ex)
			{
				DataRow dr = rvDt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;

				rvDt.Rows.Add(dr);
			}

			return rvDt;
		}

		public DataTable getNotAppliedVoucherBatch(Voucher_Common_Entity vCom)
		{
			DataTable rvDt = new DataTable();
			try
			{

				//string sql = $@"EXEC dwsp_auto_trn_insert_with_remark '{vCom.Branch_Code}','{vCom.Server_Date.ToString("dd-MMM-yyyy")}',{vCom.User_Code},
				//                        '{vCom.LC_Reference_No.Replace(',', '^')}','{vCom.LC_Type_Code}','{vCom.module_type}','{vCom.Bill_Ac_No.Replace(',', '^')}',
				//                        {vCom.Amount_FC},'{vCom.Curr_Code}',{vCom.FC_Rate},'{vCom.Operation_Type}','{vCom.FCRate_Type}','{vCom.Customer}',
				//                        '{vCom.Bank_Code}','{vCom.VoucherInfo}','{vCom.CustomerRemark.Replace(',', '^')}',
				//                        '{vCom.AddMoreRemarkYN}','{vCom.Current_FCRate_AppliedYN}','{vCom.Account_Wise_CurrencyYN}'";


				string sql = $@"EXEC dwsp_getNotAppliedBatch '{vCom.LC_Reference_No.Replace(',', '^')}','{vCom.LC_Type_Code}',
                                '{vCom.Operation_Type}','{vCom.Bill_Ac_No.Replace(',', '^')}','{vCom.Branch_Code}'";
				rvDt = sql.getDataTable();

			}
			catch (Exception ex)
			{
				rvDt = new DataTable();
			}

			return rvDt;
		}

		public DataTable getTempTrnTableForApply(DataTable tDt)
		{
			DataTable tempTrnDt = new DataTable();
			try
			{
				//tempTrnDt = new DataTable();
				//tempTrnDt.Columns.Add("Account No");
				//tempTrnDt.Columns.Add("Batch No");
				//tempTrnDt.Columns.Add("Dr/Cr");
				//tempTrnDt.Columns.Add("Amount FC");
				//tempTrnDt.Columns.Add("FC Rate");
				//tempTrnDt.Columns.Add("Amount");

				//foreach (DataRow dr in tDt.Rows)
				//{
				//    DataRow r = tempTrnDt.NewRow();
				//    r["Dr/Cr"] = dr["dr_cr"];
				//    r["Account No"] = dr["accountno"];
				//    r["Amount"] = dr["amount_tk"];
				//    r["Batch No"] = dr["batchno"];
				//    r["Amount FC"] = dr["amount_fc"];
				//    r["FC Rate"] = dr["fcrate"];

				//    tempTrnDt.Rows.Add(r);
				//}

				tempTrnDt = new DataTable();
				tempTrnDt.Columns.Add("Account No");
				tempTrnDt.Columns.Add("Account Name");
				tempTrnDt.Columns.Add("Batch No");
				tempTrnDt.Columns.Add("Reference No");
				tempTrnDt.Columns.Add("Bill No");
				tempTrnDt.Columns.Add("Dr/Cr");
				tempTrnDt.Columns.Add("Amount FC");
				tempTrnDt.Columns.Add("FC Rate");
				tempTrnDt.Columns.Add("Amount");

				foreach (DataRow dr in tDt.Rows)
				{
					DataRow r = tempTrnDt.NewRow();
					r["Dr/Cr"] = dr["dr_cr"];
					r["Account No"] = dr["accountno"];
					r["Account Name"] = dr["glAccountName"];
					r["Amount"] = dr["amount_tk"];
					r["Batch No"] = dr["batchno"];
					r["Reference No"] = dr["Reference_No"];
					r["Bill No"] = dr["bill_no"];
					r["Amount FC"] = dr["amount_fc"];
					r["FC Rate"] = dr["fcrate"];

					tempTrnDt.Rows.Add(r);
				}


			}
			catch (Exception ex)
			{
				tempTrnDt = new DataTable();
			}

			return tempTrnDt;
		}
		public DataTable getTempTrnTableForApplyFromPreviewTrn(DataTable tDt)
		{
			DataTable tempTrnDt = new DataTable();
			try
			{

				tempTrnDt = new DataTable();
				tempTrnDt.Columns.Add("Account No");
				tempTrnDt.Columns.Add("Account Name");
				tempTrnDt.Columns.Add("Batch No");
				tempTrnDt.Columns.Add("Reference No");
				tempTrnDt.Columns.Add("Bill No");
				tempTrnDt.Columns.Add("Dr/Cr");
				tempTrnDt.Columns.Add("Amount FC");
				tempTrnDt.Columns.Add("FC Rate");
				tempTrnDt.Columns.Add("Amount");

				foreach (DataRow dr in tDt.Rows)
				{
					DataRow r = tempTrnDt.NewRow();
					r["Dr/Cr"] = dr["dr_cr"];
					r["Account No"] = dr["accountno"];
					r["Account Name"] = dr["glAccountName"];
					r["Amount"] = dr["amount_tk"];
					r["Batch No"] = dr["batchno"];
					r["Reference No"] = dr["Reference_No"];
					r["Bill No"] = dr["bill_no"];
					r["Amount FC"] = dr["amount_fc"];
					r["FC Rate"] = dr["fcrate"];

					tempTrnDt.Rows.Add(r);
				}

			}
			catch (Exception ex)
			{
				tempTrnDt = new DataTable();
			}

			return tempTrnDt;
		}

		public DataTable dwsp_get_Account_Bal_Info(string AccountNO, FormMaster fMaster, string module, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Account Balance Info");

			DataTable dt = new DataTable();
			try
			{
				//string sql = $@"exec dwsp_get_Account_Status '{AccountNO}','{fMaster.lc_type_code}','{module}'";
				//DataTable dt = dmcData.getDataTable_Ext(sql);

				string sql = $@"exec dwsp_get_Account_Bal_Info '{AccountNO}','{fMaster.lc_type_code}','{module}','{mSession.generalInfo.branch_code}'";
				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				dt = getDataTable_Ext(sql, fMaster);
				fMaster.AddConsoleLog("Query execute Successfully");
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service dwsp_get_Account_Bal_Info Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"dwsp_get_Account_Bal_Info Error: {ex.Message}.");
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Account Balance Info");
			return dt;
		}


		public DataTable getFX_FormFieldValues(string RID, FormMaster fMaster, List<FormFields> fParameters)
		{
			DataTable dt = new DataTable();
			try
			{
				string sql = $@"SELECT * FROM FX_FormFieldValues WHERE RID = '{RID}'";
				dt = getDataTable_Ext(sql, DMC_DB);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getFX_FormFieldValues Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFX_FormFieldValues Error: {ex.Message}.");
			}
			return dt;

		}
		public DataTable getFormFieldValues(string RID, FormMaster fMaster, List<FormFields> fParameters)
		{
			DataTable dt = new DataTable();
			try
			{
				string sql = $@"SELECT * FROM FormFieldValues WHERE RID = '{RID}'";
				dt = getDataTable_Ext(sql, DMC_DB);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getFormFieldValues Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getFormFieldValues Error: {ex.Message}.");
			}
			return dt;

		}


		#region Live Working method commented at 04-12-2023 and moved to API
		public async Task LoadDropDown(FormFields field, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList)
		{
			fMaster.AddConsoleLog($@"Starting Execute Method Of Load Drop Down");

			try
			{

				//List<FieldValues> rvList = new List<FieldValues>();

				List<FieldValues> TemprvList = new List<FieldValues>();
				DataTable dt1 = new DataTable();
				string sql = "";
				DataTable dt = new DataTable();
				string LocalDev_YN = "N";



				sql = $@"SELECT * FROM FX_FormFieldValues WHERE RID = '{field.RID}'";
				//DataTable dt_Local = dataService.getDataTable_Ext(sql, DMC_DB);

				fMaster.AddConsoleLog("executing Query as");
				fMaster.AddConsoleLog(sql.DoEncrypt_Log());
				DataTable dt_Local = getDataTable_Ext(sql, DMC_DB);
				fMaster.AddConsoleLog("Query execute Successfully");



				//string APPID = "APPID".getSettingsValue();
				//bool ax = APPID.doCache_FX_FormFieldValues();

				//DataTable dt_Local = field.RID.getFX_FormFieldValues_dt_byRID();





				if (dt_Local.hasRow())
				{
					//For Local Dev
					dt = dt_Local;
					LocalDev_YN = "Y";
				}
				else
				{

					sql = $@"SELECT * FROM FormFieldValues WHERE RID = '{field.RID}'";
					//DataTable dt_Core = dataService.getDataTable(sql);

					fMaster.AddConsoleLog("executing Query as");
					fMaster.AddConsoleLog(sql.DoEncrypt_Log());
					DataTable dt_Core = getDataTable_Ext(sql, DMC_DB);
					fMaster.AddConsoleLog("Query execute Successfully");

					//bool bx = APPID.doCache_FieldValues();
					//DataTable dt_Core = field.RID.getFieldValues_dt_byRID();


					dt = dt_Core;
					LocalDev_YN = "N";
				}

				if (dt.hasRow())
				{
					foreach (DataRow dr in dt.Rows)
					{
						string RID = dr["RID"].toString();
						string sqlForValue = dr["ValueSource"].toString();
						string Value_Type = dr["Value_Type"].toString();

						if (RID == field.RID)
						{
							ParamValuesList.RemoveAll(x => x.RID == RID);

							if (Value_Type == "STATIC")
							{
								dt1 = new DataTable();

								Dictionary<string, object> pDic = new Dictionary<string, object>();
								pDic.Add("@RowData", sqlForValue);
								pDic.Add("@Delimeter1", "~");
								pDic.Add("@Delimeter2", "#");

								dt1 = pDic.InnerSplitString();

								foreach (DataColumn dc in dt1.Columns)
								{
									if (dc.ColumnName == "Col1")
									{
										dc.ColumnName = "DataText";
									}

									if (dc.ColumnName == "Col2")
									{
										dc.ColumnName = "DataValue";
									}
								}

							}
							else
							{
								dt1 = new DataTable();

								if (sqlForValue.Contains("{0}"))
								{
									#region for SP

									//List<FormFields> allFields = wsp_getFormParameters4InputList(fMaster, fMaster.mSession);//commented at 04-12-2023
									List<FormFields> allFields = fParameters.DeepCopy();

									string QuerySource = sqlForValue;
									string pSql = "";
									DataTable dt_dd = new DataTable();

									if (LocalDev_YN == "Y")
									{
										pSql = string.Format(@"select * from FX_Form_DDFill_Parameters where RID = '{0}'", RID);
										fMaster.AddConsoleLog("executing Query as");
										fMaster.AddConsoleLog(pSql.DoEncrypt_Log());
										dt_dd = getDataTable(pSql, DMC_DB);
										fMaster.AddConsoleLog("Query execute Successfully");


										//bool bx = APPID.doCache_FX_Form_DDFill_Parameters();
										//dt_dd = RID.getFX_Form_DDFill_Parameters();
									}
									else
									{
										pSql = string.Format(@"select * from wv_Form_DDFill_Parameters where RID = '{0}'", RID);
										fMaster.AddConsoleLog("executing Query as");
										fMaster.AddConsoleLog(pSql.DoEncrypt_Log());
										dt_dd = getDataTable(pSql, DMC_DB);
										fMaster.AddConsoleLog("Query execute Successfully");

										//bool bx = APPID.doCache_Form_DDFill_Parameters();
										//dt_dd = RID.getForm_DDFill_Parameters_dt();


									}

									List<Form_DDFill_Parameters> ddFilList = new List<Form_DDFill_Parameters>();

									ddFilList = dt_dd.ToConvetList<Form_DDFill_Parameters>();


									string[] values = new string[15];
									int i = 0;
									sql = "";
									foreach (Form_DDFill_Parameters ddf in ddFilList)
									{
										if (ddf.Value_Type == "SESSION")
										{
											ddf.Value = fMaster.mSession.getSessionValueByToken(fMaster.mSession, ddf.Value_Keyword);
										}
										if (ddf.Value_Type == "STATIC")
										{
											ddf.Value = ddf.Value_Keyword;
										}


										if (ddf.Value_Type == "FIELD")
										{
											FormFields first = null;
											if (fParameters.Any(r => r.RID == ddf.Value_Keyword)) //if field is visible
											{
												foreach (var r in fParameters)
												{
													if (r.RID == ddf.Value_Keyword)
													{
														first = r;
														break;
													}
												}
											}
											else
											{
												foreach (var r in allFields)
												{
													if (r.RID == ddf.Value_Keyword)
													{
														first = r;
														break;
													}
												}
											}



											if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
											{
												ddf.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
											}
											else
											{
												ddf.Value = first.FieldValue;
											}
										}

										if (ddf.Value.isNullOrEmpty())
										{
											values[i] = "";
										}
										else
										{
											values[i] = ddf.Value;
										}

										i += 1;

									}


									#region Prepare SQL


									if (ddFilList.Count == 1)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"));
									}
									if (ddFilList.Count == 2)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
									}
									if (ddFilList.Count == 3)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
									}
									if (ddFilList.Count == 4)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
									}
									if (ddFilList.Count == 5)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
									}
									if (ddFilList.Count == 6)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"));
									}
									if (ddFilList.Count == 7)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
									}
									if (ddFilList.Count == 8)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
									}
									if (ddFilList.Count == 9)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
									}
									if (ddFilList.Count == 10)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
									}
									if (ddFilList.Count == 11)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
									}
									if (ddFilList.Count == 12)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"));
									}
									if (ddFilList.Count == 13)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"));
									}
									if (ddFilList.Count == 14)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
									}
									if (ddFilList.Count == 15)
									{
										sql = string.Format(QuerySource, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
									}


									#endregion


									fMaster.AddConsoleLog("executing Query as");
									fMaster.AddConsoleLog(sql.DoEncrypt_Log());
									dt1 = sql.getDataTable();
									fMaster.AddConsoleLog("Query execute Successfully");


									#endregion

								}
								else
								{
									fMaster.AddConsoleLog("executing Query as");
									fMaster.AddConsoleLog(sqlForValue.DoEncrypt_Log());
									dt1 = getDataTable_Ext(sqlForValue);
									fMaster.AddConsoleLog("Query execute Successfully");
								}
							}


							TemprvList = dt1.ToConvetList<FieldValues>();
							foreach (var p in TemprvList)
							{
								p.RID = RID;
								p.ValueSource = sqlForValue;
							}

							ParamValuesList.AddRange(TemprvList);
							break;
						}
					}

					/* commented at 06-01-2025
					//var a = fParameters.FirstOrDefault(r => r.RID == field.RID);
					//if (a != null)
					//{
					//	fParameters.FirstOrDefault(r => r.RID == field.RID).Control_Type = "DD";
					//}
					//field.Control_Type = "DD";
					*/

					var a = fParameters.FirstOrDefault(r => r.RID == field.RID);
					if (a != null)
					{
						string GridContainerField_RID = a.Control_Type;
						if (GridContainerField_RID.isNullOrEmpty())
						{
							GridContainerField_RID = "";
						}
						else
						{
							GridContainerField_RID = a.Control_Type.Split(">>")[0];
						}

						if (fParameters.Any(r => r.RID == GridContainerField_RID))
						{
							fParameters.FirstOrDefault(r => r.RID == field.RID).Control_Type = $@"{GridContainerField_RID}>>DD";

							field.Control_Type = $@"{GridContainerField_RID}>>DD";
						}
						else
						{
							fParameters.FirstOrDefault(r => r.RID == field.RID).Control_Type = "DD";
							field.Control_Type = "DD";

						}
					}
					//field.Control_Type = "DD";



				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service LoadDropDown Method FormID >> {fMaster.FormID} and Field ID >> {field.RID}  and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"LoadDropDown Error: {ex.Message}.");
			}

			fMaster.AddConsoleLog($@"Successfully Execute Method Of Load Drop Down");

		}


		#endregion
		//public async Task LoadDropDown(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList)
		//{
		//    DMC_All_Class API_res = new DMC_All_Class();

		//    try
		//    {
		//        DMC_All_Class objInput = new DMC_All_Class();
		//        objInput.fMaster = fMaster;
		//        objInput.Fields_List = fParameters;
		//        objInput.paramValuesList = ParamValuesList;
		//        objInput.OperationName = "LOAD_DROPDOWN";

		//        API_res = GetApiResponse_General(objInput, "DoOtherEvent");

		//        foreach (FormFields f in fParameters)
		//        {
		//            FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);
		//            fParametersSource.CopyPropertiesTo(f);
		//        }
		//        API_res.fMaster.CopyPropertiesTo(fMaster);

		//        ParamValuesList.Clear();
		//        foreach (FieldValues f in API_res.paramValuesList)
		//        {
		//            ParamValuesList.Add(fMaster);
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        QueryExecution.InsertError2DB("", ex.Message, "DMC Service LoadDropDown Method");
		//        fMaster.AddConsoleLog($@"LoadDropDown Error: {ex.Message}.");
		//    }
		//}



		public async Task<DataTable> doDoneOnly(FormMaster fMaster, List<FormFields> fParameters, List<Charge_Voucher_UI_Entity> VoucherUI, MySession mSession, Voucher_Common_Entity vCom, string operationType, string BatchNumber)
		{
			DataTable rvDt = new DataTable();
			rvDt.Columns.Add("vCode");
			rvDt.Columns.Add("vMsg");


			return rvDt;
		}

		public string getVoucherinfo(List<Charge_Voucher_UI_Entity> VoucherUI)
		{
			string rv = "";

			foreach (Charge_Voucher_UI_Entity v in VoucherUI)
			{
				if (v.isSelected)
				{
					//VoucherInfo += string.Format(@" # {0} , {1} , {2},{3},{4}", lChargeCode.Text.toTrim(),
					//    lAccountno.Text.toTrim(),
					//    tamount.Text.toTrim(), tBranch_code.Text.toTrim(), lRID.Text.toTrim());

					rv += $@"# {v.charge_code} , {v.Accountno} , {v.amount_local.toDecimal(2)},{v.BranchCode},{v.RID},{v.amount_fc_string.toDecimal(4)}, {v.rate_string.toDecimal(4)},{v.adj_ref_no}";

				}
			}

			rv = rv.Replace(",", "^");

			return rv;
		}

		public DataTable getConfirmationInfo(string FromOperationName, FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo,
			string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string spName = "";
				string queryValue = "";
				string sql = "";

				if (FromOperationName == "SAVE")
				{
					spName = $@"dwsp_view_save_trn_{fMaster.FormID}";
				}
				else if (FromOperationName == "UPDATE")
				{
					spName = $@"dwsp_view_update_trn_{fMaster.FormID}";
				}
				else if (FromOperationName == "DO_AUTH")
				{
					spName = $@"dwsp_auth_warning_{fMaster.FormID}";
				}
				else if (FromOperationName == "DO_UNAUTH")
				{
					spName = $@"dwsp_unauth_warning_{fMaster.FormID}";
				}
				else if (!FromOperationName.isNullOrEmpty())
				{
					string[] operationArray = FromOperationName.Split("~");
					if (operationArray[0] == "LOSS_FOCUS")
					{
						spName = $@"dwsp_warning_{operationArray[1]}";
					}
				}

				queryValue = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");
				if (queryValue.isNullOrEmpty())
				{
					rvDt = new DataTable();
					return rvDt;
				}

				sql = $@"exec {spName} {queryValue}";


				rvDt = sql.getDataTable();

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getConfirmationInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getConfirmationInfo Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}

		public DataTable get_Preview_Trn_Dt(string FromOperationName, DataTable ConfirmationDt, FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo,
			string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{
				//string sql = string.Format(@"SELECT RID , FormID 'FormID',FormName 'Form Name',NumberOfColumns Col FROM wv_FormMstr WHERE FormID LIKE '%{0}%' OR FormName LIKE '%{0}%' ", SearchKey);

				//rvDt = getDataTable(sql);


				string[] ColumnsToBeDeleted = { "DMC_QUESTION", "DMC_MODAL_TITLE", "DMC_COMPONENT_NAME", "DMC_YES_BTN_YN", "DMC_YES_BTN_CAPTION", "DMC_NO_BTN_YN", "DMC_NO_BTN_CAPTION" };

				foreach (string ColName in ColumnsToBeDeleted)
				{
					if (ConfirmationDt.Columns.Contains(ColName))
					{
						ConfirmationDt.Columns.Remove(ColName);
					}
				}


				rvDt = ConfirmationDt;

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service get_Preview_Trn_Dt Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"get_Preview_Trn_Dt Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}




		public List<FormFields> getAllowedFieldsForModify(FormMaster fMaster, List<FormFields> fParameters)
		{
			List<FormFields> rvList = new List<FormFields>();

			string sql = "";

			try
			{
				//sql = $@"exec dwsp_get_Allowed_Fields_Modify '{fMaster.FormID}'";

				if (fMaster.mSession.appSettings.DatabaseType == "ORACLE")
				{
					sql = $@"SELECT RID, enableYN, DefaultValues,Modify_Module,Ref_Field_YN,validation_sp_name FROM {DMC_DB}.Form_Modify_Info WHERE FormID = '{fMaster.FormID}' AND status = 1";
				}
				else
				{
					sql = $@"SELECT RID, enableYN, DefaultValues,Modify_Module,Ref_Field_YN,validation_sp_name FROM {DMC_DB}.dbo.Form_Modify_Info WHERE FormID = '{fMaster.FormID}' AND status = 1";
				}



				DataTable dt = sql.getDataTable();
				if (dt.hasRow())
				{
					foreach (DataRow dr in dt.Rows)
					{
						string rid = dr["RID"].toString();
						string EnableYN = dr["EnableYN"].toString();
						string DefaultValues = dr["DefaultValues"].toString();

						string Modify_Module = dr["Modify_Module"].toString();
						string Ref_Field_YN = dr["Ref_Field_YN"].toString();
						string validation_sp_name = dr["validation_sp_name"].toString();


						if (EnableYN.isNullOrEmpty())
						{
							EnableYN = "N";
						}


						FormFields a = fParameters.FirstOrDefault(r => r.RID == rid);

						FormFields b = a.DeepCopy();
						b.enableYN = EnableYN;
						b.DefaultValues = DefaultValues;
						b.Modify_Module = Modify_Module;
						b.Ref_Field_YN = Ref_Field_YN;
						b.validation_sp_name = validation_sp_name;

						if (!DefaultValues.isNullOrEmpty())
						{
							if (b.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
							{
								try
								{
									if (DefaultValues.toUpper() == "TSYSDATE")
									{
										b.FieldDateValue = DateTime.Now;
									}
									else if (DefaultValues.toUpper() == "TDATE")
									{
										b.FieldDateValue = fMaster.mSession.getSessionValueByToken(fMaster.mSession, "TDATE").toDateTime();
									}
									else
									{
										b.FieldDateValue = DefaultValues.toDateTime();
									}
								}
								catch (Exception exasdfas)
								{

								}
							}
							else
							{
								if (DefaultValues.toUpper() == "TDATE")
								{
									b.FieldValue = fMaster.mSession.getSessionValueByToken(fMaster.mSession, "TDATE");
								}
								else
								{
									b.FieldValue = DefaultValues;
								}
							}
						}


						if (a != null)
						{
							rvList.Add(b);
						}

					}
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getAllowedFieldsForModify Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getAllowedFieldsForModify Error: {ex.Message}.");
				rvList = new List<FormFields>();
			}



			return rvList;
		}

		//public string doModifyApply(FormMaster fMaster, List<FormFields> fParameters, string edit_RID, List<FieldValues> paramValuesList, MySession mSession)
		//{
		//    string rv = "";

		//    string sql = "";
		//    try
		//    {
		//        sql = $@"SELECT * FROM Form_Operation WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'MODIFY' ";
		//        DataTable dt = getDataTable(sql,DMC_DB);

		//        if(dt.hasRow())
		//        {
		//            string sp_Name = dt.Rows[0]["sp_name"].toString();

		//            string sp_para_values = getSPValues(fMaster, fParameters, sp_Name, "", "", "", mSession, "");

		//            string insertSql = string.Format(@"exec {0} {1}", sp_Name, sp_para_values);

		//            dt = getDataTable_Ext(insertSql);

		//            if(dt.hasRow())
		//            {
		//                string vCode_modify = dt.Rows[0]["vCode"].toString();
		//                string vMsg_modify = dt.Rows[0]["vMsg"].toString();

		//                rv = $@"{vCode_modify}~{vMsg_modify}";

		//            }
		//            else
		//            {
		//                rv = "Modification Routine does not returning anything.";
		//            }

		//        }
		//        else
		//        {
		//            rv = "Data Modification is not allowed for this Screen. Please contact with Admin.";
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        rv = ex.Message;
		//    }





		//    rv = $@"1~{rv}";

		//    return rv;
		//}

		public string doModifyApply(FormMaster fMaster, List<FormFields> fParameters, string edit_RID, List<FieldValues> paramValuesList, MySession mSession)
		{
			string rv = "";

			string sql = "";
			string vCode = "";
			string vMsg = "";

			try
			{

				string sp_values = "";
				string validation_sp_name = fParameters.FirstOrDefault(r => !r.validation_sp_name.isNullOrEmpty()).validation_sp_name;
				if (!validation_sp_name.isNullOrEmpty())
				{
					sp_values = getSPValues(fMaster, fParameters, validation_sp_name, "", "", "", mSession, "");
				}

				sql = $@"exec {validation_sp_name} {sp_values}";
				DataTable dt = sql.getDataTable();
				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();
				}
				else
				{
					rv = "Validation Logics Not Found";
					return rv;
				}


				if (vCode == "1")
				{
					DMC_All_Class objInput = new DMC_All_Class();
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.Edit_RID = edit_RID;
					objInput.mSession = mSession;
					objInput.OperationName = "MODIFY";



					DMC_All_Class apiResponseObj = GetApiResponse_MODIFY(objInput);

					/*
                    foreach (FormFields f in fParameters)
                    {
                        f.FieldValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldValue;
                        f.FieldDateValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldDateValue;
                        f.enableYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).enableYN;
                        f.VisibleYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).VisibleYN;
                    }

                    fMaster.lc_type_code = apiResponseObj.fMaster.lc_type_code;
                    fMaster.charge_voucher_opType = apiResponseObj.fMaster.charge_voucher_opType;
                    fMaster.margin_voucher_opType = apiResponseObj.fMaster.margin_voucher_opType;
                    fMaster.Save_Btn_VisibleYN = apiResponseObj.fMaster.Save_Btn_VisibleYN;
                    fMaster.Update_Btn_VisibleYN = apiResponseObj.fMaster.Update_Btn_VisibleYN;
                    fMaster.Delete_Btn_VisibleYN = apiResponseObj.fMaster.Delete_Btn_VisibleYN;
					fMaster.FormViewBag = apiResponseObj.fMaster.FormViewBag;
                    */


					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);

						fParametersSource.CopyPropertiesTo(f);

					}
					apiResponseObj.fMaster.CopyPropertiesTo(fMaster);

					rv = apiResponseObj.RetrunMessageAfterSAVEOperation;

				}
				else
				{
					rv = vMsg;
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service doModifyApply Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"doModifyApply Error: {ex.Message}.");
				rv = ex.Message;
			}





			//rv = $@"1~{rv}";

			return rv;
		}



		//For Grid UI
		#region For Grid UI
		public async Task SetIslamicFormName(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			string rv = "";

			string sql = "";
			string vCode = "";
			string vMsg = "";
			DataTable dt = new DataTable();

			try
			{
				string islamicFormName = "";

				//string APPID = "APPID".getSettingsValue();
				//bool ax = APPID.doCache_Form_Meta_Info();

				//var metaInfo = fMaster.FormID.getForm_Meta_Info("FORM_CAPTION_ISLAMIC");
				//islamicFormName = metaInfo.Meta_Value;


				sql = $@"SELECT * FROM Form_Meta_Info WHERE Status = 1 and Meta_Key = 'FORM_CAPTION_ISLAMIC' AND Meta_ID = '{fMaster.FormID}'";
				dt = getDataTable(sql);
				if (dt.hasRow())
				{
					islamicFormName = dt.Rows[0]["Meta_Value"].toString();
				}



				if (!islamicFormName.isNullOrEmpty())
				{
					fMaster.FormName_Islamic = islamicFormName;
				}



			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service SetIslamicFormName Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"SetIslamicFormName Error: {ex.Message}.");
				rv = ex.Message;
			}
		}

		public async Task SetGridFormFields(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			string rv = "";

			string sql = "";
			DataTable dt = new DataTable();
			try
			{
				foreach (FormFields f in fParameters.Where(x => x.VisibleYN == "Y").ToList().OrderBy(r => r.SortOrder))
				{
					string dtColName = fMaster.IslamicYN == "Y" ? f.FieldCaption_Islamic : f.FieldCaption;
					dtColName = dtColName.toUpper();

					if (f.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
					{
						dt.Columns.Add(dtColName, typeof(DateTime));
					}
					else if (f.FieldDataType.toUpper().In("INT", "INTEGER"))
					{
						dt.Columns.Add(dtColName, typeof(int));
					}
					else if (f.FieldDataType.toUpper().In("DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
					{
						dt.Columns.Add(dtColName, typeof(decimal));
					}
					else
					{
						dt.Columns.Add(dtColName, typeof(string));
					}
				}

				DataRow dr = dt.NewRow();
				dt.Rows.Add(dr);
				fMaster.gridFieldSource = dt;
				fMaster.resetGridUI();
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service SetGridFormFields Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"SetGridFormFields Error: {ex.Message}.");
				rv = ex.Message;
			}
		}
		public async Task SetGridControl(FormFields field, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			string rv = "";

			string sql = "";
			DataTable dt = new DataTable();
			try
			{
				//foreach (FormFields f in fParameters.Where(x => x.Control_Type == field.RID).ToList().OrderBy(r => r.SortOrder))//commented at 06-01-2025
				foreach (FormFields f in fParameters.Where(x => !x.Control_Type.isNullOrEmpty() && x.Control_Type.Split(">>")[0] == field.RID).ToList().OrderBy(r => r.SortOrder))
				{
					string dtColName = fMaster.IslamicYN == "Y" ? f.FieldCaption_Islamic : f.FieldCaption;

					//dt.Columns.Add(f.RID);

					if (f.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
					{
						dt.Columns.Add(dtColName, typeof(DateTime));
					}
					else if (f.FieldDataType.toUpper().In("INT", "INTEGER"))
					{
						dt.Columns.Add(dtColName, typeof(int));
					}
					else if (f.FieldDataType.toUpper().In("DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
					{
						dt.Columns.Add(dtColName, typeof(decimal));
					}
					else
					{
						dt.Columns.Add(dtColName, typeof(string));
					}
				}


				DataRow dr = dt.NewRow();
				dt.Rows.Add(dr);
				fParameters.FirstOrDefault(r => r.RID == field.RID).gridFieldSource = dt;
				fParameters.FirstOrDefault(r => r.RID == field.RID).resetGridUI();
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service SetGridControl Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"SetGridControl Error: {ex.Message}.");
				rv = ex.Message;
			}
		}

		public async Task AddNewRow(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			string rv = "";
			try
			{
				string sql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'BTN_ADD_ROW'";
				DataTable dt = getDataTable(sql, DMC_DB);

				if (dt.hasRow())
				{


					/*
					string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
					AssemblyName assemblyName = new AssemblyName();
					if (File.Exists(DBdllPath))
					{
						assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
					}
					else
					{
						Assembly currentAssem = Assembly.GetExecutingAssembly();
						string currntPath = currentAssem.Location;
						string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
						var path = Path.Combine(dllPath, DBdllPath);
						assemblyName = AssemblyLoadContext.GetAssemblyName(path);
					}

					var assembly = Assembly.Load(assemblyName);
					var type = assembly.GetType(dt.Rows[0]["Logic_Class"].toString());//assembly.GetType(fMaster.Logic_Class);
					object instance = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod(dt.Rows[0]["Function_Name"].toString());//type.GetMethod(fMaster.Save_Func_Name);

					rv = (string)method.Invoke(instance, new object[] { fMaster, fParameters, paramValuesList });
					*/

					string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
					string className = dt.Rows[0]["Logic_Class"].toString();
					string methodName = dt.Rows[0]["Function_Name"].toString();

					DMC_All_Class API_res = new DMC_All_Class();
					//fMaster, fParameters, paramValuesList, vCode, vMsg, mSession
					DMC_All_Class objInput = new DMC_All_Class();
					objInput.Fields = new FormFields();
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.paramValuesList = paramValuesList;
					//objInput.vCode = vCode;
					//objInput.vMsg = vMsg;
					//objInput.mSession = mSession;
					objInput.OperationName = "ADD_NEW_ROW";
					objInput.Logic_Class = className;
					objInput.Function_Name = methodName;
					objInput.DLL_Path = DBdllPath;

					API_res = GetApiResponse_General(objInput, "DoOtherEvent");

					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

						fParametersSource.CopyPropertiesTo(f);
					}
					API_res.fMaster.CopyPropertiesTo(fMaster);

					paramValuesList.Clear();
					foreach (FieldValues f in API_res.paramValuesList)
					{
						paramValuesList.Add(f);
					}


				}
				else
				{
					DataRow dr = fMaster.gridFieldSource.NewRow();
					fMaster.gridFieldSource.Rows.Add(dr);

					int new_rowid = fMaster.gridValueList.Max(r => r.rowid);
					new_rowid += 1;

					foreach (DataColumn dc in fMaster.gridFieldSource.Columns)
					{
						DMC_GridUI_Entity p = new DMC_GridUI_Entity();
						p.rowid = new_rowid;
						p.columnName = dc.ColumnName;
						p.value = Convert.ToString(fMaster.gridFieldSource.Rows[new_rowid][dc]);
						fMaster.gridValueList.Add(p);
					}
				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service AddNewRow Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"AddNewRow Error: {ex.Message}.");
				throw ex;
			}


		}
		public async Task AddNewRow_GridControl(FormFields field, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			string rv = "";
			try
			{
				string sql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{field.FormID}' AND RID = '{field.RID}' AND FormOperation = 'BTN_ADD_ROW'";
				DataTable dt = getDataTable(sql, DMC_DB);

				if (dt.hasRow())
				{

					/*
					string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
					AssemblyName assemblyName = new AssemblyName();
					if (File.Exists(DBdllPath))
					{
						assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
					}
					else
					{
						Assembly currentAssem = Assembly.GetExecutingAssembly();
						string currntPath = currentAssem.Location;
						string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
						var path = Path.Combine(dllPath, DBdllPath);
						assemblyName = AssemblyLoadContext.GetAssemblyName(path);
					}

					var assembly = Assembly.Load(assemblyName);
					var type = assembly.GetType(dt.Rows[0]["Logic_Class"].toString());//assembly.GetType(fMaster.Logic_Class);
					object instance = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod(dt.Rows[0]["Function_Name"].toString());//type.GetMethod(fMaster.Save_Func_Name);

					rv = (string)method.Invoke(instance, new object[] { field, fMaster, fParameters, paramValuesList });
					*/


					string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
					string className = dt.Rows[0]["Logic_Class"].toString();
					string methodName = dt.Rows[0]["Function_Name"].toString();

					DMC_All_Class API_res = new DMC_All_Class();
					//field, fMaster, fParameters, paramValuesList
					DMC_All_Class objInput = new DMC_All_Class();
					objInput.Fields = field;
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.paramValuesList = paramValuesList;
					//objInput.vCode = vCode;
					//objInput.vMsg = vMsg;
					//objInput.mSession = mSession;
					objInput.OperationName = "ADD_NEW_ROW_GRID_CONTROL";
					objInput.Logic_Class = className;
					objInput.Function_Name = methodName;
					objInput.DLL_Path = DBdllPath;

					API_res = GetApiResponse_General(objInput, "DoOtherEvent");

					API_res.Fields.CopyPropertiesTo(field);
					foreach (FormFields f in fParameters)
					{
						FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

						fParametersSource.CopyPropertiesTo(f);
					}
					API_res.fMaster.CopyPropertiesTo(fMaster);

					paramValuesList.Clear();
					foreach (FieldValues f in API_res.paramValuesList)
					{
						paramValuesList.Add(f);
					}


				}
				else
				{
					foreach (FormFields f in fParameters.Where(r => r.Control_Type == "GRID" && r.RID == field.RID))
					{
						DataRow dr = f.gridFieldSource.NewRow();
						f.gridFieldSource.Rows.Add(dr);

						//int new_rowid = fMaster.gridValueList.Max(r => r.rowid);//Commented at 05-01-2025
						int new_rowid = f.gridValueList.Max(r => r.rowid);
						new_rowid += 1;

						foreach (DataColumn dc in f.gridFieldSource.Columns)
						{
							DMC_GridUI_Entity p = new DMC_GridUI_Entity();
							p.rowid = new_rowid;
							p.columnName = dc.ColumnName;
							p.value = Convert.ToString(f.gridFieldSource.Rows[new_rowid][dc]);
							//fMaster.gridValueList.Add(p);//Commented at 05-01-2025
							f.gridValueList.Add(p);
						}
					}
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service AddNewRow_GridControl Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"AddNewRow_GridControl Error: {ex.Message}.");
				throw ex;
			}

		}

		public async Task RemoveLastRow(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			//try
			//{

			DataRow rowsToRemove = fMaster.gridFieldSource.Rows[fMaster.gridFieldSource.Rows.Count - 1];
			fMaster.gridFieldSource.Rows.Remove(rowsToRemove);
			fMaster.gridFieldSource.AcceptChanges();

			int new_rowid = fMaster.gridValueList.Max(r => r.rowid);
			//var itemToRemove = fMaster.gridValueList.Single(r => r.rowid == new_rowid);
			fMaster.gridValueList.RemoveAll(r => r.rowid == new_rowid);



			//}
			//catch (Exception ex)
			//{

			//}


		}
		public async Task RemoveLastRow_GridControl(FormFields field, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			try
			{
				int length = fParameters.FirstOrDefault(r => r.RID == field.RID).gridFieldSource.Rows.Count;
				DataRow rowsToRemove = fParameters.FirstOrDefault(r => r.RID == field.RID).gridFieldSource.Rows[length - 1];
				fParameters.FirstOrDefault(r => r.RID == field.RID).gridFieldSource.Rows.Remove(rowsToRemove);
				fParameters.FirstOrDefault(r => r.RID == field.RID).gridFieldSource.AcceptChanges();

				int new_rowid = fParameters.FirstOrDefault(r => r.RID == field.RID).gridValueList.Max(r => r.rowid);
				//var itemToRemove = fParameters.FirstOrDefault(r => r.RID == field.RID).gridValueList.FirstOrDefault(r => r.rowid == new_rowid);
				fParameters.FirstOrDefault(r => r.RID == field.RID).gridValueList.RemoveAll(r => r.rowid == new_rowid);
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}

		public async Task DoLossFocus_Grid(DMC_GridUI_Entity gridCell, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			try
			{

				/*

				AssemblyName assemblyName = new AssemblyName();

				if (File.Exists(fMaster.DLL_Path))
				{
					assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
				}
				else
				{
					Assembly currentAssem = Assembly.GetExecutingAssembly();
					string currntPath = currentAssem.Location;
					string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
					var path = Path.Combine(dllPath, fMaster.DLL_Path);
					assemblyName = AssemblyLoadContext.GetAssemblyName(path);
				}

				var assembly = Assembly.Load(assemblyName);
				var type = assembly.GetType(fMaster.Logic_Class);
				object instance = Activator.CreateInstance(type);
				MethodInfo method = type.GetMethod(fMaster.Lost_Focus_Func_Name);
				//string value, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList
				string rv = (string)method.Invoke(instance, new object[] { gridCell, fParameters, fMaster, paramValuesList });
				*/


				string DBdllPath = fMaster.DLL_Path;
				string className = fMaster.Logic_Class;
				string methodName = fMaster.Lost_Focus_Func_Name;

				DMC_All_Class API_res = new DMC_All_Class();
				//field, fMaster, fParameters, paramValuesList
				DMC_All_Class objInput = new DMC_All_Class();
				//objInput.Fields = field;
				objInput.gridCell = gridCell;
				objInput.fMaster = fMaster;
				objInput.Fields_List = fParameters;
				objInput.paramValuesList = paramValuesList;
				//objInput.vCode = vCode;
				//objInput.vMsg = vMsg;
				//objInput.mSession = mSession;//DoLossFocus_Grid
				objInput.OperationName = "DO_LOSS_FOCUS_GRID";
				objInput.Logic_Class = className;
				objInput.Function_Name = methodName;
				objInput.DLL_Path = DBdllPath;

				API_res = GetApiResponse_General(objInput, "DoOtherEvent");

				API_res.gridCell.CopyPropertiesTo(gridCell);
				foreach (FormFields f in fParameters)
				{
					FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

					fParametersSource.CopyPropertiesTo(f);
				}
				API_res.fMaster.CopyPropertiesTo(fMaster);

				paramValuesList.Clear();
				foreach (FieldValues f in API_res.paramValuesList)
				{
					paramValuesList.Add(f);
				}

				string rv = API_res.RetrunMessageAfterSAVEOperation;




				fMaster.AddConsoleLog($@"Ending Custome Save Operation with result as >> {rv}");

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service DoLossFocus_Grid Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"DoLossFocus_Grid Error: {ex.Message}.");
			}


		}


		#endregion For Grid UI


		public string doCopyEvent(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo,
			string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";

			if (fMaster.CopyEvent.isNullOrEmpty())
			{
				foreach (FormFields f in fParameters)
				{
					if (f.UniqueYN == "Y" || f.ClearValueWhileCopyYN == "Y")
					{
						//f.FieldValue = "";//commented by zaman at 11-04-2026
						if (f.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
						{
							f.FieldDateValue = DateTime.MinValue;
						}
						else
						{
							f.FieldValue = "";
						}
					}


					string[] clearValueArray = f.ClearValueWhileCopyYN.Split("~");

					if (clearValueArray.Length == 1)
					{
						if (f.ClearValueWhileCopyYN == "Y")
						{
							//f.FieldValue = "";//commented by zaman at 11-04-2026
							if (f.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
							{
								f.FieldDateValue = DateTime.MinValue;
							}
							else
							{
								f.FieldValue = "";
							}

						}
					}
					else if (clearValueArray.Length >= 2)
					{
						if (clearValueArray[1] == "N")
						{
							f.enableYN = "N";
						}
						else
						{
							f.enableYN = "Y";
						}
					}
					else if (clearValueArray.Length >= 3)
					{
						if (clearValueArray[2] == "N")
						{
							f.VisibleYN = "N";
						}
						else
						{
							f.VisibleYN = "Y";
						}
					}




					if (!f.SessionValueToken.isNullOrEmpty())
					{
						if (f.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
						{
							f.FieldDateValue = mSession.getSessionValueByToken(mSession, f.SessionValueToken).toDateTime();
						}
						else
						{
							f.FieldValue = mSession.getSessionValueByToken(mSession, f.SessionValueToken);
						}
					}
				}

				rv = $@"1~Success";
			}
			else
			{
				fMaster.AddConsoleLog($@"Starting Custome copy event.");


				/* commented at 05-08-2023
				AssemblyName assemblyName = new AssemblyName();
				if (File.Exists(fMaster.DLL_Path))
				{
					assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
				}
				else
				{
					Assembly currentAssem = Assembly.GetExecutingAssembly();
					string currntPath = currentAssem.Location;
					string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
					var path = Path.Combine(dllPath, fMaster.DLL_Path);
					assemblyName = AssemblyLoadContext.GetAssemblyName(path);
				}

				var assembly = Assembly.Load(assemblyName);
				var type = assembly.GetType(fMaster.Logic_Class);
				object instance = Activator.CreateInstance(type);
				MethodInfo method = type.GetMethod(fMaster.CopyEvent);

				rv = (string)method.Invoke(instance, new object[] { FormID, fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, ParamValuesList, CommonVoucherInfo, mSession });
				*/

				DMC_All_Class objInput = new DMC_All_Class();
				objInput.FormID = FormID;
				objInput.fMaster = fMaster;
				objInput.Fields_List = fParameters;
				objInput.Edit_RID = Edit_RID;
				objInput.ChargeVoucherInfo = ChargeVoucherInfo;
				objInput.MarginVoucherInfo = MarginVoucherInfo;
				objInput.paramValuesList = ParamValuesList;
				objInput.CommonVoucherInfo = CommonVoucherInfo;
				objInput.mSession = mSession;
				objInput.OperationName = "DOCOPY";


				DMC_All_Class apiResponseObj = GetApiResponse_SAVE(objInput);

				foreach (FormFields f in fParameters)
				{
					FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);
					fParametersSource.CopyPropertiesTo(f);
				}
				apiResponseObj.fMaster.CopyPropertiesTo(fMaster);
				ParamValuesList.Clear();
				foreach (FieldValues f in apiResponseObj.paramValuesList)
				{
					ParamValuesList.Add(f);
				}
				rv = apiResponseObj.RetrunMessageAfterSAVEOperation;





				fMaster.AddConsoleLog($@"Ending Custome copy Operation with result as >> {rv}");

				if (rv == "1" || rv == "OK" || rv == "Success" || rv == "SUCCESS")
				{
					rv = $@"1~Success";
				}
			}



			return rv;
		}

		public async Task LoadFormMetaInfo(FormMaster fMaster, List<FormFields> fParameters)
		{
			try
			{
				string sql = "";
				DataTable dt = new DataTable();



				sql = $@"SELECT a.Meta_ID,a.Meta_Key,a.Meta_Value,a.Status,a.tsys_date,a.Meta_Value_deatils,a.Meta_Group 
				                    FROM Form_Meta_Info a, FormFields b 
				                    WHERE a.Meta_ID = b.RID AND b.FormID = '{fMaster.FormID}' 
				                    AND a.Meta_Key IN ('TBL_COL_NAME_REMAP','MIN_LENGTH')
				                    AND a.Status = 1";

				dt = getDataTable_Ext(sql, DMC_DB);



				//var query = from meta in allMetaInfoList
				//			join field in allFieldList
				//				 on meta.Meta_ID equals field.RID
				//			select new
				//			{
				//				meta.Meta_ID,
				//				meta.Meta_Value
				//			};


				if (dt.hasRow())
				{
					foreach (DataRow dr in dt.Rows)
					{
						string Meta_ID = dr["Meta_ID"].toString();
						string Meta_Key = dr["Meta_Key"].toString();
						string Meta_Value = dr["Meta_Value"].toString();
						string Meta_Group = dr["Meta_Group"].toString();

						if (Meta_Key == "TBL_COL_NAME_REMAP")
						{
							if (fParameters.FirstOrDefault(r => r.RID == Meta_ID).tbl_col_name_remap_List == null)
							{
								fParameters.FirstOrDefault(r => r.RID == Meta_ID).tbl_col_name_remap_List = new List<TBL_COL_NAME_REMAP>();
							}

							TBL_COL_NAME_REMAP col = new TBL_COL_NAME_REMAP();
							col.RID = Meta_ID;
							col.TBL_NAME = Meta_Group;
							col.tbl_col_name = Meta_Value;

							fParameters.FirstOrDefault(r => r.RID == Meta_ID).tbl_col_name_remap_List.Add(col);
						}
						else if (Meta_Key == "MIN_LENGTH")
						{
							fParameters.FirstOrDefault(r => r.RID == Meta_ID).MinLength = Meta_Value.toInt32();
						}


					}
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service LoadFormMetaInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"LoadFormMetaInfo Error: {ex.Message}.");
			}
		}

		public async Task<DataTable> get_uiDt(FormMaster fMaster, List<FormFields> fParameters)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = "";

				//sql = $@"SELECT * FROM Form_UI_Design WHERE form_id = 'FRM_UDUI' ORDER BY line_no";
				sql = $@"SELECT * FROM Form_template WHERE FormID = '{fMaster.FormID}' and status = 1";
				rvDt = getDataTable_Ext(sql, DMC_DB);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service get_uiDt Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"get_uiDt Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}


		public string doValidate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, string ChargeVoucherInfo,
			string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";
			string form_opration_name = Edit_RID.isNullOrEmpty() ? "SAVE" : "UPDATE";


			#region validation
			if (fMaster.Validation_Func_Name.isNullOrEmpty())
			{
				fMaster.AddConsoleLog("This Form Does not has custome validation function.");
				rv = ValidUserInput_console(FormID, fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, form_opration_name, ParamValuesList, CommonVoucherInfo, mSession);
				fMaster.AddConsoleLog($@"User input validation ends with result >> {rv}");
			}
			else
			{
				/* bid 07-03-2022 privious working code Live commented for testing of full dynamic methords calling...
                fMaster.AddConsoleLog("This Form has custome validation function.");

                var assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
                var assembly = Assembly.Load(assemblyName);
                var type = assembly.GetType(fMaster.Logic_Class);
                object instance = Activator.CreateInstance(type);
                MethodInfo method = type.GetMethod(fMaster.Validation_Func_Name);
                rv = (string)method.Invoke(instance, new object[] { FormID, fMaster, fParameters, Edit_RID, mSession });

                fMaster.AddConsoleLog($@"User input validation(custome validation) ends with result >> {rv}");
                */

				/*
				string dllPath = Path.GetFullPath(fMaster.DLL_Path);

				if (System.IO.File.Exists(dllPath))
				{
					Assembly dll = Assembly.LoadFrom(dllPath);
					Type classType = dll.GetType(fMaster.Logic_Class);
					if (classType != null)
					{
						var classInst = Activator.CreateInstance(classType);
						var dMethod = classType.GetMethod(fMaster.Validation_Func_Name);

						if (dMethod != null)
						{
							//public string DoValidate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)


							var a = dMethod.GetParameters();
							object[] param = new object[a.Length];

							param[0] = FormID;
							param[1] = fMaster;
							param[2] = fParameters;
							param[3] = Edit_RID;
							param[4] = mSession;

							var res = dMethod.Invoke(classInst, param);

							rv = res.toString();
							if (rv == "1")
							{
								rv = "OK";
							}
						}
					}
				}

				*/


				rv = ValidUserInput_console(FormID, fMaster, fParameters, Edit_RID, ChargeVoucherInfo, MarginVoucherInfo, form_opration_name, ParamValuesList, CommonVoucherInfo, mSession);

				if (rv == "OK")
				{
					string DBdllPath = fMaster.DLL_Path;
					string className = fMaster.Logic_Class;
					string methodName = fMaster.Validation_Func_Name;

					DMC_All_Class API_res = new DMC_All_Class();
					//string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession
					DMC_All_Class objInput = new DMC_All_Class();
					objInput.FormID = FormID;
					//objInput.Fields = field;
					//objInput.gridCell = gridCell;
					objInput.fMaster = fMaster;
					objInput.Fields_List = fParameters;
					objInput.Edit_RID = Edit_RID;
					//objInput.paramValuesList = paramValuesList;
					//objInput.vCode = vCode;
					//objInput.vMsg = vMsg;
					objInput.mSession = mSession;//doValidate
					objInput.OperationName = "DO_VALIDATE";
					objInput.Logic_Class = className;
					objInput.Function_Name = methodName;
					objInput.DLL_Path = DBdllPath;

					API_res = GetApiResponse_General(objInput, "DoOtherEvent");
					fMaster.vCode = API_res.fMaster.vCode;
					fMaster.vMsg = API_res.fMaster.vMsg;

					rv = API_res.RetrunMessageAfterSAVEOperation;

					if (rv == "1")
					{
						rv = "OK";
					}
				}


			}
			#endregion validation


			return rv;
		}

		public DataTable getOtherFormOperations(FormMaster fMaster, List<FormFields> fParameters)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = $@"SELECT * FROM Form_Meta_Info WHERE Status = 1 and Meta_Key = 'FRM_OTHR_OPERATIONS' AND Meta_ID = '{fMaster.FormID}'";
				rvDt = getDataTable(sql);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getOtherFormOperations Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getOtherFormOperations Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}

		public DataTable setLocalLanguage(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = $@"SELECT * FROM Form_Local_Lang WHERE FormID = '{fMaster.FormID}' AND status = 1";
				rvDt = getDataTable(sql, DMC_DB);
				if (rvDt.hasRow())
				{
					List<Form_Local_Lang> langList = rvDt.ToConvetList<Form_Local_Lang>();

					foreach (Form_Local_Lang f in langList)
					{
						if (f.Meta_Key == "LOCAL_LANG_CAPTION")
						{
							fParameters.FirstOrDefault(r => r.RID == f.RID).FieldCaption = f.lang_value;
						}
					}
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service setLocalLanguage Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"setLocalLanguage Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}

		public DataTable setDefaultLanguage(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = $@"SELECT * FROM Form_Local_Lang WHERE FormID = '{fMaster.FormID}' AND status = 1";
				rvDt = getDataTable(sql, DMC_DB);
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service setDefaultLanguage Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"setDefaultLanguage Error: {ex.Message}.");
				rvDt = new DataTable();
			}

			return rvDt;
		}


		public async Task<DataTable> getEnquiryResult(List<DMC_FindToolbarModalEntity> findParameterList, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, form_enquiry_tbl_reg selectedTableInfo)
		{
			DataTable rvDt = new DataTable();

			try
			{
				string filter_sql = "";
				string sql = "";

				//string whereClause = $@"1=1 and ";
				string whereClause = "";
				string tableName = "";
				DataTable dt = new DataTable();
				int maxRecordNumber = 500;

				sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_id = 'GEN_ENQ_MAX_REC_OUTPUT'";
				string Paravalue = getScalerValue(sql, DMC_DB);
				if (!Paravalue.isNullOrEmpty())
				{
					maxRecordNumber = Paravalue.toInt32();
				}

				List<string> tableList = findParameterList.Select(x => x.tableName).Distinct().ToList();
				bool allColumnsInSelectStatement = true;

				if (findParameterList.Any(r => r.isSelected))
				{
					allColumnsInSelectStatement = false;
				}

				foreach (DMC_FindToolbarModalEntity f in findParameterList)
				{
					if (tableName.isNullOrEmpty())
					{
						tableName = f.tableName;
					}
					else
					{
						string[] tb = tableName.Split(",");
						if (!tb.Contains(f.tableName))
						{
							tableName = $@"{tableName},{f.tableName}";
						}
					}

					if (allColumnsInSelectStatement)
					{
						if (filter_sql.isNullOrEmpty())
						{
							if (fMaster.mSession.appSettings.DatabaseType == "ORACLE")
							{
								filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'", "")}'";
								//filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'","")}'";
							}
							else
							{
								filter_sql = $"select top {maxRecordNumber} {f.tableName}.{f.colName} '{f.HeadText.Replace("'", "")}'";
								//filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'","")}'";
							}
						}
						else
						{
							filter_sql = $"{filter_sql}, {f.tableName}.{f.colName} '{f.HeadText.Replace("'", "")}'";
						}
					}
					else
					{
						if (f.isSelected)
						{
							if (filter_sql.isNullOrEmpty())
							{
								//fetch first 10 row only
								if (fMaster.mSession.appSettings.DatabaseType == "ORACLE")
								{
									filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'", "")}'";
									//filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'","")}'";
								}
								else
								{
									filter_sql = $"select top {maxRecordNumber} {f.tableName}.{f.colName} '{f.HeadText.Replace("'", "")}'";
									//filter_sql = $"select {f.tableName}.{f.colName} '{f.HeadText.Replace("'","")}'";
								}
							}
							else
							{
								filter_sql = $"{filter_sql}, {f.tableName}.{f.colName} '{f.HeadText.Replace("'", "")}'";
							}
						}
					}


					if (!f.InputedValue.isNullOrEmpty())
					{
						string tmpWhereClase = "";
						string operatorSign = "=";
						operatorSign = get_operatorSign(f.LogicalOperator);

						if (f.col_datatype.toUpper().In("INT", "DECIMAL", "NUMERIC", "NUMBER"))
						{
							if (f.InputedValue.isValidNumber())
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} {f.InputedValue}";
							}
							else
							{
								whereClause = "";
								filter_sql = "";
								tableName = "";
								vCode = "0";
								vMsg = $@"Not a valid number for head ({f.HeadText.toTitleCase().Replace("_", " ")})";
								break;
							}
						}
						else if (f.col_datatype.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
						{
							if (f.InputedValue.isValidInputDate())
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '{f.InputedValue}'";
							}
							else
							{
								whereClause = "";
								filter_sql = "";
								tableName = "";
								vCode = "0";
								vMsg = $@"Not a valid date for head ({f.HeadText.toTitleCase().Replace("_", " ")})";
								break;
							}
						}
						else
						{
							if (f.LogicalOperator == "_LIKE")
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '%{f.InputedValue}'";
							}
							else if (f.LogicalOperator == "LIKE_")
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '{f.InputedValue}%'";
							}
							else if (f.LogicalOperator == "_LIKE_")
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '%{f.InputedValue}%'";
							}
							else
							{
								tmpWhereClase = $@"{f.colName} {operatorSign} '{f.InputedValue}'";
							}
						}




						if (whereClause.isNullOrEmpty())
						{
							whereClause = $@"({tmpWhereClase})";
						}
						else
						{
							whereClause = $@"{whereClause} and ({tmpWhereClase})";
						}
					}

				}

				string fullSql = "";

				//string tableCheckSql = $@"SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{tableName.toUpper()}' AND COLUMN_NAME = 'FORM_ID'";
				//DataTable tableCol_Dt = getDataTable_Ext(tableCheckSql, fMaster);
				//if (tableCol_Dt.hasRow())
				//{
				//    fullSql = $@"{filter_sql} from {tableName} where form_id = '{fMaster.mSession.FormId}' and {whereClause}";
				//}
				//else
				//{
				//    fullSql = $@"{filter_sql} from {tableName} where {whereClause}";
				//}

				if (fMaster.mSession.appSettings.DatabaseType == "ORACLE")
				{
					fullSql = $@"{filter_sql} from {tableName} where {whereClause} fetch first {maxRecordNumber} row only";
				}
				else
				{
					fullSql = $@"{filter_sql} from {tableName} where {whereClause}";
				}

				rvDt = getDataTable_Ext(fullSql, selectedTableInfo.db_name);

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getEnquiryResult Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getEnquiryResult Error: {ex.Message}.");
				vCode = "-1";
				vMsg = ex.Message;
				rvDt = new DataTable();
				throw ex;
			}

			rvDt.TableName = "rvTable";
			return rvDt;
		}

		public async Task<DataTable> getTableColumnsForEnquiry(form_enquiry_tbl_reg selectedTableInfo, FormMaster fMaster)
		{
			DataTable rvDt = new DataTable();
			string sql = "";
			try
			{
				if (fMaster.mSession.appSettings.DatabaseType == "SQL")
				{
					//sql = $@"SELECT a.table_name,a.column_name,a.data_type , b.FIELDCAPTION
					//            FROM {selectedTableInfo.db_name.toUpper()}.dbo.ALL_TAB_COLUMNS a
					//            right outer join formfields b on a.COLUMN_NAME = b.TBL_COL_NAME AND a.TABLE_NAME = b.TBL_NAME
					//            where a.OWNER = '{selectedTableInfo.db_name.toUpper()}' and a.TABLE_NAME = '{selectedTableInfo.db_object_name.toUpper()}';";


					sql = $@"SELECT a.table_name,a.column_name,a.data_type,
(SELECT TOP 1 FieldCaption FROM formfields WHERE a.TABLE_NAME = a.TABLE_NAME AND tbl_col_name = a.COLUMN_NAME) FIELDCAPTION
        FROM {selectedTableInfo.db_name.toUpper()}.dbo.ALL_TAB_COLUMNS a
        where a.OWNER = '{selectedTableInfo.db_name.toUpper()}' and a.TABLE_NAME = '{selectedTableInfo.db_object_name.toUpper()}'";
				}
				else
				{
					sql = $@"SELECT a.table_name,a.column_name,a.data_type,
(SELECT FieldCaption FROM formfields WHERE TBL_NAME = a.TABLE_NAME AND tbl_col_name = a.COLUMN_NAME fetch first row only) FIELDCAPTION
        FROM ALL_TAB_COLUMNS a
        where a.OWNER = '{selectedTableInfo.db_name.toUpper()}' and a.TABLE_NAME = '{selectedTableInfo.db_object_name.toUpper()}';";
				}


				rvDt = getDataTable(sql, DMC_DB);


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB(sql, ex.Message, $"DMC Service getTableColumnsForEnquiry Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getTableColumnsForEnquiry Error: {ex.Message}.");
				rvDt = new DataTable();
			}


			rvDt.TableName = "rvTable";
			return rvDt;

		}



		#region showGrid with Input

		public async Task DoLossFocus_showGridWithInput(DMC_GridUI_Entity gridCell, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList)
		{
			try
			{
				/*
				AssemblyName assemblyName = new AssemblyName();

				if (File.Exists(fMaster.DLL_Path))
				{
					assemblyName = AssemblyLoadContext.GetAssemblyName(fMaster.DLL_Path);
				}
				else
				{
					Assembly currentAssem = Assembly.GetExecutingAssembly();
					string currntPath = currentAssem.Location;
					string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
					var path = Path.Combine(dllPath, fMaster.DLL_Path);
					assemblyName = AssemblyLoadContext.GetAssemblyName(path);
				}

				var assembly = Assembly.Load(assemblyName);
				var type = assembly.GetType(fMaster.Logic_Class);
				object instance = Activator.CreateInstance(type);
				MethodInfo method = type.GetMethod($@"{fMaster.Lost_Focus_Func_Name}_GRID");
				//string value, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList
				string rv = (string)method.Invoke(instance, new object[] { gridCell, fParameters, fMaster, paramValuesList });

				*/


				string DBdllPath = fMaster.DLL_Path;
				string className = fMaster.Logic_Class;
				string methodName = $@"{fMaster.Lost_Focus_Func_Name}_GRID";

				DMC_All_Class API_res = new DMC_All_Class();
				//field, fMaster, fParameters, paramValuesList
				DMC_All_Class objInput = new DMC_All_Class();
				//objInput.Fields = field;
				objInput.gridCell = gridCell;
				objInput.fMaster = fMaster;
				objInput.Fields_List = fParameters;
				objInput.paramValuesList = paramValuesList;
				//objInput.vCode = vCode;
				//objInput.vMsg = vMsg;
				//objInput.mSession = mSession;//DoLossFocus_Grid
				objInput.OperationName = "DO_LOSS_FOCUS_GRID_WITH_INPUT";
				objInput.Logic_Class = className;
				objInput.Function_Name = methodName;
				objInput.DLL_Path = DBdllPath;

				API_res = GetApiResponse_General(objInput, "DoOtherEvent");

				API_res.gridCell.CopyPropertiesTo(gridCell);
				foreach (FormFields f in fParameters)
				{
					FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

					fParametersSource.CopyPropertiesTo(f);
				}
				API_res.fMaster.CopyPropertiesTo(fMaster);

				paramValuesList.Clear();
				foreach (FieldValues f in API_res.paramValuesList)
				{
					paramValuesList.Add(f);
				}

				string rv = API_res.RetrunMessageAfterSAVEOperation;


				fMaster.AddConsoleLog($@"Ending Custome Save Operation with result as >> {rv}");

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service DoLossFocus_showGridWithInput Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"DoLossFocus_showGridWithInput Error: {ex.Message}.");
			}


		}



		#endregion

		public string doButtonClick(DMC_Button_Entity btn, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, List<FieldValues> ParamValuesList, MySession mSession)
		{
			string rv = "";


			try
			{
				DMC_All_Class objInput = new DMC_All_Class();
				objInput.fMaster = fMaster;
				objInput.Fields_List = fParameters;
				objInput.Edit_RID = Edit_RID;
				objInput.paramValuesList = ParamValuesList;
				objInput.mSession = mSession;
				objInput.OperationName = "UD_UI_BTN_CLICK";
				objInput.btn = btn;


				DMC_All_Class apiResponseObj = GetApiResponse_SAVE(objInput);

				//fMaster = apiResponseObj.fMaster;
				//fParameters = apiResponseObj.Fields_List;
				//Edit_RID = apiResponseObj.Edit_RID;
				//ParamValuesList = apiResponseObj.paramValuesList;
				//mSession = apiResponseObj.mSession;
				//btn = apiResponseObj.btn;



				/*
                foreach (FormFields f in fParameters)
                {
                    f.FieldValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldValue;
                    f.FieldDateValue = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldDateValue;
                    f.enableYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).enableYN;
                    f.VisibleYN = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).VisibleYN;
                    f.FieldValue_Lable = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID).FieldValue_Lable;
                }

                fMaster.lc_type_code = apiResponseObj.fMaster.lc_type_code;
                fMaster.charge_voucher_opType = apiResponseObj.fMaster.charge_voucher_opType;
                fMaster.margin_voucher_opType = apiResponseObj.fMaster.margin_voucher_opType;
                fMaster.Save_Btn_VisibleYN = apiResponseObj.fMaster.Save_Btn_VisibleYN;
                fMaster.Update_Btn_VisibleYN = apiResponseObj.fMaster.Update_Btn_VisibleYN;
                fMaster.Delete_Btn_VisibleYN = apiResponseObj.fMaster.Delete_Btn_VisibleYN;
                fMaster.FormViewBag = apiResponseObj.fMaster.FormViewBag;
                fMaster.ShowGridInfo = apiResponseObj.fMaster.ShowGridInfo;

                */





				foreach (FormFields f in fParameters)
				{
					FormFields fParametersSource = apiResponseObj.Fields_List.FirstOrDefault(r => r.RID == f.RID);

					fParametersSource.CopyPropertiesTo(f);

				}
				apiResponseObj.fMaster.CopyPropertiesTo(fMaster);








				rv = apiResponseObj.RetrunMessageAfterSAVEOperation;
				if (!rv.isNullOrEmpty())
				{
					string[] rvs = rv.Split('~');

					fMaster.vCode = rvs[0];
					fMaster.vMsg = rvs.Length > 1 ? rvs[1] : rvs[0];
				}

				fMaster.AddConsoleLog($@"Ending Custome Save Operation with result as >> {rv}");

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service doButtonClick Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"doButtonClick Error: {ex.Message}.");
				fMaster.vCode = "-1";
				fMaster.vMsg = ex.Message;
			}



			return rv;
		}

		//     public async Task<DataTable> get_UNAUTH_ROW_CLICK_SubJob(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string AuthorizeKey, MySession mSession)
		//     {
		//         DataTable rvDt = new DataTable();
		//         try
		//         {
		//	string sql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'UNAUTH_ROW_CLICK'";
		//             rvDt = sql.getDataTable(DMC_DB);
		//}
		//         catch (Exception ex)
		//         {
		//             QueryExecution.InsertError2DB("", ex.Message, "DMC Service getAuthPreviewInfo Method");
		//             fMaster.AddConsoleLog($@"getAuthPreviewInfo Error: {ex.Message}.");
		//             rvDt = new DataTable();
		//         }

		//         return rvDt;
		//     }

		//     public DataTable getAuthInfo(FormMaster fMaster, List<FormFields> fParameters, List<Form_Operation> fOperation, string authorizeKey, MySession mSession, DMC_AuthInfo_Entity dAuth, DataTable AuthInfoSubJobDt)
		//     {
		//DataTable rvDt = new DataTable();
		//try
		//{
		//             string DBdllPath = AuthInfoSubJobDt.Rows[0]["DLL_Path"].toString();
		//             string className = AuthInfoSubJobDt.Rows[0]["Logic_Class"].toString();
		//             string methodName = AuthInfoSubJobDt.Rows[0]["Function_Name"].toString();

		//             DMC_All_Class API_res = new DMC_All_Class();
		//             //field, fMaster, fParameters, paramValuesList
		//             DMC_All_Class objInput = new DMC_All_Class();
		//             //objInput.Fields = field;
		//             //objInput.gridCell = gridCell;
		//             objInput.fMaster = fMaster;
		//             objInput.Fields_List = fParameters;
		//             //objInput.paramValuesList = paramValuesList;
		//             //objInput.vCode = vCode;
		//             //objInput.vMsg = vMsg;
		//             //objInput.mSession = mSession;//DoLossFocus_Grid
		//             objInput.OperationName = "GET_AUTH_DETAIL_INFO";
		//             objInput.Logic_Class = className;
		//             objInput.Function_Name = methodName;
		//             objInput.DLL_Path = DBdllPath;

		//             objInput.AuthorizeKey = authorizeKey;
		//             objInput.unAuthDt = dAuth.unAuthDt;

		//             API_res = GetApiResponse_General(objInput, "DoOtherEvent");

		//             //API_res.gridCell.CopyPropertiesTo(gridCell);
		//             foreach (FormFields f in fParameters)
		//             {
		//                 FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

		//                 fParametersSource.CopyPropertiesTo(f);
		//             }
		//             API_res.fMaster.CopyPropertiesTo(fMaster);

		//             //paramValuesList.Clear();
		//             //foreach (FieldValues f in API_res.paramValuesList)
		//             //{
		//             //    paramValuesList.Add(fMaster);
		//             //}

		//             string rv = API_res.RetrunMessageAfterSAVEOperation;

		//             API_res.rvDt.CopyPropertiesTo(rvDt);

		//         }
		//         catch (Exception ex)
		//{
		//	rvDt = new DataTable();

		//         }




		//         return rvDt;
		//     }


		public string doOtherOperation(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
		{
			string rv = "";
			DMC_All_Class API_res = new DMC_All_Class();

			fMaster.DownloadAsTextYN = "N";
			fMaster.TXT_STR = "";

			try
			{
				string sql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = '{fMaster.selectedOtherOperationType}'";
				DataTable dt = getDataTable(sql, DMC_DB);

				if (dt.hasRow())
				{
					string logic_type = dt.Rows[0]["logic_type"].toString();


					if (logic_type == "SQL")
					{
						string sp_name = dt.Rows[0]["sp_name"].toString();
						if (!sp_name.isNullOrEmpty())
						{
							sql = $@"exec {sp_name} '{fMaster.Edit_RID}'";
							DataTable MT_dt = sql.getDataTable();

							if (MT_dt.hasRow())
							{
								fMaster.vCode = MT_dt.Rows[0]["vCode"].toString();
								fMaster.vMsg = MT_dt.Rows[0]["vMsg"].toString();

								if (fMaster.vCode == "1")
								{
									if (fMaster.selectedOtherOperationType.In("DO_SWIFT_MT"))
									{
										string FullMsg = MT_dt.Rows[0]["FullMsg"].toString();
										rv = FullMsg;
										fMaster.DownloadAsTextYN = "Y";
										fMaster.TXT_STR = rv;
									}
									else
									{
										rv = $"{fMaster.vCode}:{fMaster.vMsg}";
									}
								}
								else
								{
									if (fMaster.vCode.isNullOrEmpty())
									{
										rv = "";
									}
									else
									{
										rv = $"{fMaster.vCode}:{fMaster.vMsg}";
									}
								}
							}
							else
							{
								rv = "Main Job does not return anything";
								fMaster.vCode = "0";
								fMaster.vMsg = rv;
							}
						}
						else
						{
							rv = "SP Name is empty !!";
							fMaster.vCode = "0";
							fMaster.vMsg = rv;

						}
					}
					else
					{
						string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
						string className = dt.Rows[0]["Logic_Class"].toString();
						string methodName = dt.Rows[0]["Function_Name"].toString();

						DMC_All_Class objInput = new DMC_All_Class();
						objInput.fMaster = fMaster;
						objInput.Fields_List = fParameters;
						objInput.paramValuesList = ParamValuesList;
						objInput.vCode = vCode;
						objInput.vMsg = vMsg;
						objInput.mSession = mSession;
						objInput.OperationName = "FORM_TOOLBAR_OTHER_OPERATION";

						objInput.Logic_Class = className;
						objInput.Function_Name = methodName;
						objInput.DLL_Path = DBdllPath;

						API_res = GetApiResponse_General(objInput, "DoOtherEvent");

						foreach (FormFields f in fParameters)
						{
							FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);
							fParametersSource.CopyPropertiesTo(f);
						}
						API_res.fMaster.CopyPropertiesTo(fMaster);

						ParamValuesList.Clear();
						foreach (FieldValues f in API_res.paramValuesList)
						{
							ParamValuesList.Add(f);
						}


						if (fMaster.vCode.isNullOrEmpty())
						{
							rv = "";
						}
						else
						{
							rv = $"{fMaster.vCode}:{fMaster.vMsg}";
						}
					}

				}
				else
				{
					fMaster.vCode = "2";
					fMaster.vMsg = "No registered operation found !!";

					rv = "No registered operation found !!";
				}
			}
			catch (Exception ex)
			{
				fMaster.vCode = "-1";
				fMaster.vMsg = ex.Message;

				fMaster.DownloadAsTextYN = "N";
				fMaster.TXT_STR = "";

			}


			return rv;

		}


		public async Task LoadFormExtraJobs(FormMaster fMaster, List<FormFields> fParameters)
		{
			try
			{
				string sql = "";
				DataTable dt = new DataTable();

				//For local value
				sql = $@"SELECT * FROM FX_Form_LocalValues WHERE formid = '{fMaster.FormID}'";
				dt = getDataTable_Ext(sql, DMC_DB);


				//string APPID = "APPID".getSettingsValue();
				//bool ax = APPID.doCache_FX_Form_LocalValues();
				//bool bx = APPID.doCache_FX_Form_Operation_Jobs();
				//bool cx = APPID.doCache_Form_Operation_Sub_Job();
				//bool dx = APPID.doCache_Form_Modify_Info();

				//dt = fMaster.FormID.getFX_Form_LocalValues_dt();

				if (dt.hasRow())
				{
					fMaster.hasLocalValue_YN = "Y";
				}
				else
				{
					fMaster.hasLocalValue_YN = "N";
				}

				// for local jobs
				sql = $@"SELECT * FROM FX_Form_Operation_Jobs WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'DOFIND'";
				dt = getDataTable_Ext(sql, DMC_DB);


				//dt = fMaster.FormID.getFX_Form_Operation_Jobs_dt("DOFIND");

				if (dt.hasRow())
				{
					fMaster.hasDoFind_LocalJobs_YN = "Y";
				}
				else
				{
					fMaster.hasDoFind_LocalJobs_YN = "N";
				}


				//dt = fMaster.FormID.getForm_Operation_Sub_Job_dt("DOFIND");

				//for sub jobs
				sql = $@"SELECT * FROM Form_Operation_sub_job 
				                 WHERE FormID = '{fMaster.FormID}' 
				                 AND FormOperation = 'DOFIND'
				                 AND sort_order > 0";

				dt = getDataTable_Ext(sql, DMC_DB);




				if (dt.hasRow())
				{
					fMaster.hasDoFind_SubJobs_YN = "Y";
				}
				else
				{
					fMaster.hasDoFind_SubJobs_YN = "N";
				}


				//for Modify fields
				sql = $@"SELECT * FROM Form_Modify_Info WHERE FormID = '{fMaster.FormID}'";
				dt = getDataTable_Ext(sql, DMC_DB);

				//dt = fMaster.FormID.getForm_Modify_Info_dt();

				if (dt.hasRow())
				{
					fMaster.hasModifyField_YN = "Y";
				}
				else
				{
					fMaster.hasModifyField_YN = "N";
				}



				#region Showing Grid

				try
				{
					string tabName = "";
					if (fMaster.TabList != null && fMaster.TabList.Count > 0)
					{
						tabName = fMaster.TabList.FirstOrDefault().TabName;
					}

					if (!tabName.isNullOrEmpty())
					{
						string gridSpName = $@"dwsp_OnLoadShowGrid_{fMaster.FormID}";
						string GridCheckSql = $@"SELECT * FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{gridSpName.toUpper()}'";
						fMaster.AddConsoleLog("executing Query as");
						fMaster.AddConsoleLog(GridCheckSql.DoEncrypt_Log());
						DataTable GridSP_dt = getDataTable_Ext(GridCheckSql, fMaster);
						fMaster.AddConsoleLog("Query execute Successfully");
						if (GridSP_dt.hasRow())
						{
							try
							{
								sql = $@"exec {gridSpName} '{fMaster.QueryString}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}','{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

								fMaster.AddConsoleLog("executing Query as");
								fMaster.AddConsoleLog(GridCheckSql.DoEncrypt_Log());
								dt = getDataTable_Ext(sql, fMaster);
								fMaster.AddConsoleLog("Query execute Successfully");


								var a = fMaster.ShowGridInfo.FirstOrDefault(r => r.TabName == tabName);
								fMaster.ShowGridInfo.Remove(a);

								InFormGrid gridInfo = new InFormGrid();
								gridInfo.TabName = tabName;
								gridInfo.GridDataSource = dt;

								fMaster.ShowGridInfo.Add(gridInfo);
							}
							catch (Exception ex)
							{
								fMaster.AddConsoleLog($@"ShowGridOnFormLoad Event > Error while executing Query for Grid of FormID ({fMaster.FormID})");
								fMaster.AddConsoleLog($@"Error as >> {ex.Message}");
								QueryExecution.InsertError2DB("", ex.Message, $"DMC Service ShowGridOnFormLoad Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
							}
						}
					}




				}
				catch (Exception ex)
				{
					QueryExecution.InsertError2DB("", ex.Message, $"DMC Service ExecuteUserDefineLoadEvent Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
					fMaster.AddConsoleLog($@"ExecuteUserDefineLoadEvent Error: {ex.Message}.");
				}

				#endregion Showing Grid

				#region Showing ListBox

				if (fMaster.ListBox_showYN == "Y")
				{
					try
					{
						string ListboxSpName = $@"dwsp_OnLoadListBox_{fMaster.FormID}";
						string ListboxCheckSql = $@"SELECT * FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{ListboxSpName.toUpper()}'";
						fMaster.AddConsoleLog("executing Query as");
						fMaster.AddConsoleLog(ListboxCheckSql.DoEncrypt_Log());
						DataTable ListboxSP_dt = getDataTable_Ext(ListboxCheckSql, fMaster);
						fMaster.AddConsoleLog("Query execute Successfully");
						if (ListboxSP_dt.hasRow())
						{
							try
							{
								sql = $@"exec {ListboxSpName} '{fMaster.QueryString}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}','{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

								fMaster.AddConsoleLog("executing Query as");
								fMaster.AddConsoleLog(ListboxCheckSql.DoEncrypt_Log());
								dt = getDataTable_Ext(sql, fMaster);
								fMaster.AddConsoleLog("Query execute Successfully");

								fMaster.ListBoxDataSource = dt;
								fMaster.doListBoxDataBind();
							}
							catch (Exception ex)
							{
								fMaster.AddConsoleLog($@"ShowListboxOnFormLoad Event > Error while executing Query for Listbox of FormID ({fMaster.FormID})");
								fMaster.AddConsoleLog($@"Error as >> {ex.Message}");
								QueryExecution.InsertError2DB("", ex.Message, $"DMC Service ShowListboxOnFormLoad Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
							}
						}
					}
					catch (Exception ex)
					{
						QueryExecution.InsertError2DB("", ex.Message, $"DMC Service ExecuteUserDefineLoadEvent Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
						fMaster.AddConsoleLog($@"ExecuteUserDefineLoadEvent Error: {ex.Message}.");
					}

				}

				#endregion

				#region Setting flag for Local customized field

				sql = $@"SELECT * FROM FX_FormFields WHERE FormID = '{fMaster.FormID}'";
				dt = getDataTable_Ext(sql, DMC_DB);

				if (dt.hasRow())
				{
					foreach (DataRow dr in dt.Rows)
					{
						string rid = dr["RID"].toString();
						var a = fParameters.FirstOrDefault(r => r.RID == rid);
						if (a != null)
						{
							a.Local_Customize_YN = "Y";
						}
					}
				}

				#endregion


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service LoadFormMetaInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"LoadFormMetaInfo Error: {ex.Message}.");
			}
		}

		public async Task after_doDelete(string FormID, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList, string Edit_RID, MySession mSession)
		{
			try
			{
				string sql = "";
				DataTable rvDt = new DataTable();

				sql = $@"SELECT * FROM Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = 'AFTER_DELETE'";
				DataTable dtOp = sql.getDataTable(DMC_DB);

				if (dtOp.hasRow())
				{
					var logic_type = dtOp.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting after_doDelete.");

					if (logic_type == "CLASS")
					{
						//logic_type == "CLASS"

						string DBdllPath = dtOp.Rows[0]["DLL_Path"].toString();
						string className = dtOp.Rows[0]["Logic_Class"].toString();
						string methodName = dtOp.Rows[0]["Function_Name"].toString();

						AssemblyName assemblyName = new AssemblyName();
						if (File.Exists(DBdllPath))
						{
							assemblyName = AssemblyLoadContext.GetAssemblyName(DBdllPath);
						}
						else
						{
							Assembly currentAssem = Assembly.GetExecutingAssembly();
							string currntPath = currentAssem.Location;
							string dllPath = currntPath.Replace("TF_Common_Logics.dll", "");
							var path = Path.Combine(dllPath, DBdllPath);
							assemblyName = AssemblyLoadContext.GetAssemblyName(path);
						}


						var assembly = Assembly.Load(assemblyName);
						var type = assembly.GetType(className);
						object instance = Activator.CreateInstance(type);
						MethodInfo method = type.GetMethod(methodName);

						//FormMaster fMaster, List<FormFields> fParameters, string Ref_RID, MySession mSession
						rvDt = (DataTable)method.Invoke(instance, new object[] { fMaster, fParameters, Edit_RID, mSession });


					}//end class logic
					else
					{
						//logic_type == "SQL"

						string spName = dtOp.Rows[0]["sp_name"].toString();
						string values = getSPValues(fMaster, fParameters, spName, "", "", "", mSession, "");
						sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);
					}
				}
				else
				{

				}
			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service after_doDelete Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"after_doDelete Error: {ex.Message}.");
			}
		}

		public async Task<DataTable> doCommonCommandOperation(string CommandName, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, List<Form_Operation> fOperation, string refNo, MySession mSession)
		{
			DataTable rvDt = new DataTable();

			try
			{

				string sql = "";

				sql = $@"exec dwsp_get_Routine_Info '{fMaster.FormID}','{fMaster.lc_type_code}','{fMaster.Module}','EXEC_OTHER_COMMAND',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";
				DataTable dt = getDataTable_Ext(sql, fMaster);
				if (dt.hasRow())
				{
					var logic_type = dt.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting doCommonCommandOperation Operation.");

					if (logic_type == "CLASS")
					{
						string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
						string className = dt.Rows[0]["Logic_Class"].toString();
						string methodName = dt.Rows[0]["Function_Name"].toString();


						DMC_All_Class API_res = new DMC_All_Class();
						//field, fMaster, fParameters, paramValuesList
						DMC_All_Class objInput = new DMC_All_Class();
						//objInput.Fields = field;
						//objInput.gridCell = gridCell;
						objInput.fMaster = fMaster;
						objInput.Fields_List = fParameters;
						objInput.paramValuesList = paramValuesList;
						objInput.fOperation = fOperation;
						objInput.AuthorizeKey = refNo;
						//objInput.vCode = vCode;
						//objInput.vMsg = vMsg;
						//objInput.mSession = mSession;//doCommonCommandOperation
						objInput.OperationName = "EXEC_OTHER_COMMAND";
						objInput.Logic_Class = className;
						objInput.Function_Name = methodName;
						objInput.DLL_Path = DBdllPath;
						objInput.CommandName = CommandName;


						API_res = GetApiResponse_General(objInput, "DoOtherEvent");

						//API_res.gridCell.CopyPropertiesTo(gridCell);
						foreach (FormFields f in fParameters)
						{
							FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

							fParametersSource.CopyPropertiesTo(f);
						}
						API_res.fMaster.CopyPropertiesTo(fMaster);

						paramValuesList.Clear();
						foreach (FieldValues f in API_res.paramValuesList)
						{
							paramValuesList.Add(f);
						}

						string rv = API_res.RetrunMessageAfterSAVEOperation;

						string[] rv_array = rv.Split("~");

						if (rv_array.Length > 1)
						{
							rvDt = new DataTable();
							rvDt.Columns.Add("vCode");
							rvDt.Columns.Add("vMsg");
							DataRow dr = rvDt.NewRow();
							dr["vCode"] = rv_array[0];
							dr["vMsg"] = rv_array[1];
							rvDt.Rows.Add(dr);
						}
						else
						{
							rvDt = new DataTable();
							rvDt.Columns.Add("vCode");
							rvDt.Columns.Add("vMsg");
							DataRow dr = rvDt.NewRow();
							dr["vCode"] = "0";
							dr["vMsg"] = rv_array[0];
							rvDt.Rows.Add(dr);
						}


						fMaster.AddConsoleLog($@"Ending doCommonCommandOperation Operation with result as >> {rv}");



					}
					else
					{
						//logic_type == "SQL"
						string spName = dt.Rows[0]["sp_name"].toString();

						//string values = getSPValues(fMaster, fParameters, spName, AuthorizeKey, "", "", mSession, "");
						string values = getSPValues(fMaster, fParameters, spName, refNo.Replace(",", "^"), "", "", mSession, "");
						sql = string.Format(@"exec {0} {1}", spName, values);

						rvDt = getDataTable_Ext(sql, fMaster);

					}
				}
				else
				{
					// Routine info not found

				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, "DMC Service doCommonCommandOperation Method");
				fMaster.AddConsoleLog($@"doCommonCommandOperation Error: {ex.Message}.");

				rvDt = new DataTable();
				rvDt.Columns.Add("vCode");
				rvDt.Columns.Add("vMsg");
				DataRow dr = rvDt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;
				rvDt.Rows.Add(dr);
			}
			rvDt.TableName = "rvTable";
			return rvDt;
		}

		public string ListBox_Item_Clicked(FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, List<FieldValues> ParamValuesList, MySession mSession)
		{
			string rv = "";


			try
			{
				string sql = "";

				sql = $@"exec dwsp_get_Routine_Info '{fMaster.FormID}','{fMaster.lc_type_code}','{fMaster.Module}','LISTBOX_SELECT_ITEM',{mSession.CurrentUser.user_code},'{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";
				DataTable dt = getDataTable_Ext(sql, fMaster);
				if (dt.hasRow())
				{
					var logic_type = dt.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting ListBox_Item_Clicked Operation.");

					if (logic_type == "CLASS")
					{
						string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
						string className = dt.Rows[0]["Logic_Class"].toString();
						string methodName = dt.Rows[0]["Function_Name"].toString();


						DMC_All_Class API_res = new DMC_All_Class();
						DMC_All_Class objInput = new DMC_All_Class();
						objInput.fMaster = fMaster;
						objInput.Fields_List = fParameters;
						objInput.paramValuesList = ParamValuesList;
						objInput.Edit_RID = Edit_RID;
						objInput.OperationName = "LISTBOX_SELECT_ITEM";
						objInput.Logic_Class = className;
						objInput.Function_Name = methodName;
						objInput.DLL_Path = DBdllPath;


						API_res = GetApiResponse_General(objInput, "DoOtherEvent");

						foreach (FormFields f in fParameters)
						{
							FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

							fParametersSource.CopyPropertiesTo(f);
						}
						API_res.fMaster.CopyPropertiesTo(fMaster);

						ParamValuesList.Clear();
						foreach (FieldValues f in API_res.paramValuesList)
						{
							ParamValuesList.Add(f);
						}

						rv = API_res.RetrunMessageAfterSAVEOperation;



						fMaster.AddConsoleLog($@"Ending ListBox_Item_Clicked Operation with result as >> {rv}");



					}
					else
					{
						rv = "SQL Logic is not supported.";
					}
				}
				else
				{
					// Routine info not found
					rv = "No Logic found for this event.";
				}



				if (!rv.isNullOrEmpty())
				{
					string[] rvs = rv.Split('~');

					fMaster.vCode = rvs[0];
					fMaster.vMsg = rvs.Length > 1 ? rvs[1] : rvs[0];
				}



				fMaster.AddConsoleLog($@"Ending ListBox_Item_Clicked Operation with result as >> {rv}");

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service ListBox_Item_Clicked Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"ListBox_Item_Clicked Error: {ex.Message}.");
				fMaster.vCode = "-1";
				fMaster.vMsg = ex.Message;
			}



			return rv;
		}

		public DataTable GetAuditLog(FormMaster fMaster, List<FormFields> fParameters, string edit_RID, List<FieldValues> paramValuesList, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = "";

				if (mSession.appSettings.DatabaseType.toUpper() == "ORACLE")
				{
					sql = $@"SELECT * FROM {LOG_DB}.fb_audit_log WHERE form_id = '{fMaster.FormID}' AND account_no = '{edit_RID}'";
				}
				else
				{
					sql = $@"SELECT * FROM {LOG_DB}.dbo.fb_audit_log WHERE form_id = '{fMaster.FormID}' AND account_no = '{edit_RID}'";
				}

				rvDt = sql.getDataTable(APP_DB);

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service GetAuditLog Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"GetAuditLog Error: {ex.Message}.");

				rvDt = new DataTable();
			}

			rvDt.TableName = "AuditDt";
			return rvDt;
		}
		public DataTable getIconInfoFromDB(FormMaster fMaster, List<FormFields> fParameters, string edit_RID, List<FieldValues> paramValuesList, MySession mSession)
		{
			DataTable rvDt = new DataTable();
			try
			{
				string sql = "";

				if (mSession.appSettings.DatabaseType.toUpper() == "ORACLE")
				{
					sql = $@"SELECT * FROM {DMC_DB}.Form_Meta_Info WHERE Meta_Group = '{fMaster.FormID}' AND Status = 1";
				}
				else
				{
					sql = $@"SELECT * FROM {DMC_DB}.dbo.Form_Meta_Info WHERE Meta_Group = '{fMaster.FormID}' AND Status = 1";
				}

				rvDt = sql.getDataTable(APP_DB);

			}
			catch (Exception ex)
			{
				rvDt = new DataTable();
			}

			rvDt.TableName = "IconDT";
			return rvDt;
		}

		public ShowConfirmationDialogModal_Entity getUserDefineComponentInfo(string FromOperationName, FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo,
			string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			ShowConfirmationDialogModal_Entity modalAttributes = new ShowConfirmationDialogModal_Entity();
			try
			{
				string spName = "";
				string queryValue = "";
				string sql = "";

				if (FromOperationName.isNullOrEmpty())
				{
					return new ShowConfirmationDialogModal_Entity();
				}


				string[] FromOperationName_array = FromOperationName.Split("~");
				string MainOperationName = FromOperationName_array[0];
				string rid = "";
				if (FromOperationName_array.Length > 1)
				{
					rid = FromOperationName_array[1];
				}
				if (rid.isNullOrEmpty())
				{
					sql = $@"select * from Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = '{MainOperationName}' AND (RID is null or RID = '{rid}')";
				}
				else
				{
					sql = $@"select * from Form_Operation_Sub_Job WHERE FormID = '{fMaster.FormID}' AND FormOperation = '{MainOperationName}' AND RID = '{rid}'";
				}
				DataTable dt = sql.getDataTable(DMC_DB);
				if (dt.hasRow())
				{
					string logic_type = dt.Rows[0]["logic_type"].toString();

					if (logic_type == "SQL")
					{
						spName = dt.Rows[0]["sp_name"].toString();

						if (spName.isNullOrEmpty())
						{
							return new ShowConfirmationDialogModal_Entity();
						}
						else
						{
							queryValue = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, "");
							if (queryValue.isNullOrEmpty())
							{
								return new ShowConfirmationDialogModal_Entity();
							}

							sql = $@"exec {spName} {queryValue}";

							DataTable ComponentInfoDT = sql.getDataTable(APP_DB);


							if (dt.hasRow())
							{
								foreach (DataColumn dc in ComponentInfoDT.Columns)
								{
									if (dc.ColumnName.toUpper() == "DMC_QUESTION")
									{
										modalAttributes.DMC_QUESTION = ComponentInfoDT.Rows[0]["DMC_QUESTION"].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_MODAL_TITLE")
									{
										modalAttributes.DMC_MODAL_TITLE = ComponentInfoDT.Rows[0]["DMC_MODAL_TITLE"].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_COMPONENT_NAME")
									{
										modalAttributes.DMC_COMPONENT_NAME = ComponentInfoDT.Rows[0]["DMC_COMPONENT_NAME"].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_YES_BTN_YN")
									{
										modalAttributes.Show_Yes_Btn_YN = ComponentInfoDT.Rows[0]["DMC_YES_BTN_YN"].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_YES_BTN_CAPTION")
									{
										modalAttributes.Show_Yes_Btn_Caption = ComponentInfoDT.Rows[0]["DMC_YES_BTN_CAPTION"].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_NO_BTN_YN")
									{
										modalAttributes.Show_No_Btn_YN = ComponentInfoDT.Rows[0]["DMC_NO_BTN_YN"].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_NO_BTN_CAPTION")
									{
										modalAttributes.Show_No_Btn_Caption = ComponentInfoDT.Rows[0]["DMC_NO_BTN_CAPTION"].toString();
									}
									else
									{
										//for adding additional parameters
										modalAttributes.addParam(dc.ColumnName.toUpper(), ComponentInfoDT.Rows[0][dc.ColumnName].toString());
									}
								}

							}

						}
					}
					else if (logic_type == "CLASS")
					{
						//do nothing. need to implement later
					}
				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getUserDefineComponentInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getUserDefineComponentInfo Error: {ex.Message}.");
				modalAttributes = new ShowConfirmationDialogModal_Entity();
			}

			return modalAttributes;
		}

		public ShowConfirmationDialogModal_Entity SaveAsDraft_Component(string FromOperationName, FormMaster fMaster, List<FormFields> fParameters, string ChargeVoucherInfo,
			string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			ShowConfirmationDialogModal_Entity rv = new ShowConfirmationDialogModal_Entity();
			try
			{
				string sql = $@"SELECT * FROM FX_Common_parameter WHERE para_id = 'SAVE_AS_DRAFT_COMPONENT_NAME'";

				DataTable dt = sql.getDataTable(DMC_DB);

				if (dt.hasRow())
				{
					rv.DMC_QUESTION = "";
					rv.DMC_MODAL_TITLE = "";
					rv.DMC_COMPONENT_NAME = dt.Rows[0]["para_value"].toString();
					rv.Show_Yes_Btn_YN = "N";
					rv.Show_No_Btn_YN = "N";
					rv.addParam("TEST_PARAM", "BID TEST_PARAM Value");
				}
				else
				{
					rv = new ShowConfirmationDialogModal_Entity();
				}

			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, $"DMC Service getConfirmationInfo Method FormID >> {fMaster.FormID} and UserCode >> {fMaster.mSession.CurrentUser.user_code}");
				fMaster.AddConsoleLog($@"getConfirmationInfo Error: {ex.Message}.");
				rv = new ShowConfirmationDialogModal_Entity();
			}

			return rv;
		}

		public async Task<DataTable> showGridButton_Click(string buttonCaption, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, DMC_GridUI_Entity gridCell, string refNo)
		{
			DataTable rvDt = new DataTable();

			try
			{

				string sql = "";

				sql = $@"exec dwsp_get_Routine_Info '{fMaster.FormID}','{fMaster.lc_type_code}','{fMaster.Module}','GRID_BTN_CLICK',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}','{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}'";
				DataTable dt = getDataTable_Ext(sql, fMaster);
				if (dt.hasRow())
				{
					var logic_type = dt.Rows[0]["logic_type"].toString();

					fMaster.AddConsoleLog($@"Starting doCommonCommandOperation Operation.");

					if (logic_type == "CLASS")
					{
						string DBdllPath = dt.Rows[0]["DLL_Path"].toString();
						string className = dt.Rows[0]["Logic_Class"].toString();
						string methodName = dt.Rows[0]["Function_Name"].toString();


						DMC_All_Class API_res = new DMC_All_Class();
						DMC_All_Class objInput = new DMC_All_Class();
						objInput.fMaster = fMaster;
						objInput.Fields_List = fParameters;
						objInput.paramValuesList = paramValuesList;
						objInput.AuthorizeKey = refNo;
						objInput.OperationName = "GRID_BTN_CLICK";
						objInput.Logic_Class = className;
						objInput.Function_Name = methodName;
						objInput.DLL_Path = DBdllPath;
						objInput.gridCell = gridCell;

						API_res = GetApiResponse_General(objInput, "DoOtherEvent");

						//API_res.gridCell.CopyPropertiesTo(gridCell);
						foreach (FormFields f in fParameters)
						{
							FormFields fParametersSource = API_res.Fields_List.FirstOrDefault(r => r.RID == f.RID);

							fParametersSource.CopyPropertiesTo(f);
						}
						API_res.fMaster.CopyPropertiesTo(fMaster);
						API_res.gridCell.CopyPropertiesTo(gridCell);

						paramValuesList.Clear();
						foreach (FieldValues f in API_res.paramValuesList)
						{
							paramValuesList.Add(f);
						}

						string rv = API_res.RetrunMessageAfterSAVEOperation;

						string[] rv_array = rv.Split("~");

						if (rv_array.Length > 1)
						{
							rvDt = new DataTable();
							rvDt.Columns.Add("vCode");
							rvDt.Columns.Add("vMsg");
							DataRow dr = rvDt.NewRow();
							dr["vCode"] = rv_array[0];
							dr["vMsg"] = rv_array[1];
							rvDt.Rows.Add(dr);
						}
						else
						{
							rvDt = new DataTable();
							rvDt.Columns.Add("vCode");
							rvDt.Columns.Add("vMsg");
							DataRow dr = rvDt.NewRow();
							dr["vCode"] = "0";
							dr["vMsg"] = rv_array[0];
							rvDt.Rows.Add(dr);
						}


						fMaster.AddConsoleLog($@"Ending showGridButton_Click Operation with result as >> {rv}");



					}
					else
					{
						//logic_type == "SQL"
						string spName = dt.Rows[0]["sp_name"].toString();

						//string values = getSPValues(fMaster, fParameters, spName, refNo.Replace(",", "^"), "", "", mSession, "");
						//sql = string.Format(@"exec {0} {1}", spName, values);

						sql = $@"exec {spName} '{refNo}',{fMaster.mSession.CurrentUser.user_code},'{fMaster.mSession.generalInfo.branch_code}','{fMaster.mSession.ServerDate.ToString("dd-MMM-yyyy")}'";

						rvDt = getDataTable_Ext(sql, fMaster);

						if (rvDt.hasRow())
						{
							if (rvDt.Columns.Contains("DMC_COMPONENT_NAME"))
							{
								gridCell.UserDefinePopup_ShowYN = "Y";
								foreach (DataColumn dc in rvDt.Columns)
								{
									if (dc.ColumnName.toUpper() == "DMC_QUESTION")
									{
										gridCell.UserDefinePopupAttribute.DMC_QUESTION = rvDt.Rows[0][dc.ColumnName].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_MODAL_TITLE")
									{
										gridCell.UserDefinePopupAttribute.DMC_MODAL_TITLE = rvDt.Rows[0][dc.ColumnName].toString();
									}
									else if (dc.ColumnName.toUpper() == "DMC_COMPONENT_NAME")
									{
										gridCell.UserDefinePopupAttribute.DMC_COMPONENT_NAME = rvDt.Rows[0][dc.ColumnName].toString();
									}
									else if (dc.ColumnName.toUpper() == "SHOW_YES_BTN_YN")
									{
										gridCell.UserDefinePopupAttribute.Show_Yes_Btn_YN = rvDt.Rows[0][dc.ColumnName].toString();
									}
									else if (dc.ColumnName.toUpper() == "SHOW_YES_BTN_CAPTION")
									{
										gridCell.UserDefinePopupAttribute.Show_Yes_Btn_Caption = rvDt.Rows[0][dc.ColumnName].toString();
									}
									else if (dc.ColumnName.toUpper() == "SHOW_NO_BTN_YN")
									{
										gridCell.UserDefinePopupAttribute.Show_No_Btn_YN = rvDt.Rows[0][dc.ColumnName].toString();
									}
									else if (dc.ColumnName.toUpper() == "SHOW_NO_BTN_CAPTION")
									{
										gridCell.UserDefinePopupAttribute.Show_No_Btn_Caption = rvDt.Rows[0][dc.ColumnName].toString();
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_1")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_1")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_1"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_2")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_2")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_2"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_3")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_3")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_3"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_4")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_4")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_4"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_5")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_5")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_5"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_6")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_6")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_6"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_7")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_7")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_7"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_8")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_8")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_8"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_9")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_9")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_9"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
									else if (dc.ColumnName.toUpper() == "PARAM_NAME_10")
									{
										continue;
									}
									else if (dc.ColumnName.toUpper() == "PARAM_VALUE_10")
									{
										gridCell.UserDefinePopupAttribute.addParam(rvDt.Rows[0]["PARAM_NAME_10"].toString(), rvDt.Rows[0][dc.ColumnName].toString());
									}
								}
							}
						}


					}
				}
				else
				{
					// Routine info not found

				}


			}
			catch (Exception ex)
			{
				QueryExecution.InsertError2DB("", ex.Message, "DMC Service doCommonCommandOperation Method");
				fMaster.AddConsoleLog($@"doCommonCommandOperation Error: {ex.Message}.");

				rvDt = new DataTable();
				rvDt.Columns.Add("vCode");
				rvDt.Columns.Add("vMsg");
				DataRow dr = rvDt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;
				rvDt.Rows.Add(dr);
			}
			rvDt.TableName = "rvTable";
			return rvDt;
		}

		public DataTable get_FX_Common_parameter(string parameterID)
		{
			DataTable dt = new DataTable();

			string sql = $@"SELECT * FROM FX_Common_parameter WHERE para_id = '{parameterID}'";
			dt = sql.getDataTable("SeegmaHMS");


			//if (dmcCache.FX_Common_parameter_CacheYN == "Y")
			//{
			//	string APPID = "APPID".getSettingsValue();
			//	bool ax = APPID.doCache_FX_Common_parameter();

			//	dt = parameterID.getFX_Common_parameter_dt();
			//}
			//else
			//{
			//	string sql = $@"SELECT * FROM FX_Common_parameter WHERE para_id = '{parameterID}'";
			//	dt = sql.getDataTable("SeegmaHMS");
			//}



			return dt;

		}



	}
}
