using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.DataService;
using TFEntity;
//using static OfficeOpenXml.ExcelErrorValue;
using System.Diagnostics;
using TFEntity.DMC;
using TFEntity.AppSettings;
using Newtonsoft.Json;
using static TFEntity.All_Interface;
using System.Xml.Linq;
using System.Reflection;
using TFEntity.DMC.Hub;
using Microsoft.SqlServer.Server;
using System.Runtime.CompilerServices;

namespace FB_DB_Query
{
	public static class QueryExecution
	{
		public static ConnectedUserList _ConnectedUserList { get; set; } = new ConnectedUserList();
		//private static FormSettings formSettings { get; set; } = new FormSettings();

		//public static void setFormSettings(this FormSettings _formSettings)
		//{
		//	formSettings = _formSettings;
		//	resetApiUrl();
		//}
		public static void setConnectedUserList(this ConnectedUserList __ConnectedUserList)
		{
			_ConnectedUserList = __ConnectedUserList;
		}

		public static void resetApiUrl()
		{
			"TF_CommonApiUrl".setStaticValues(_ConnectedUserList.TF_CommonApiUrl);
			"dmcApiUrl".setStaticValues(_ConnectedUserList.dmcApiUrl);
			"TF_2ndConApiUrl".setStaticValues(_ConnectedUserList.TF_2ndConApiUrl);
			"FloraCommon".setStaticValues(_ConnectedUserList.FloraCommon);
			"FloraBankPublic".setStaticValues(_ConnectedUserList.FloraBankPublic);
			"FBLogApiUrl".setStaticValues(_ConnectedUserList.FBLogApiUrl);
			"DbAgentApiUrl".setStaticValues(_ConnectedUserList.DbAgentApiUrl);

		}

		//public static DataTable _getDataTable(this SpExecute_Entity pObj, string ApiMethodName)
		//{
		//	DataTable dt = new DataTable();

		//	string apiUrl = "";
		//	apiUrl = formSettings.DbAgentApiUrl;//"DbAgentApiUrl".getApiUrl();
		//	if (apiUrl.isNullOrEmpty())
		//	{
		//		apiUrl = "TF_CommonApiUrl".getApiUrl();
		//	}
		//	apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
		//	dt = apiUrl.PostAsync<DataTable>(pObj);

		//	dt.TableName = "ReturnDT";
		//	return dt;
		//}
		public static DataTable _getDataTable(this SpExecute_Entity pObj, string ApiMethodName)
		{

			string log = "";
			string TF_CommonApiUrl_2 = "";
			string dmcApiUrl_2 = "";
			string DbAgentApiUrl_2 = "";
			DataTable dt = new DataTable();
			string apiUrl = "";

			//string errorYN = "";
			//string errorMsg = "";

			if (ApiMethodName.isNullOrEmpty())
			{
				ApiMethodName = "GetDt";
			}

			try
			{
				if ("TF_CommonApiUrl".getSettingsValue_Raw() == _ConnectedUserList.TF_CommonApiUrl)
				{
					_ConnectedUserList.PrimaryApiServerYN = "Y";
				}
				else
				{
					_ConnectedUserList.PrimaryApiServerYN = "N";
					_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
					_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({_ConnectedUserList.TF_CommonApiUrl}) has been Activated.";
				}

				apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"DbAgentApiUrl".getApiUrl();
				if (apiUrl.isNullOrEmpty())
				{
					apiUrl = "TF_CommonApiUrl".getSettingsValue();
				}
				apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				dt = apiUrl.PostAsync<DataTable>(pObj);

			}
			catch (Exception ex)
			{
				log = $@"FB_DB_Query>getDataTable>{ex.Message}";
				log.toWriteLog();
				string tf_common_api = "";
				
				try
				{
					tf_common_api = _ConnectedUserList.TF_CommonApiUrl.Get<string>();
				}
				catch (Exception exex)
				{
					tf_common_api = "";
				}

				if (string.IsNullOrEmpty(tf_common_api))
				{
					//Not OK
					try
					{
						#region using secondary server
						TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
						dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
						DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

						if (!TF_CommonApiUrl_2.isNullOrEmpty())
						{
							log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
							log.toWriteLog();

							_ConnectedUserList.PrimaryApiServerYN = "N";
							_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

							_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
							_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
							_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
							resetApiUrl();

							_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

							log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
							log.toWriteLog();



							apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"DbAgentApiUrl".getApiUrl();
							if (apiUrl.isNullOrEmpty())
							{
								apiUrl = "TF_CommonApiUrl".getSettingsValue();
							}
							apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
							dt = apiUrl.PostAsync<DataTable>(pObj);


						}

						#endregion using secondary server

					}
					catch (Exception ex_1)
					{
						//throw ex_1; since its the same error, so top exception will return

						throw ex;
					}


					if (TF_CommonApiUrl_2.isNullOrEmpty())
					{
						log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//second URL not found
						throw ex;
					}



				}
				else
				{
					log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
					log.toWriteLog();

					//Api is OK but through error
					throw ex;
				}














				#region working code commented
				//try
				//{
				//	if (string.IsNullOrEmpty(tf_common_api))
				//	{

				//		#region using secondary server
				//		TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//		dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//		DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//		if (!TF_CommonApiUrl_2.isNullOrEmpty())
				//		{
				//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
				//			log.toWriteLog();

				//			_ConnectedUserList.PrimaryApiServerYN = "N";
				//			_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

				//			_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//			_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//			_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
				//			resetApiUrl();

				//			_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

				//			log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
				//			log.toWriteLog();



				//			apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"DbAgentApiUrl".getApiUrl();
				//			if (apiUrl.isNullOrEmpty())
				//			{
				//				apiUrl = "TF_CommonApiUrl".getSettingsValue();
				//			}
				//			apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				//			dt = apiUrl.PostAsync<DataTable>(pObj);


				//		}
				//		else
				//		{
				//			log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//			log.toWriteLog();

				//			//second URL not found
				//			throw ex;


				//		}

				//		#endregion using secondary server

				//	}
				//	else
				//	{
				//		log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//Api is OK but through error
				//		throw ex;
				//	}
				//}
				//catch (Exception ex1)
				//{
				//	//Primary API server is not OK

				//	log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
				//	log.toWriteLog();

				//	TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//	dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//	DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//	if (!TF_CommonApiUrl_2.isNullOrEmpty())
				//	{

				//		_ConnectedUserList.PrimaryApiServerYN = "N";
				//		_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

				//		_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//		_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//		_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;

				//		resetApiUrl();

				//		_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

				//		log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
				//		log.toWriteLog();

				//		apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"DbAgentApiUrl".getApiUrl();
				//		if (apiUrl.isNullOrEmpty())
				//		{
				//			apiUrl = "TF_CommonApiUrl".getSettingsValue();
				//		}
				//		apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				//		dt = apiUrl.PostAsync<DataTable>(pObj);

				//	}
				//	else
				//	{
				//		log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//second URL not found
				//		throw ex;
				//	}

				//}

				#endregion
			}





			dt.TableName = "ReturnDT";
			return dt;



			//DataTable dt = new DataTable();
			//string apiUrl = "";
			//apiUrl = _ConnectedUserList.DbAgentApiUrl;//"DbAgentApiUrl".getApiUrl();
			//if (apiUrl.isNullOrEmpty())
			//{
			//	apiUrl = "TF_CommonApiUrl".getApiUrl();
			//}
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
			//dt = apiUrl.PostAsync<DataTable>(pObj);

			//dt.TableName = "ReturnDT";
			//return dt;



		}
		public static DataTable _getDataTable_DMC(this SpExecute_Entity pObj, string ApiMethodName)
		{

			string log = "";
			string TF_CommonApiUrl_2 = "";
			string dmcApiUrl_2 = "";
			string DbAgentApiUrl_2 = "";
			DataTable dt = new DataTable();
			string apiUrl = "";

			if (ApiMethodName.isNullOrEmpty())
			{
				ApiMethodName = "GetDtBySql";
			}

			try
			{
				if ("dmcApiUrl".getSettingsValue_Raw() == _ConnectedUserList.dmcApiUrl)
				{
					_ConnectedUserList.PrimaryApiServerYN = "Y";
				}
				else
				{
					_ConnectedUserList.PrimaryApiServerYN = "N";
					_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({"dmcApiUrl".getSettingsValue_Raw()}) is Down !!! ";
					_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({_ConnectedUserList.dmcApiUrl}) has been Activated.";
				}

				apiUrl = _ConnectedUserList.dmcApiUrl;//"DbAgentApiUrl".getApiUrl();
				if (apiUrl.isNullOrEmpty())
				{
					apiUrl = "dmcApiUrl".getSettingsValue();
				}
				apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				dt = apiUrl.PostAsync<DataTable>(pObj);

			}
			catch (Exception ex)
			{
				log = $@"FB_DB_Query>getDataTable>{ex.Message}";
				log.toWriteLog();
				string dmc_api_url = "";

				try
				{
					dmc_api_url = _ConnectedUserList.dmcApiUrl.Get<string>();
				}
				catch (Exception exex)
				{
					dmc_api_url = "";
				}

				if (string.IsNullOrEmpty(dmc_api_url))
				{
					//not ok

					try
					{
						//Not OK
						TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
						dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
						DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

						if (!dmcApiUrl_2.isNullOrEmpty())
						{
							log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down!!!. Switching to Seconddary API Server({dmcApiUrl_2})";
							log.toWriteLog();

							_ConnectedUserList.PrimaryApiServerYN = "N";
							_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down !!! ";

							_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
							_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
							_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
							resetApiUrl();

							_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({dmcApiUrl_2}) has been Activated.";

							log = $@" Secondary API server({dmcApiUrl_2}) has been Activated.";
							log.toWriteLog();



							apiUrl = _ConnectedUserList.dmcApiUrl;//"DbAgentApiUrl".getApiUrl();
							if (apiUrl.isNullOrEmpty())
							{
								apiUrl = "dmcApiUrl".getSettingsValue();
							}
							apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
							dt = apiUrl.PostAsync<DataTable>(pObj);


						}

					}
					catch (Exception ex_1)
					{
						//throw ex_1; since its the same error, so top exception will return

						throw ex;
					}



					if (dmcApiUrl_2.isNullOrEmpty())
					{
						log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//second URL not found
						throw ex;


					}


				}
				else
				{
					log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
					log.toWriteLog();

					//Api is OK but through error
					throw ex;
				}



				//try
				//{
				//	//string dmc_api_url = _ConnectedUserList.dmcApiUrl.Get<string>();
				//	if (string.IsNullOrEmpty(dmc_api_url))
				//	{
				//		//Not OK
				//		TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//		dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//		DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//		if (!dmcApiUrl_2.isNullOrEmpty())
				//		{
				//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down!!!. Switching to Seconddary API Server({dmcApiUrl_2})";
				//			log.toWriteLog();

				//			_ConnectedUserList.PrimaryApiServerYN = "N";
				//			_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down !!! ";

				//			_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//			_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//			_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
				//			resetApiUrl();

				//			_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({dmcApiUrl_2}) has been Activated.";

				//			log = $@" Secondary API server({dmcApiUrl_2}) has been Activated.";
				//			log.toWriteLog();



				//			apiUrl = _ConnectedUserList.dmcApiUrl;//"DbAgentApiUrl".getApiUrl();
				//			if (apiUrl.isNullOrEmpty())
				//			{
				//				apiUrl = "dmcApiUrl".getSettingsValue();
				//			}
				//			apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				//			dt = apiUrl.PostAsync<DataTable>(pObj);


				//		}
				//		else
				//		{
				//			log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//			log.toWriteLog();

				//			//second URL not found
				//			throw ex;


				//		}
				//	}
				//}
				//catch (Exception ex1)
				//{
				//	//Primary API server is not OK

				//	log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down!!!. Switching to Seconddary API Server({dmcApiUrl_2})";
				//	log.toWriteLog();

				//	TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//	dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//	DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//	if (!dmcApiUrl_2.isNullOrEmpty())
				//	{

				//		_ConnectedUserList.PrimaryApiServerYN = "N";
				//		_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down !!! ";

				//		_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//		_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//		_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;

				//		resetApiUrl();

				//		_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({dmcApiUrl_2}) has been Activated.";

				//		log = $@" Secondary API server({dmcApiUrl_2}) has been Activated.";
				//		log.toWriteLog();

				//		apiUrl = _ConnectedUserList.dmcApiUrl;//"DbAgentApiUrl".getApiUrl();
				//		if (apiUrl.isNullOrEmpty())
				//		{
				//			apiUrl = "dmcApiUrl".getSettingsValue();
				//		}
				//		apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				//		dt = apiUrl.PostAsync<DataTable>(pObj);

				//	}
				//	else
				//	{
				//		log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//second URL not found
				//		throw ex;
				//	}

				//}
			}

			dt.TableName = "ReturnDT";
			return dt;

		}


		public static DataTable _getDataTable(string sql, string dbName, string ApiMethodName)
		{
			DataTable dt = new DataTable();

			FormSettings formSettings = new FormSettings();
			try
			{
				if (_ConnectedUserList.ActiveProfilerYN == "Y")
				{
					formSettings = new FormSettings();
					int profileUserCode = _ConnectedUserList.Profiler_UserCode;
					var userInfo = _ConnectedUserList.Users.FirstOrDefault(r => r.user_code == profileUserCode);
					if (userInfo != null)
					{
						formSettings = userInfo.formSettings;
					}
				}
			}
			catch (Exception exxx)
			{
				//do nothing
				formSettings = new FormSettings();
			}


			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();

			//apiUrl = "TF_CommonApiUrl".getApiUrl();
			apiUrl = _ConnectedUserList.DbAgentApiUrl; //"DbAgentApiUrl".getApiUrl();
			if (apiUrl.isNullOrEmpty())
			{
				apiUrl = "TF_CommonApiUrl".getApiUrl();
			}
			//apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
			apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
			pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			if (dbName.isNullOrEmpty())
			{
				pObj.app_db_name = "APP_DB".getSettingsValue();
			}
			else
			{
				pObj.app_db_name = dbName;
			}


			//dt = apiUrl.PostAsync<DataTable>(pObj);//Commented at 15-02-2025
			dt = _getDataTable(pObj, ApiMethodName);

			dt.TableName = "ReturnDT";
			return dt;


		}


		//public static DataTable getDataTable(this string sql)
		//{
		//	string log = "";
		//	string TF_CommonApiUrl_2 = "";
		//	string dmcApiUrl_2 = "";
		//	string DbAgentApiUrl_2 = "";
		//	DataTable dt = new DataTable();

		//	try
		//	{
		//		if("TF_CommonApiUrl".getSettingsValue_Raw() == _ConnectedUserList.TF_CommonApiUrl)
		//		{
		//			formSettings.PrimaryApiServerYN = "Y";
		//		}
		//		else
		//		{
		//			formSettings.PrimaryApiServerYN = "N";
		//			formSettings.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
		//			formSettings.ApiServerStatusMsg += $@" Secondary API server({formSettings.TF_CommonApiUrl}) has been Activated.";
		//		}
		//		dt = _getDataTable(sql, "", "GetDt");
		//	}
		//	catch (Exception ex)
		//	{
		//		log = $@"FB_DB_Query>getDataTable>{ex.Message}";
		//		log.toWriteLog();

		//		try
		//		{
		//			string tf_common_api = formSettings.TF_CommonApiUrl.Get<string>();
		//			if (string.IsNullOrEmpty(tf_common_api))
		//			{
		//				//Not OK
		//				TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//				dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//				DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//				if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//				{
		//					log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//					log.toWriteLog();

		//					formSettings.PrimaryApiServerYN = "N";
		//					formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//					formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//					formSettings.dmcApiUrl = dmcApiUrl_2;
		//					formSettings.DbAgentApiUrl = DbAgentApiUrl_2;
		//					resetApiUrl();

		//					formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//					log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//					log.toWriteLog();

		//					dt = _getDataTable(sql, "", "GetDt");

		//				}
		//				else
		//				{
		//					log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//					log.toWriteLog();

		//					//second URL not found
		//					throw ex;


		//				}
		//			}
		//			else
		//			{
		//				log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//Api is OK but through error
		//				throw ex;
		//			}
		//		}
		//		catch (Exception ex1)
		//		{
		//			//Primary API server is not OK

		//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//			log.toWriteLog();

		//			TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//			dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//			DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//			if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//			{

		//				formSettings.PrimaryApiServerYN = "N";
		//				formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//				formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//				formSettings.dmcApiUrl = dmcApiUrl_2;
		//				formSettings.DbAgentApiUrl = DbAgentApiUrl_2;

		//				resetApiUrl();

		//				formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//				log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//				log.toWriteLog();

		//				dt = _getDataTable(sql, "", "GetDt");

		//			}
		//			else
		//			{
		//				log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//second URL not found
		//				throw ex;


		//			}

		//		}
		//	}

		//	dt.TableName = "ReturnDT";
		//	return dt;
		//}
		public static DataTable getDataTable(this string sql)
		{
			FormSettings formSettings = new FormSettings();
			try
			{
				if (_ConnectedUserList.ActiveProfilerYN == "Y")
				{
					formSettings = new FormSettings();
					int profileUserCode = _ConnectedUserList.Profiler_UserCode;
					var userInfo = _ConnectedUserList.Users.FirstOrDefault(r => r.user_code == profileUserCode);
					if (userInfo != null)
					{
						formSettings = userInfo.formSettings;
					}
				}
			}
			catch (Exception exxx)
			{
				//do nothing
				formSettings = new FormSettings();
			}

			DataTable dt = new DataTable();
			string ApiMethodName = "GetDt";
			SpExecute_Entity pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			pObj.app_db_name = "APP_DB".getSettingsValue();
			dt = _getDataTable(pObj, ApiMethodName);

			dt.TableName = "ReturnDT";
			return dt;

		}
		public static DataTable getDataTable(this string sql, FormSettings _formSettings)
		{
			DataTable dt = new DataTable();
			string ApiMethodName = "GetDt";
			SpExecute_Entity pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = _formSettings;
			pObj.app_db_name = "APP_DB".getSettingsValue();
			dt = _getDataTable(pObj, ApiMethodName);

			dt.TableName = "ReturnDT";
			return dt;

		}
		public static DataTable getDataTable_byAPI(this string sql)
		{
			return sql.getDataTable();
			/* commented by zaman at 08-Feb-2025
            DataTable dt = new DataTable();

            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();

            //apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = formSettings.DbAgentApiUrl;// "DbAgentApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = "APP_DB".getSettingsValue();
            dt = apiUrl.PostAsync<DataTable>(pObj);

            dt.TableName = "ReturnDT";
            return dt;
            */
		}


		//public static DataTable getDataTable(this string sql, string dbName)
		//{
		//	//Same As getDataTable without dbName

		//	string log = "";
		//	string TF_CommonApiUrl_2 = "";
		//	string dmcApiUrl_2 = "";
		//	string DbAgentApiUrl_2 = "";
		//	DataTable dt = new DataTable();

		//	try
		//	{
		//		if ("TF_CommonApiUrl".getSettingsValue_Raw() == formSettings.TF_CommonApiUrl)
		//		{
		//			formSettings.PrimaryApiServerYN = "Y";
		//		}
		//		else
		//		{
		//			formSettings.PrimaryApiServerYN = "N";
		//			formSettings.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
		//			formSettings.ApiServerStatusMsg += $@" Secondary API server({formSettings.TF_CommonApiUrl}) has been Activated.";
		//		}

		//		dt = _getDataTable(sql, dbName, "GetDt");
		//	}
		//	catch (Exception ex)
		//	{
		//		log = $@"FB_DB_Query>getDataTable>{ex.Message}";
		//		log.toWriteLog();

		//		try
		//		{
		//			string tf_common_api = formSettings.TF_CommonApiUrl.Get<string>();
		//			if (string.IsNullOrEmpty(tf_common_api))
		//			{
		//				//Not OK
		//				TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//				dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//				DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//				if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//				{
		//					log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//					log.toWriteLog();

		//					formSettings.PrimaryApiServerYN = "N";
		//					formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//					formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//					formSettings.dmcApiUrl = dmcApiUrl_2;
		//					formSettings.DbAgentApiUrl = DbAgentApiUrl_2;
		//					resetApiUrl();

		//					formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//					log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//					log.toWriteLog();

		//					dt = _getDataTable(sql, dbName, "GetDt");

		//				}
		//				else
		//				{
		//					log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//					log.toWriteLog();

		//					//second URL not found
		//					throw ex;


		//				}
		//			}
		//			else
		//			{
		//				log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//Api is OK but through error
		//				throw ex;
		//			}
		//		}
		//		catch (Exception ex1)
		//		{
		//			//Primary API server is not OK

		//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//			log.toWriteLog();

		//			TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//			dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//			DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//			if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//			{

		//				formSettings.PrimaryApiServerYN = "N";
		//				formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//				formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//				formSettings.dmcApiUrl = dmcApiUrl_2;
		//				formSettings.DbAgentApiUrl = DbAgentApiUrl_2;

		//				resetApiUrl();

		//				formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//				log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//				log.toWriteLog();

		//				dt = _getDataTable(sql, dbName, "GetDt");

		//			}
		//			else
		//			{
		//				log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//second URL not found
		//				throw ex;
		//			}

		//		}
		//	}


		//	dt.TableName = "ReturnDT";
		//	return dt;





		//	/* commented by zaman at 08-02-2025 
		//          DataTable dt = new DataTable();

		//          string apiUrl = "";
		//          SpExecute_Entity pObj = new SpExecute_Entity(); 

		//          //apiUrl = "TF_CommonApiUrl".getApiUrl();
		//          apiUrl = formSettings.DbAgentApiUrl;//"DbAgentApiUrl".getApiUrl();
		//	apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
		//          pObj = new SpExecute_Entity(); 
		//          pObj.sp_name = sql; pObj.formSettings = formSettings;
		//          pObj.app_db_name = dbName;
		//          dt = apiUrl.PostAsync<DataTable>(pObj);

		//          dt.TableName = "ReturnDT";
		//          return dt;
		//          */
		//}
		public static DataTable getDataTable(this string sql, string dbName)
		{
			FormSettings formSettings = new FormSettings();
			try
			{
				if (_ConnectedUserList.ActiveProfilerYN == "Y")
				{
					formSettings = new FormSettings();
					int profileUserCode = _ConnectedUserList.Profiler_UserCode;
					var userInfo = _ConnectedUserList.Users.FirstOrDefault(r => r.user_code == profileUserCode);
					if (userInfo != null)
					{
						formSettings = userInfo.formSettings;
					}
				}
			}
			catch (Exception exxx)
			{
				//do nothing
				formSettings = new FormSettings();
			}

			DataTable dt = new DataTable();
			string ApiMethodName = "GetDt";
			SpExecute_Entity pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			if (dbName.isNullOrEmpty())
			{
				pObj.app_db_name = "APP_DB".getSettingsValue();
			}
			else
			{
				pObj.app_db_name = dbName;
			}
			dt = _getDataTable(pObj, ApiMethodName);

			dt.TableName = "ReturnDT";
			return dt;
		}
		public static DataTable getDataTable_byAPI(this string sql, string dbName)
		{
			return sql.getDataTable(dbName);

			/* commented by zaman at 08-02-2025
			DataTable dt = new DataTable();

            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 

            //apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = formSettings.DbAgentApiUrl;//"DbAgentApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = dbName;
            dt = apiUrl.PostAsync<DataTable>(pObj);

            dt.TableName = "ReturnDT";
            return dt;
            */
		}

		//public static DataTable getDataTable(this string sql, string dbName, string ApiMethodName)
		//{
		//	//Same As getDataTable without dbName

		//	string log = "";
		//	string TF_CommonApiUrl_2 = "";
		//	string dmcApiUrl_2 = "";
		//	string DbAgentApiUrl_2 = "";
		//	DataTable dt = new DataTable();

		//	try
		//	{
		//		if ("TF_CommonApiUrl".getSettingsValue_Raw() == formSettings.TF_CommonApiUrl)
		//		{
		//			formSettings.PrimaryApiServerYN = "Y";
		//		}
		//		else
		//		{
		//			formSettings.PrimaryApiServerYN = "N";
		//			formSettings.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
		//			formSettings.ApiServerStatusMsg += $@" Secondary API server({formSettings.TF_CommonApiUrl}) has been Activated.";
		//		}

		//		dt = _getDataTable(sql, dbName, ApiMethodName);
		//	}
		//	catch (Exception ex)
		//	{
		//		log = $@"FB_DB_Query>getDataTable>{ex.Message}";
		//		log.toWriteLog();

		//		try
		//		{
		//			string tf_common_api = formSettings.TF_CommonApiUrl.Get<string>();
		//			if (string.IsNullOrEmpty(tf_common_api))
		//			{
		//				//Not OK
		//				TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//				dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//				DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//				if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//				{
		//					log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//					log.toWriteLog();

		//					formSettings.PrimaryApiServerYN = "N";
		//					formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//					formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//					formSettings.dmcApiUrl = dmcApiUrl_2;
		//					formSettings.DbAgentApiUrl = DbAgentApiUrl_2;
		//					resetApiUrl();

		//					formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//					log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//					log.toWriteLog();

		//					dt = _getDataTable(sql, dbName, ApiMethodName);

		//				}
		//				else
		//				{
		//					log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//					log.toWriteLog();

		//					//second URL not found
		//					throw ex;


		//				}
		//			}
		//			else
		//			{
		//				log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//Api is OK but through error
		//				throw ex;
		//			}
		//		}
		//		catch (Exception ex1)
		//		{
		//			//Primary API server is not OK

		//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//			log.toWriteLog();

		//			TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//			dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//			DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//			if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//			{

		//				formSettings.PrimaryApiServerYN = "N";
		//				formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//				formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//				formSettings.dmcApiUrl = dmcApiUrl_2;
		//				formSettings.DbAgentApiUrl = DbAgentApiUrl_2;

		//				resetApiUrl();

		//				formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//				log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//				log.toWriteLog();

		//				dt = _getDataTable(sql, dbName, ApiMethodName);

		//			}
		//			else
		//			{
		//				log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//second URL not found
		//				throw ex;
		//			}

		//		}
		//	}


		//	dt.TableName = "ReturnDT";
		//	return dt;

		//}
		public static DataTable getDataTable(this string sql, string dbName, string ApiMethodName)
		{
			FormSettings formSettings = new FormSettings();
			try
			{
				if (_ConnectedUserList.ActiveProfilerYN == "Y")
				{
					formSettings = new FormSettings();
					int profileUserCode = _ConnectedUserList.Profiler_UserCode;
					var userInfo = _ConnectedUserList.Users.FirstOrDefault(r => r.user_code == profileUserCode);
					if (userInfo != null)
					{
						formSettings = userInfo.formSettings;
					}
				}
			}
			catch (Exception exxx)
			{
				//do nothing
				formSettings = new FormSettings();
			}

			DataTable dt = new DataTable();
			if (ApiMethodName.isNullOrEmpty())
			{
				ApiMethodName = "GetDt";
			}
			SpExecute_Entity pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			if (dbName.isNullOrEmpty())
			{
				pObj.app_db_name = "APP_DB".getSettingsValue();
			}
			else
			{
				pObj.app_db_name = dbName;
			}
			dt = _getDataTable(pObj, ApiMethodName);

			dt.TableName = "ReturnDT";
			return dt;

		}


		public static DataTable getDataTable_FromOutputVariable(this string sql)
		{
			return sql.getDataTable_FromOutputVariable("");

			/* commented by zaman 08-02-2025
			DataTable dt = new DataTable();

			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();

			apiUrl = formSettings.TF_CommonApiUrl;// "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt_FromOutputVariable");
			pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			pObj.app_db_name = "APP_DB".getSettingsValue();
			dt = apiUrl.PostAsync<DataTable>(pObj);

			dt.TableName = "ReturnDT";
			return dt;
            */
		}
		//public static DataTable getDataTable_FromOutputVariable(this string sql, string dbName)
		//{
		//	string log = "";
		//	string TF_CommonApiUrl_2 = "";
		//	string dmcApiUrl_2 = "";
		//	string DbAgentApiUrl_2 = "";
		//	DataTable dt = new DataTable();

		//	try
		//	{
		//		if ("TF_CommonApiUrl".getSettingsValue_Raw() == formSettings.TF_CommonApiUrl)
		//		{
		//			formSettings.PrimaryApiServerYN = "Y";
		//		}
		//		else
		//		{
		//			formSettings.PrimaryApiServerYN = "N";
		//			formSettings.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
		//			formSettings.ApiServerStatusMsg += $@" Secondary API server({formSettings.TF_CommonApiUrl}) has been Activated.";
		//		}

		//		dt = _getDataTable(sql, dbName, "GetDt_FromOutputVariable");
		//	}
		//	catch (Exception ex)
		//	{
		//		log = $@"FB_DB_Query>getDataTable>{ex.Message}";
		//		log.toWriteLog();

		//		try
		//		{
		//			string tf_common_api = formSettings.TF_CommonApiUrl.Get<string>();
		//			if (string.IsNullOrEmpty(tf_common_api))
		//			{
		//				//Not OK
		//				TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//				dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//				DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//				if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//				{
		//					log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//					log.toWriteLog();

		//					formSettings.PrimaryApiServerYN = "N";
		//					formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//					formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//					formSettings.dmcApiUrl = dmcApiUrl_2;
		//					formSettings.DbAgentApiUrl = DbAgentApiUrl_2;
		//					resetApiUrl();

		//					formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//					log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//					log.toWriteLog();

		//					dt = _getDataTable(sql, dbName, "GetDt_FromOutputVariable");

		//				}
		//				else
		//				{
		//					log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//					log.toWriteLog();

		//					//second URL not found
		//					throw ex;


		//				}
		//			}
		//			else
		//			{
		//				log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//Api is OK but through error
		//				throw ex;
		//			}
		//		}
		//		catch (Exception ex1)
		//		{
		//			//Primary API server is not OK

		//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//			log.toWriteLog();

		//			TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//			dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//			DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//			if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//			{

		//				formSettings.PrimaryApiServerYN = "N";
		//				formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//				formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//				formSettings.dmcApiUrl = dmcApiUrl_2;
		//				formSettings.DbAgentApiUrl = DbAgentApiUrl_2;

		//				resetApiUrl();

		//				formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//				log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//				log.toWriteLog();

		//				dt = _getDataTable(sql, dbName, "GetDt_FromOutputVariable");

		//			}
		//			else
		//			{
		//				log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//second URL not found
		//				throw ex;
		//			}

		//		}
		//	}


		//	dt.TableName = "ReturnDT";
		//	return dt;


		//	/* commented by zaman at 08-02-2025
		//          DataTable dt = new DataTable();

		//          string apiUrl = "";
		//          SpExecute_Entity pObj = new SpExecute_Entity(); 

		//          apiUrl = formSettings.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
		//	apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt_FromOutputVariable");
		//          pObj = new SpExecute_Entity(); 
		//          pObj.sp_name = sql; pObj.formSettings = formSettings;
		//          pObj.app_db_name = dbName;
		//          dt = apiUrl.PostAsync<DataTable>(pObj);

		//          dt.TableName = "ReturnDT";
		//          return dt;
		//          */
		//}
		public static DataTable getDataTable_FromOutputVariable(this string sql, string dbName)
		{
			FormSettings formSettings = new FormSettings();
			try
			{
				if (_ConnectedUserList.ActiveProfilerYN == "Y")
				{
					formSettings = new FormSettings();
					int profileUserCode = _ConnectedUserList.Profiler_UserCode;
					var userInfo = _ConnectedUserList.Users.FirstOrDefault(r => r.user_code == profileUserCode);
					if (userInfo != null)
					{
						formSettings = userInfo.formSettings;
					}
				}
			}
			catch (Exception exxx)
			{
				//do nothing
				formSettings = new FormSettings();
			}

			DataTable dt = new DataTable();
			string ApiMethodName = "GetDt_FromOutputVariable";
			SpExecute_Entity pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			if (dbName.isNullOrEmpty())
			{
				pObj.app_db_name = "APP_DB".getSettingsValue();
			}
			else
			{
				pObj.app_db_name = dbName;
			}
			dt = _getDataTable(pObj, ApiMethodName);

			dt.TableName = "ReturnDT";
			return dt;

		}


		public static DataTable ExecuteNonQuery(this string sql)
		{
			return sql.getDataTable("", "ExecuteNonQuery");

			/* commented by Zaman at 08-02-2025
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();
			DataTable dt = new DataTable();

			apiUrl = formSettings.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQuery");
			pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			dt = apiUrl.PostAsync<DataTable>(pObj);

			return dt;
			*/
		}

		public static DataTable ExecuteNonQuery(this string sql, string dbName)
		{
			return sql.getDataTable(dbName, "ExecuteNonQuery");

			/* commented by Zaman at 08-02-2025
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity();
			DataTable dt = new DataTable();

			apiUrl = formSettings.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQuery");
			pObj = new SpExecute_Entity();
			pObj.sp_name = sql; pObj.formSettings = formSettings;
			pObj.app_db_name = dbName;
			dt = apiUrl.PostAsync<DataTable>(pObj);

			return dt;
			*/
		}

		public static string getValue(this string sql)
		{
			string rv = "";
			DataTable dt = sql.getDataTable();
			if (dt.hasRow())
			{
				rv = dt.Rows[0][0].toString();
			}
			else
			{
				rv = "";
			}
			return rv;
		}
		public static string getValue(this string sql, string dbName)
		{
			string rv = "";
			DataTable dt = sql.getDataTable(dbName);
			if (dt.hasRow())
			{
				rv = dt.Rows[0][0].toString();
			}
			else
			{
				rv = "";
			}
			return rv;
		}




		public static DataTable SaveActivityRecord(this int userCode, DateTime tDate, string branchCode, string formName, string activityDetail)
		{
			string DatabaseType = "DatabaseType".getSettingsValue();

			DataTable dt = new DataTable();
			try
			{
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				//string sql = $@"EXEC dwsp_save_user_activity {userCode},'{tDate.ToString("dd-MMM-yyyy")}','{branchCode}','{formName}','{activityDetail}'";
				//dt = sql.getDataTable();
				string sql = "";
				if (DatabaseType == "ORACLE")
				{

					sql = $@"INPUT INTO {LOG_DB}.FB_USER_ACTIVITY (user_code,tdate,tsys_date,branch_code,form_name,user_activity_detail)
		                            VALUES ({userCode},'{tDate.ToString("dd-MMM-yyyy")}',SYSDATE,'{branchCode}','{formName}','{activityDetail.Replace("'", "")}')";

				}
				else
				{
					sql = $@"INPUT INTO {LOG_DB}.dbo.FB_USER_ACTIVITY (user_code,tdate,tsys_date,branch_code,form_name,user_activity_detail)
		                            VALUES ({userCode},'{tDate.ToString("dd-MMM-yyyy")}',GETDATE(),'{branchCode}','{formName}','{activityDetail.Replace("'", "")}')";
				}

				dt = sql.ExecuteNonQuery();

			}
			catch (Exception ex)
			{
				dt = new DataTable();
				dt.Columns.Add("vCode");
				dt.Columns.Add("vMsg");
				DataRow dr = dt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;
				//dt.Rows.Add(dr);
			}

			return dt;
		}

		public static string InsertError2DB(string SourceQueryText, string errorMessage, string remarks)
		{
			string rv = "";
			try
			{
				string apiUrl = "";
				app_error_log_entity pObj = new app_error_log_entity();

				//apiUrl = "TF_CommonApiUrl".getApiUrl();
				apiUrl = _ConnectedUserList.FBLogApiUrl;//"FBLogApiUrl".getApiUrl();
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "InsertError2DB");
				pObj = new app_error_log_entity();
				pObj.query_text = SourceQueryText;
				pObj.error_msg = errorMessage;
				pObj.remarks = remarks;
				rv = apiUrl.PostAsync<string>(pObj);

			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}


		public static string getAlertBody_SMS(this FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
		{
			string rv = "";
			string sql = "";

			DataTable dt = new DataTable();
			List<Form_DDFill_Parameters> ddFilList = new List<Form_DDFill_Parameters>();
			AlertTemplateEntity template = new AlertTemplateEntity();
			try
			{
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				sql = $@"SELECT * FROM com_msg_templete WHERE msg_type = 'SMS' and module = '{fMaster.Module}' AND atype_code = '{fMaster.lc_type_code}'";
				dt = sql.getDataTable("FLORABANK_ONLINE");

				if (dt.hasRow())
				{
					template = dt.ToConvetList<AlertTemplateEntity>().ToList().FirstOrDefault();

					sql = $@"SELECT * FROM Form_AutoFill_Parameters WHERE RID = '{template.templete_id}'";

					dt = sql.getDataTable(DMC_DB);
					if (dt.hasRow())
					{
						ddFilList = dt.ToConvetList<Form_DDFill_Parameters>().ToList();
					}

					if (template.msg_templete.Contains("{0}"))
					{

						string[] values = new string[15];
						int i = 0;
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

								if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
								{
									ddf.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
								}
								else
								{
									ddf.Value = first.FieldValue;
								}
							}

							values[i] = ddf.Value;
							i += 1;

						}


						#region Prepare SMS Body 


						if (ddFilList.Count == 1)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"));
						}
						if (ddFilList.Count == 2)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
						}
						if (ddFilList.Count == 3)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
						}
						if (ddFilList.Count == 4)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
						}
						if (ddFilList.Count == 5)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
						}
						if (ddFilList.Count == 6)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"));
						}
						if (ddFilList.Count == 7)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
						}
						if (ddFilList.Count == 8)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
						}
						if (ddFilList.Count == 9)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
						}
						if (ddFilList.Count == 10)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
						}
						if (ddFilList.Count == 11)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
						}
						if (ddFilList.Count == 12)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"));
						}
						if (ddFilList.Count == 13)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"));
						}
						if (ddFilList.Count == 14)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
						}
						if (ddFilList.Count == 15)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
						}


						#endregion

					}


				}
				else
				{
					rv = "";
					return rv;
				}

			}
			catch (Exception ex)
			{
				rv = "";
			}



			return rv;
		}


		public static string getAlertBody_EMAIL(this FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
		{
			string rv = "";
			string sql = "";

			DataTable dt = new DataTable();
			List<Form_DDFill_Parameters> ddFilList = new List<Form_DDFill_Parameters>();
			AlertTemplateEntity template = new AlertTemplateEntity();
			try
			{
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				sql = $@"SELECT * FROM com_msg_templete WHERE msg_type = 'EMAIL' and module = '{fMaster.Module}' AND atype_code = '{fMaster.lc_type_code}'";
				dt = sql.getDataTable("FLORABANK_ONLINE");

				if (dt.hasRow())
				{
					template = dt.ToConvetList<AlertTemplateEntity>().ToList().FirstOrDefault();

					sql = $@"SELECT * FROM Form_AutoFill_Parameters WHERE RID = '{template.templete_id}'";

					dt = sql.getDataTable(DMC_DB);
					if (dt.hasRow())
					{
						ddFilList = dt.ToConvetList<Form_DDFill_Parameters>().ToList();
					}

					if (template.msg_templete.Contains("{0}"))
					{

						string[] values = new string[15];
						int i = 0;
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

								if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
								{
									ddf.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
								}
								else
								{
									ddf.Value = first.FieldValue;
								}
							}

							values[i] = ddf.Value;
							i += 1;

						}


						#region Prepare SMS Body 


						if (ddFilList.Count == 1)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"));
						}
						if (ddFilList.Count == 2)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
						}
						if (ddFilList.Count == 3)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
						}
						if (ddFilList.Count == 4)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
						}
						if (ddFilList.Count == 5)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
						}
						if (ddFilList.Count == 6)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"));
						}
						if (ddFilList.Count == 7)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
						}
						if (ddFilList.Count == 8)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
						}
						if (ddFilList.Count == 9)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
						}
						if (ddFilList.Count == 10)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
						}
						if (ddFilList.Count == 11)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
						}
						if (ddFilList.Count == 12)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"));
						}
						if (ddFilList.Count == 13)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"));
						}
						if (ddFilList.Count == 14)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
						}
						if (ddFilList.Count == 15)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
						}


						#endregion

					}


				}
				else
				{
					rv = "";
					return rv;
				}

			}
			catch (Exception ex)
			{
				rv = "";
			}



			return rv;
		}

		public static string getAlert_EMAIL_Subject(this FormMaster fMaster, List<FormFields> fParameters, MySession mSession)
		{
			string rv = "";
			string sql = "";

			DataTable dt = new DataTable();
			List<Form_DDFill_Parameters> ddFilList = new List<Form_DDFill_Parameters>();
			AlertTemplateEntity template = new AlertTemplateEntity();
			try
			{
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				sql = $@"SELECT * FROM com_msg_templete WHERE msg_type = 'EMAIL_SUB' and module = '{fMaster.Module}' AND atype_code = '{fMaster.lc_type_code}'";
				dt = sql.getDataTable("FLORABANK_ONLINE");

				if (dt.hasRow())
				{
					template = dt.ToConvetList<AlertTemplateEntity>().ToList().FirstOrDefault();

					sql = $@"SELECT * FROM Form_AutoFill_Parameters WHERE RID = '{template.templete_id}'";

					dt = sql.getDataTable(DMC_DB);
					if (dt.hasRow())
					{
						ddFilList = dt.ToConvetList<Form_DDFill_Parameters>().ToList();
					}

					if (template.msg_templete.Contains("{0}"))
					{

						string[] values = new string[15];
						int i = 0;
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

								if (first.FieldDataType.toUpper().In("DATETIME", "DATE", "TIMESTAMP"))
								{
									ddf.Value = first.FieldDateValue.toDateTime().ToLocalTime().ToString("dd-MMM-yyyy");
								}
								else
								{
									ddf.Value = first.FieldValue;
								}
							}

							values[i] = ddf.Value;
							i += 1;

						}


						#region Prepare SMS Body 


						if (ddFilList.Count == 1)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"));
						}
						if (ddFilList.Count == 2)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"));
						}
						if (ddFilList.Count == 3)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"));
						}
						if (ddFilList.Count == 4)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"));
						}
						if (ddFilList.Count == 5)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"));
						}
						if (ddFilList.Count == 6)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"));
						}
						if (ddFilList.Count == 7)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"));
						}
						if (ddFilList.Count == 8)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"));
						}
						if (ddFilList.Count == 9)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"));
						}
						if (ddFilList.Count == 10)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"));
						}
						if (ddFilList.Count == 11)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"));
						}
						if (ddFilList.Count == 12)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"));
						}
						if (ddFilList.Count == 13)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"));
						}
						if (ddFilList.Count == 14)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"));
						}
						if (ddFilList.Count == 15)
						{
							rv = string.Format(template.msg_templete, values[0].Replace(",", "^"), values[1].Replace(",", "^"), values[2].Replace(",", "^"), values[3].Replace(",", "^"), values[4].Replace(",", "^"), values[5].Replace(",", "^"), values[6].Replace(",", "^"), values[7].Replace(",", "^"), values[8].Replace(",", "^"), values[9].Replace(",", "^"), values[10].Replace(",", "^"), values[11].Replace(",", "^"), values[12].Replace(",", "^"), values[13].Replace(",", "^"), values[14].Replace(",", "^"));
						}


						#endregion

					}


				}
				else
				{
					rv = "";
					return rv;
				}

			}
			catch (Exception ex)
			{
				rv = "";
			}



			return rv;
		}


		public static async void SaveAuditLog(this List<fb_audit_log> logList)
		{
			try
			{
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				string sql = "";
				decimal NewVersion = 0;

				string DatabaseType = "DatabaseType".getSettingsValue();
				string logTableName = "";
				DataTable dt = new DataTable();
				if (DatabaseType == "ORACLE")
				{
					logTableName = $@"{LOG_DB}.fb_audit_log";
				}
				else
				{
					logTableName = $@"{LOG_DB}.dbo.fb_audit_log";
				}
				if (logList != null && logList.Count > 0)
				{
					if (logList[0].operation_name == "UPDATE")
					{
						//commented at 11-08-2024 by zaman
						//sql = $@"SELECT COUNT(*) FROM {logTableName} WHERE account_no = '{logList[0].account_no}'";
						//int currentVersion = sql.getValue().toInt32();
						//NewVersion = currentVersion + 1;


						sql = $@"SELECT MAX(version_no) CurrentVersion FROM {logTableName} WHERE account_no = '{logList[0].account_no}'";
						DataTable dtVersion = sql.getDataTable();
						if (dtVersion.hasRow())
						{
							decimal currentVersion = dtVersion.Rows[0]["CurrentVersion"].toDecimal(2);
							NewVersion = currentVersion + 1;
						}
						else
						{
							decimal currentVersion = 0;
							NewVersion = currentVersion + 1;
						}


						foreach (fb_audit_log log in logList)
						{
							try
							{
								string oldValue = log.old_value;
								string newValue = log.new_value;
								string reamrks = log.remarks;
								if (!oldValue.isNullOrEmpty())
								{
									oldValue = oldValue.Replace(",", "^");
								}
								if (!newValue.isNullOrEmpty())
								{
									newValue = newValue.Replace(",", "^");
								}
								if (!reamrks.isNullOrEmpty())
								{
									reamrks = reamrks.Replace(",", "^");
								}

								sql = $@"INPUT INTO {logTableName}(account_no,menu_id,form_id,user_code,tdate,operation_name,app_id,
                                                            module,atype_code,branch_code,version_no,rid,
                                                            col_name,old_value,new_value,remarks) 
                                values('{log.account_no}','{log.menu_id}','{log.form_id}',{log.user_code},'{log.tdate.ToString("dd-MMM-yyyy")}','{log.operation_name.Replace("UPDATE", "UPD INTO")}','{log.app_id}',
                                        '{log.module}','{log.atype_code}','{log.branch_code}',{NewVersion},'{log.rid}',
                                        '{log.col_name}','{oldValue}','{newValue}','{reamrks}')";

								dt = sql.ExecuteNonQuery();
							}
							catch (Exception ex)
							{

							}
						}
					}


				}

			}
			catch (Exception exxx)
			{

			}
		}


		public static MySession GetSession(this string sessionKey)
		{
			MySession mSession = new MySession();
			string sessionValue = "";
			string SES_KEY = "";
			string SES_VALUE = "";
			string START_TIME = "";
			string EXPIRE_TIME = "";
			string APP_ID = "";
			DataTable dt = new DataTable();

			string sql = "";
			try
			{
				sql = $"SELECT SES_KEY,SES_VALUE,START_TIME,EXPIRE_TIME,APP_ID FROM FB_SESSION WHERE SES_KEY = '{sessionKey}'";
				dt = getDataTable(sql);


				if (dt != null && dt.Rows.Count > 0 && dt.Columns.Count > 0)
				{
					SES_KEY = Convert.ToString(dt.Rows[0]["SES_KEY"]);
					SES_VALUE = Convert.ToString(dt.Rows[0]["SES_VALUE"]);
					START_TIME = Convert.ToString(dt.Rows[0]["START_TIME"]);
					EXPIRE_TIME = Convert.ToString(dt.Rows[0]["EXPIRE_TIME"]);
					APP_ID = Convert.ToString(dt.Rows[0]["APP_ID"]);


					DateTime sTime = Convert.ToDateTime(START_TIME);
					DateTime eTime = Convert.ToDateTime(EXPIRE_TIME);

					if (eTime > DateTime.Now)
					{
						sessionValue = SES_VALUE;

						//DateTime new_eTime = DateTime.Now.AddMinutes(20);

						var SessionTime = FLUtil.getSettingsValue("SessionTable:SessionTimeOut");
						DateTime new_eTime = DateTime.Now.AddMinutes(20);
						if (!string.IsNullOrEmpty(SessionTime))
						{
							new_eTime = DateTime.Now.AddSeconds(Convert.ToDouble(SessionTime));
						}


						//sql = $@"UPD INTO FB_SESSION set EXPIRE_TIME = '{new_eTime}' WHERE SES_KEY = '{sessionKey}'";
						sql = $@"UPD INTO FB_SESSION set EXPIRE_TIME = '{new_eTime.ToString("dd-MMM-yyyy HH:mm:ss")}' WHERE SES_KEY = '{sessionKey}'";
						DataTable dttt = ExecuteNonQuery(sql);

					}
					else
					{
						try
						{
							sql = $@"INPUT INTO florabank_online.dbo.FB_SESSION_LOG(SES_KEY,SES_VALUE,START_TIME,EXPIRE_TIME,APP_ID,user_code,branch_code,ip_address,remarks)SELECT SES_KEY,SES_VALUE,START_TIME,EXPIRE_TIME,APP_ID,user_code,branch_code,ip_address,'Session Time Expired' FROM FB_SESSION WHERE SES_KEY ='{sessionKey}'";

							DataTable InserLog = ExecuteNonQuery(sql);

							sql = $@"DEL INTO FB_SESSION WHERE SES_KEY = '{sessionKey}'";
							DataTable detsession = ExecuteNonQuery(sql);
							sessionValue = "";
						}
						catch (Exception)
						{
						}
						sql = $@"DEL INTO FB_SESSION WHERE SES_KEY = '{sessionKey}'";
						DataTable dttt = ExecuteNonQuery(sql);
						sessionValue = "";
					}
				}


				if (!sessionValue.isNullOrEmpty())
				{
					mSession = JsonConvert.DeserializeObject<MySession>(sessionValue);
					if (mSession != null)
					{
						mSession.SES_KEY = SES_KEY;
					}

				}

			}
			catch (Exception ex)
			{
				sessionValue = "";
				mSession = new MySession();
			}
			finally
			{

			}




			return mSession;
		}


		//public static DataTable getDataTable(this SpExecute_Entity pObj)
		//{
		//	string log = "";
		//	string TF_CommonApiUrl_2 = "";
		//	string dmcApiUrl_2 = "";
		//	string DbAgentApiUrl_2 = "";
		//	DataTable dt = new DataTable();


		//	try
		//	{
		//		if ("TF_CommonApiUrl".getSettingsValue_Raw() == formSettings.TF_CommonApiUrl)
		//		{
		//			formSettings.PrimaryApiServerYN = "Y";
		//		}
		//		else
		//		{
		//			formSettings.PrimaryApiServerYN = "N";
		//			formSettings.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
		//			formSettings.ApiServerStatusMsg += $@" Secondary API server({formSettings.TF_CommonApiUrl}) has been Activated.";
		//		}

		//		dt = _getDataTable(pObj, "GetDt");
		//	}
		//	catch (Exception ex)
		//	{
		//		log = $@"FB_DB_Query>getDataTable>{ex.Message}";
		//		log.toWriteLog();

		//		try
		//		{
		//			string tf_common_api = formSettings.TF_CommonApiUrl.Get<string>();
		//			if (string.IsNullOrEmpty(tf_common_api))
		//			{
		//				//Not OK
		//				TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//				dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//				DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//				if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//				{
		//					log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//					log.toWriteLog();

		//					formSettings.PrimaryApiServerYN = "N";
		//					formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//					formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//					formSettings.dmcApiUrl = dmcApiUrl_2;
		//					formSettings.DbAgentApiUrl = DbAgentApiUrl_2;
		//					resetApiUrl();

		//					formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//					log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//					log.toWriteLog();

		//					//dt = _getDataTable(sql, "", "GetDt");
		//					dt = _getDataTable(pObj, "GetDt");
		//				}
		//				else
		//				{
		//					log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//					log.toWriteLog();

		//					//second URL not found
		//					throw ex;


		//				}
		//			}
		//			else
		//			{
		//				log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//Api is OK but through error
		//				throw ex;
		//			}
		//		}
		//		catch (Exception ex1)
		//		{
		//			//Primary API server is not OK

		//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({formSettings.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
		//			log.toWriteLog();

		//			TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
		//			dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
		//			DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

		//			if (!TF_CommonApiUrl_2.isNullOrEmpty())
		//			{

		//				formSettings.PrimaryApiServerYN = "N";
		//				formSettings.ApiServerStatusMsg = $@"Primary API Server({formSettings.TF_CommonApiUrl}) is Down !!! ";

		//				formSettings.TF_CommonApiUrl = TF_CommonApiUrl_2;
		//				formSettings.dmcApiUrl = dmcApiUrl_2;
		//				formSettings.DbAgentApiUrl = DbAgentApiUrl_2;

		//				resetApiUrl();

		//				formSettings.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

		//				log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
		//				log.toWriteLog();

		//				//dt = _getDataTable(sql, "", "GetDt");
		//				dt = _getDataTable(pObj, "GetDt");
		//			}
		//			else
		//			{
		//				log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
		//				log.toWriteLog();

		//				//second URL not found
		//				throw ex;


		//			}

		//		}
		//	}

		//	dt.TableName = "ReturnDT";
		//	return dt;

		//	/* commented by zaman at 08-02-2025
		//	DataTable dt = new DataTable();

		//	string apiUrl = "";
		//	apiUrl = formSettings.DbAgentApiUrl;//"DbAgentApiUrl".getApiUrl();
		//	if (apiUrl.isNullOrEmpty())
		//	{
		//		apiUrl = "TF_CommonApiUrl".getApiUrl();
		//	}
		//	apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
		//	dt = apiUrl.PostAsync<DataTable>(pObj);

		//	dt.TableName = "ReturnDT";
		//	return dt;
		//	*/
		//}
		public static DataTable getDataTable(this SpExecute_Entity pObj)
		{
			DataTable dt = new DataTable();
			string ApiMethodName = "GetDt";
			dt = _getDataTable(pObj, ApiMethodName);

			dt.TableName = "ReturnDT";
			return dt;

		}

		public static DMC_All_Class getApiResponse(this DMC_All_Class formInputObj, string MethodName)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string apiUrl = "";
			string log = "";
			string TF_CommonApiUrl_2 = "";
			string dmcApiUrl_2 = "";
			string DbAgentApiUrl_2 = "";

			try
			{
				if ("TF_CommonApiUrl".getSettingsValue_Raw() == _ConnectedUserList.TF_CommonApiUrl)
				{
					_ConnectedUserList.PrimaryApiServerYN = "Y";
				}
				else
				{
					_ConnectedUserList.PrimaryApiServerYN = "N";
					_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
					_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({_ConnectedUserList.TF_CommonApiUrl}) has been Activated.";
				}

				apiUrl = _ConnectedUserList.TF_CommonApiUrl;// "TF_CommonApiUrl".getApiUrl();
				apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
				rv = apiUrl.PostAsync<DMC_All_Class>(formInputObj);
			}
			catch (Exception ex)
			{
				log = $@"FB_DB_Query>getApiResponse>{ex.Message}";
				log.toWriteLog();

				string tf_common_api = "";

				try
				{
					tf_common_api = _ConnectedUserList.TF_CommonApiUrl.Get<string>();
				}
				catch (Exception exex)
				{
					tf_common_api = "";
				}

				if (string.IsNullOrEmpty(tf_common_api))
				{
					//Not OK
					try
					{
						TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
						dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
						DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

						if (!TF_CommonApiUrl_2.isNullOrEmpty())
						{
							log = $@"FB_DB_Query>getApiResponse>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
							log.toWriteLog();

							_ConnectedUserList.PrimaryApiServerYN = "N";
							_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

							_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
							_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
							_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
							resetApiUrl();

							_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

							log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
							log.toWriteLog();

							apiUrl = _ConnectedUserList.TF_CommonApiUrl;// "TF_CommonApiUrl".getApiUrl();
							apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
							rv = apiUrl.PostAsync<DMC_All_Class>(formInputObj);
						}
						

					}
					catch (Exception ex_1)
					{
						//throw ex_1; since its the same error, so top exception will return

						throw ex;
					}


					if (TF_CommonApiUrl_2.isNullOrEmpty())
					{
						log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//second URL not found
						throw ex;


					}


				}
				else
				{
					log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
					log.toWriteLog();

					//Api is OK but through error
					throw ex;
				}













				//try
				//{
				//	//string tf_common_api = _ConnectedUserList.TF_CommonApiUrl.Get<string>();
				//	if (string.IsNullOrEmpty(tf_common_api))
				//	{
				//		//Not OK
				//		TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//		dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//		DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//		if (!TF_CommonApiUrl_2.isNullOrEmpty())
				//		{
				//			log = $@"FB_DB_Query>getApiResponse>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
				//			log.toWriteLog();

				//			_ConnectedUserList.PrimaryApiServerYN = "N";
				//			_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

				//			_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//			_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//			_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
				//			resetApiUrl();

				//			_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

				//			log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
				//			log.toWriteLog();

				//			apiUrl = _ConnectedUserList.TF_CommonApiUrl;// "TF_CommonApiUrl".getApiUrl();
				//			apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
				//			rv = apiUrl.PostAsync<DMC_All_Class>(formInputObj);
				//		}
				//		else
				//		{
				//			log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//			log.toWriteLog();

				//			//second URL not found
				//			throw ex;


				//		}
				//	}
				//	else
				//	{
				//		log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//Api is OK but through error
				//		throw ex;
				//	}
				//}
				//catch (Exception ex1)
				//{
				//	//Primary API server is not OK

				//	log = $@"FB_DB_Query>getApiResponse>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
				//	log.toWriteLog();

				//	TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//	dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//	DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//	if (!TF_CommonApiUrl_2.isNullOrEmpty())
				//	{

				//		_ConnectedUserList.PrimaryApiServerYN = "N";
				//		_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

				//		_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//		_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//		_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;

				//		resetApiUrl();

				//		_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

				//		log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
				//		log.toWriteLog();

				//		apiUrl = _ConnectedUserList.TF_CommonApiUrl;// "TF_CommonApiUrl".getApiUrl();
				//		apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
				//		rv = apiUrl.PostAsync<DMC_All_Class>(formInputObj);
				//	}
				//	else
				//	{
				//		log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//second URL not found
				//		throw ex;


				//	}

				//}
			}


			return rv;

			/* commented by zaman at 08-02-2025
			DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = _ConnectedUserList.TF_CommonApiUrl;// "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
			rv = apiUrl.PostAsync<DMC_All_Class>(formInputObj);

			return rv;
			*/
		}

		public static DataTable getApiResponse_dt(this DMC_All_Class formInputObj, string MethodName)
		{
			DataTable dt = new DataTable();
			string apiUrl = "";
			string log = "";
			string TF_CommonApiUrl_2 = "";
			string dmcApiUrl_2 = "";
			string DbAgentApiUrl_2 = "";

			try
			{
				if ("TF_CommonApiUrl".getSettingsValue_Raw() == _ConnectedUserList.TF_CommonApiUrl)
				{
					_ConnectedUserList.PrimaryApiServerYN = "Y";
				}
				else
				{
					_ConnectedUserList.PrimaryApiServerYN = "N";
					_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
					_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({_ConnectedUserList.TF_CommonApiUrl}) has been Activated.";
				}

				apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
				apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
				dt = apiUrl.PostAsync<DataTable>(formInputObj);
			}
			catch (Exception ex)
			{
				log = $@"FB_DB_Query>getApiResponse_dt>{ex.Message}";
				log.toWriteLog();


				string tf_common_api = "";

				try
				{
					tf_common_api = _ConnectedUserList.TF_CommonApiUrl.Get<string>();
				}
				catch (Exception exex)
				{
					tf_common_api = "";
				}

				if (string.IsNullOrEmpty(tf_common_api))
				{
					//Not OK
					try
					{
						TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
						dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
						DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

						if (!TF_CommonApiUrl_2.isNullOrEmpty())
						{
							log = $@"FB_DB_Query>getApiResponse_dt>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
							log.toWriteLog();

							_ConnectedUserList.PrimaryApiServerYN = "N";
							_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

							_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
							_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
							_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
							resetApiUrl();

							_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

							log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
							log.toWriteLog();

							apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
							apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
							dt = apiUrl.PostAsync<DataTable>(formInputObj);
						}
					}
					catch (Exception ex_1)
					{

						//throw ex_1; since its the same error, so top exception will return

						throw ex;
					}


					if (TF_CommonApiUrl_2.isNullOrEmpty())
					{
						log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//second URL not found
						throw ex;
					}


				}
				else
				{
					log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
					log.toWriteLog();

					//Api is OK but through error
					throw ex;
				}












				//try
				//	{
				//	//string tf_common_api = _ConnectedUserList.TF_CommonApiUrl.Get<string>();
				//	if (string.IsNullOrEmpty(tf_common_api))
				//	{
				//		//Not OK
				//		TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//		dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//		DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//		if (!TF_CommonApiUrl_2.isNullOrEmpty())
				//		{
				//			log = $@"FB_DB_Query>getApiResponse_dt>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
				//			log.toWriteLog();

				//			_ConnectedUserList.PrimaryApiServerYN = "N";
				//			_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

				//			_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//			_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//			_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
				//			resetApiUrl();

				//			_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

				//			log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
				//			log.toWriteLog();

				//			apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
				//			apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
				//			dt = apiUrl.PostAsync<DataTable>(formInputObj);
				//		}
				//		else
				//		{
				//			log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//			log.toWriteLog();

				//			//second URL not found
				//			throw ex;


				//		}
				//	}
				//	else
				//	{
				//		log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//Api is OK but through error
				//		throw ex;
				//	}
				//}
				//catch (Exception ex1)
				//{
				//	//Primary API server is not OK

				//	log = $@"FB_DB_Query>getApiResponse_dt>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
				//	log.toWriteLog();

				//	TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//	dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//	DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//	if (!TF_CommonApiUrl_2.isNullOrEmpty())
				//	{

				//		_ConnectedUserList.PrimaryApiServerYN = "N";
				//		_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

				//		_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//		_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//		_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;

				//		resetApiUrl();

				//		_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

				//		log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
				//		log.toWriteLog();

				//		apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
				//		apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
				//		dt = apiUrl.PostAsync<DataTable>(formInputObj);
				//	}
				//	else
				//	{
				//		log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//second URL not found
				//		throw ex;


				//	}

				//}
			}




			dt.TableName = "ResponseTable";
			return dt;

			/* commented by zaman at 08-02-2025
			DataTable dt = new DataTable();
			string apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, MethodName);
			dt = apiUrl.PostAsync<DataTable>(formInputObj);
			dt.TableName = "ResponseTable";
			return dt;
			*/
		}

		public static DataTable getDataTable_DMC(this SpExecute_Entity pObj)
		{
			return pObj._getDataTable_DMC("GetDtBySql");

			/* commented by zaman at 16-02-2025
			DataTable dt = new DataTable();
			string apiUrl = "";
			string log = "";
			string TF_CommonApiUrl_2 = "";
			string dmcApiUrl_2 = "";
			string DbAgentApiUrl_2 = "";

			try
			{
				if ("TF_CommonApiUrl".getSettingsValue_Raw() == _ConnectedUserList.TF_CommonApiUrl)
				{
					_ConnectedUserList.PrimaryApiServerYN = "Y";
				}
				else
				{
					_ConnectedUserList.PrimaryApiServerYN = "N";
					_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
					_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({_ConnectedUserList.TF_CommonApiUrl}) has been Activated.";
				}

				apiUrl = _ConnectedUserList.dmcApiUrl;
				apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
				dt = apiUrl.PostAsync<DataTable>(pObj);
			}
			catch (Exception ex)
			{
				log = $@"FB_DB_Query>getApiResponse_dt>{ex.Message}";
				log.toWriteLog();

				try
				{
					string tf_common_api = _ConnectedUserList.TF_CommonApiUrl.Get<string>();
					if (string.IsNullOrEmpty(tf_common_api))
					{
						//Not OK
						TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
						dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
						DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

						if (!TF_CommonApiUrl_2.isNullOrEmpty())
						{
							log = $@"FB_DB_Query>getApiResponse_dt>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
							log.toWriteLog();

							_ConnectedUserList.PrimaryApiServerYN = "N";
							_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

							_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
							_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
							_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
							resetApiUrl();

							_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

							log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
							log.toWriteLog();

							apiUrl = _ConnectedUserList.dmcApiUrl;
							apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
							dt = apiUrl.PostAsync<DataTable>(pObj);
						}
						else
						{
							log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
							log.toWriteLog();

							//second URL not found
							throw ex;


						}
					}
					else
					{
						log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//Api is OK but through error
						throw ex;
					}
				}
				catch (Exception ex1)
				{
					//Primary API server is not OK

					log = $@"FB_DB_Query>getApiResponse_dt>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
					log.toWriteLog();

					TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
					dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
					DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

					if (!TF_CommonApiUrl_2.isNullOrEmpty())
					{

						_ConnectedUserList.PrimaryApiServerYN = "N";
						_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

						_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
						_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
						_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;

						resetApiUrl();

						_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

						log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
						log.toWriteLog();

						apiUrl = _ConnectedUserList.dmcApiUrl;
						apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDtBySql");
						dt = apiUrl.PostAsync<DataTable>(pObj);
					}
					else
					{
						log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//second URL not found
						throw ex;


					}

				}
			}




			dt.TableName = "ResponseTable";
			return dt;

			*/

		}


		public static FormMaster getFormMaster(this SpExecute_Entity pObj)
		{
			FormMaster fMaster = new FormMaster();

			string log = "";
			string TF_CommonApiUrl_2 = "";
			string dmcApiUrl_2 = "";
			string DbAgentApiUrl_2 = "";
			DataTable dt = new DataTable();
			string apiUrl = "";
			string ApiMethodName = "getFormMasterByFormID";

			try
			{
				if ("dmcApiUrl".getSettingsValue_Raw() == _ConnectedUserList.dmcApiUrl)
				{
					_ConnectedUserList.PrimaryApiServerYN = "Y";
				}
				else
				{
					_ConnectedUserList.PrimaryApiServerYN = "N";
					_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({"dmcApiUrl".getSettingsValue_Raw()}) is Down !!! ";
					_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({_ConnectedUserList.dmcApiUrl}) has been Activated.";
				}

				apiUrl = _ConnectedUserList.dmcApiUrl;
				if (apiUrl.isNullOrEmpty())
				{
					apiUrl = "dmcApiUrl".getSettingsValue();
				}
				apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				fMaster = apiUrl.PostAsync<FormMaster>(pObj);
			}
			catch (Exception ex)
			{
				log = $@"FB_DB_Query>getDataTable>{ex.Message}";
				log.toWriteLog();

				string dmc_api_url = "";
				try
				{
					dmc_api_url = _ConnectedUserList.dmcApiUrl.Get<string>();
				}
				catch (Exception exex)
				{
					dmc_api_url = "";
				}

				if (string.IsNullOrEmpty(dmc_api_url))
				{
					//Not OK
					try
					{
						//Not OK
						TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
						dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
						DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

						if (!dmcApiUrl_2.isNullOrEmpty())
						{
							log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down!!!. Switching to Seconddary API Server({dmcApiUrl_2})";
							log.toWriteLog();

							_ConnectedUserList.PrimaryApiServerYN = "N";
							_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down !!! ";

							_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
							_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
							_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
							resetApiUrl();

							_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({dmcApiUrl_2}) has been Activated.";

							log = $@" Secondary API server({dmcApiUrl_2}) has been Activated.";
							log.toWriteLog();


							apiUrl = _ConnectedUserList.dmcApiUrl;
							if (apiUrl.isNullOrEmpty())
							{
								apiUrl = "dmcApiUrl".getSettingsValue();
							}
							apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
							fMaster = apiUrl.PostAsync<FormMaster>(pObj);

						}
						
					}
					catch (Exception ex_1)
					{

						//throw ex_1; since its the same error, so top exception will return

						throw ex;
					}


					if (dmcApiUrl_2.isNullOrEmpty())
					{
						log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//second URL not found
						throw ex;
					}
				}
				else
				{
					log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
					log.toWriteLog();

					//Api is OK but through error
					throw ex;
				}






				//try
				//{
				//	//string dmc_api_url = _ConnectedUserList.dmcApiUrl.Get<string>();
				//	if (string.IsNullOrEmpty(dmc_api_url))
				//	{
				//		//Not OK
				//		TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//		dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//		DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//		if (!dmcApiUrl_2.isNullOrEmpty())
				//		{
				//			log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down!!!. Switching to Seconddary API Server({dmcApiUrl_2})";
				//			log.toWriteLog();

				//			_ConnectedUserList.PrimaryApiServerYN = "N";
				//			_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down !!! ";

				//			_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//			_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//			_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
				//			resetApiUrl();

				//			_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({dmcApiUrl_2}) has been Activated.";

				//			log = $@" Secondary API server({dmcApiUrl_2}) has been Activated.";
				//			log.toWriteLog();


				//			apiUrl = _ConnectedUserList.dmcApiUrl;
				//			if (apiUrl.isNullOrEmpty())
				//			{
				//				apiUrl = "dmcApiUrl".getSettingsValue();
				//			}
				//			apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				//			fMaster = apiUrl.PostAsync<FormMaster>(pObj);

				//		}
				//		else
				//		{
				//			log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//			log.toWriteLog();

				//			//second URL not found
				//			throw ex;


				//		}
				//	}
				//	else
				//	{
				//		log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//Api is OK but through error
				//		throw ex;
				//	}
				//}
				//catch (Exception ex1)
				//{
				//	//Primary API server is not OK

				//	log = $@"FB_DB_Query>getDataTable>    Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down!!!. Switching to Seconddary API Server({dmcApiUrl_2})";
				//	log.toWriteLog();

				//	TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
				//	dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
				//	DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

				//	if (!dmcApiUrl_2.isNullOrEmpty())
				//	{

				//		_ConnectedUserList.PrimaryApiServerYN = "N";
				//		_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.dmcApiUrl}) is Down !!! ";

				//		_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
				//		_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
				//		_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;

				//		resetApiUrl();

				//		_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({dmcApiUrl_2}) has been Activated.";

				//		log = $@" Secondary API server({dmcApiUrl_2}) has been Activated.";
				//		log.toWriteLog();

				//		apiUrl = _ConnectedUserList.dmcApiUrl;
				//		if (apiUrl.isNullOrEmpty())
				//		{
				//			apiUrl = "dmcApiUrl".getSettingsValue();
				//		}
				//		apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				//		fMaster = apiUrl.PostAsync<FormMaster>(pObj);

				//	}
				//	else
				//	{
				//		log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
				//		log.toWriteLog();

				//		//second URL not found
				//		throw ex;
				//	}

				//}
			}



			return fMaster;
		}


		public static DataSet _getDataSet(this SpExecute_Entity pObj, string ApiMethodName, [CallerMemberName] string methodName = "", [CallerFilePath] string classFilePath = "", [CallerLineNumber] int lineNumber = 0)
		{

			string log = "";
			string TF_CommonApiUrl_2 = "";
			string dmcApiUrl_2 = "";
			string DbAgentApiUrl_2 = "";
			//DataTable dt = new DataTable();
			DataSet ds = new DataSet();
			string apiUrl = "";

			if (ApiMethodName.isNullOrEmpty())
			{
				ApiMethodName = "GetDs";
			}

			try
			{
				if ("TF_CommonApiUrl".getSettingsValue_Raw() == _ConnectedUserList.TF_CommonApiUrl)
				{
					_ConnectedUserList.PrimaryApiServerYN = "Y";
				}
				else
				{
					_ConnectedUserList.PrimaryApiServerYN = "N";
					_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({"TF_CommonApiUrl".getSettingsValue_Raw()}) is Down !!! ";
					_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({_ConnectedUserList.TF_CommonApiUrl}) has been Activated.";
				}

				apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"DbAgentApiUrl".getApiUrl();
				if (apiUrl.isNullOrEmpty())
				{
					apiUrl = "TF_CommonApiUrl".getSettingsValue();
				}
				apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
				ds = apiUrl.PostAsync<DataSet>(pObj);

			}
			catch (Exception ex)
			{
				log = $@"FB_DB_Query>_getDataSet>{ex.Message}";
				log.toWriteLog();
				string tf_common_api = "";

				try
				{
					tf_common_api = _ConnectedUserList.TF_CommonApiUrl.Get<string>();
				}
				catch (Exception exex)
				{
					tf_common_api = "";
				}

				if (string.IsNullOrEmpty(tf_common_api))
				{
					//Not OK
					try
					{
						#region using secondary server
						TF_CommonApiUrl_2 = "TF_CommonApiUrl_2".getSettingsValue();
						dmcApiUrl_2 = "dmcApiUrl_2".getSettingsValue();
						DbAgentApiUrl_2 = "DbAgentApiUrl_2".getSettingsValue();

						if (!TF_CommonApiUrl_2.isNullOrEmpty())
						{
							log = $@"FB_DB_Query>_getDataSet>    Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down!!!. Switching to Seconddary API Server({TF_CommonApiUrl_2})";
							log.toWriteLog();

							_ConnectedUserList.PrimaryApiServerYN = "N";
							_ConnectedUserList.ApiServerStatusMsg = $@"Primary API Server({_ConnectedUserList.TF_CommonApiUrl}) is Down !!! ";

							_ConnectedUserList.TF_CommonApiUrl = TF_CommonApiUrl_2;
							_ConnectedUserList.dmcApiUrl = dmcApiUrl_2;
							_ConnectedUserList.DbAgentApiUrl = DbAgentApiUrl_2;
							resetApiUrl();

							_ConnectedUserList.ApiServerStatusMsg += $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";

							log = $@" Secondary API server({TF_CommonApiUrl_2}) has been Activated.";
							log.toWriteLog();



							apiUrl = _ConnectedUserList.TF_CommonApiUrl;//"DbAgentApiUrl".getApiUrl();
							if (apiUrl.isNullOrEmpty())
							{
								apiUrl = "TF_CommonApiUrl".getSettingsValue();
							}
							apiUrl = string.Format(@"{0}/{1}", apiUrl, ApiMethodName);
							ds = apiUrl.PostAsync<DataSet>(pObj);


						}

						#endregion using secondary server

					}
					catch (Exception ex_1)
					{
						//throw ex_1; since its the same error, so top exception will return

						throw ex;
					}


					if (TF_CommonApiUrl_2.isNullOrEmpty())
					{
						log = $@" Secondary API server information not found. Throwing Error As >>>  {ex.Message}";
						log.toWriteLog();

						//second URL not found
						throw ex;
					}



				}
				else
				{
					log = $@"Primary API Server is OK but Throwing Error As >>>  {ex.Message}";
					log.toWriteLog();

					//Api is OK but through error
					throw ex;
				}


			}






			return ds;

		}


		public static DataSet getDataSet(this string sql, [CallerMemberName] string methodName = "", [CallerFilePath] string classFilePath = "", [CallerLineNumber] int lineNumber = 0)
		{
			FormSettings formSettings = new FormSettings();
			try
			{
				if (_ConnectedUserList.ActiveProfilerYN == "Y")
				{
					formSettings = new FormSettings();
					int profileUserCode = _ConnectedUserList.Profiler_UserCode;
					var userInfo = _ConnectedUserList.Users.FirstOrDefault(r => r.user_code == profileUserCode);
					if (userInfo != null)
					{
						formSettings = userInfo.formSettings;
					}
				}
			}
			catch (Exception exxx)
			{
				//do nothing
				formSettings = new FormSettings();
			}


			DataSet ds = new DataSet();
			try
			{
				string ApiMethodName = "GetDs";
				SpExecute_Entity pObj = new SpExecute_Entity();
				pObj.sp_name = sql; pObj.formSettings = formSettings;
				pObj.app_db_name = "APP_DB".getSettingsValue();
				ds = _getDataSet(pObj, ApiMethodName, methodName, classFilePath, lineNumber);
			}
			catch (Exception ex)
			{
				throw ex;
			}

			return ds;

		}

	}
}
