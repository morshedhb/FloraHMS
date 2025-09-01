using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DMC_API.DataSource;
using FBUtility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TFEntity.DMC;
using BR.Common.DataService;
using System.Net.Http;
using System.Net;
using DMC_API.DataSource.Functions;
using TFEntity;
using TFDataService.Common;
using TFEntity.DataService;
using Microsoft.SqlServer.Server;
using System.Collections;
using DB_Objects;
using System.Runtime.InteropServices;

//using System.Net;

namespace DMC_API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class DMCController : ControllerBase
	{
		//CommonDataService cd = new CommonDataService(formSettings);

		FormSettings formSettings { get; set; } = new FormSettings();

		[HttpGet("[action]")]
		[HttpGet("[action]/{app_id}")]
		public string SessionConnectionString(string app_id)
		{
			string rv = "";

			try
			{
				CommonDataService cd = new CommonDataService(formSettings);
				rv = cd.getSessionConString(app_id);
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}





		[HttpPost("[action]")]
		public List<string> TestAPIMethod([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			List<string> rvList = new List<string>();

			string query = pObj.sp_name;

			try
			{
				rvList.Add(query);
				rvList.Add(query);

			}
			catch (Exception ex)
			{
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "TestAPIMethod";
				new CommonDataService(formSettings).InsertError2DB(err);
				throw ex;
			}

			return rvList;
		}






		[HttpGet]
		public string Get()
		{
			return "DMC API Connection Successfully.";
		}




		[HttpGet("[action]/{query}")]//action = method name
		public DataTable GetDataTable_SQL(string query)
		{
			DataTable dt = new DataTable();

			try
			{
				/*
                DbAgent db = DBCon.GetCon("ConStr");
                dt = db.GetDataTable(query);
                */

				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}


				CommonDataService cd = new CommonDataService(formSettings);

				dt = cd.ReturnDataTableBySQL(query, DMC_DB);


			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(query, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = query;
				err.error_msg = ex.Message;
				err.remarks = "GetDataTable_SQL of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				//throw ex;
				dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);

			}

			dt.TableName = "rvDT";
			return dt;
		}


		[HttpPost("[action]")]
		public DataTable GetDtBySql([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			DataTable dt = new DataTable();

			string query = pObj.sp_name;

			try
			{
				dt = new CommonDataService(formSettings).ReturnDataTableBySQL(query, pObj.app_db_name);

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = query;
				err.error_msg = ex.Message;
				err.remarks = "GetDtBySql of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				//throw ex;
				dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);

			}

			dt.TableName = "ReturnDT";
			return dt;
		}









		[HttpPost("[action]")]
		public DataTable GetDtBySql_Ext([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			//Not Using anymore
			DataTable dt = new DataTable();
			string app_db_name = pObj.app_db_name;

			string query = pObj.sp_name;

			try
			{
				//dt = new CommonDataService(formSettings).ReturnDataTableBySQL(query);
				Ext_Class ext = new Ext_Class();
				dt = ext.GetDataTable_SQL(query, app_db_name);

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetDtBySql_Ext";
				new CommonDataService(formSettings).InsertError2DB(err);


				dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);
				//throw ex;
			}

			dt.TableName = "ReturnDT";
			return dt;
		}



		[HttpPost("[action]")]
		public DataTable GetDtBySp_Ext([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			DataTable dt = new DataTable();
			string app_db_name = pObj.app_db_name;

			try
			{
				Ext_Class ext = new Ext_Class();
				dt = ext.GetDataTable(pObj.sp_name, pObj.pDic, app_db_name);

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetDtBySp_Ext of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				//throw ex;
				dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);

			}

			dt.TableName = "ReturnDT";
			return dt;
		}



		[HttpGet("[action]/{query}")]//action = method name
		public int GetInt_SQL(string query)
		{
			int rv = 0;

			try
			{
				//DbAgent db = DBCon.GetCon("ConStr");

				//rv = db.ExecuteNonQueryReturnNoOfRow(query);

				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}


				CommonDataService cd = new CommonDataService(formSettings);
				rv = cd.ReturnIntBySQL(query, DMC_DB);



			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(query, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = query;
				err.error_msg = ex.Message;
				err.remarks = "GetInt_SQL of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}

			return rv;
		}



		//[HttpGet("[action]/{query}")]//action = method name
		//public int GetInt_SQL_Ext(string query)
		//{
		//    int rv = 0;

		//    try
		//    {

		//        Ext_Class cd = new Ext_Class();
		//        rv = cd.GetInt_SQL(query);



		//    }
		//    catch (Exception ex)
		//    {
		//        throw ex;
		//    }

		//    return rv;
		//}





		[HttpPost("[action]")]
		public int ExecuteNonQueryReturnInt([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			int rv = 0;
			string app_db_name = pObj.app_db_name;

			try
			{
				CommonDataService cd = new CommonDataService(formSettings);
				rv = cd.ReturnIntBySQL(pObj.sp_name, app_db_name);
			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "ExecuteNonQueryReturnInt of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}

			return rv;
		}

		[HttpPost("[action]")]
		public int ExecuteNonQueryReturnInt_Ext([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			int rv = 0;
			string app_db_name = pObj.app_db_name;

			try
			{
				Ext_Class cd = new Ext_Class();
				rv = cd.GetInt_SQL(pObj.sp_name, app_db_name);
			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "ExecuteNonQueryReturnInt_Ext of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}

			return rv;
		}


		[HttpPost("[action]")]
		public object GetScalerUrl_Ext([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			object rv = new object();
			string app_db_name = pObj.app_db_name;

			try
			{
				Ext_Class cd = new Ext_Class();
				rv = cd.GetScalerUrl_Ext(pObj.sp_name, app_db_name);
			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetScalerUrl_Ext of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}

			return rv;
		}






		[HttpGet("[action]/{FormID}/{UserID}")]
		public DataTable GetDataTable_wsp_getFormParameters(string FormID, string UserID)
		{
			DataTable dt = new DataTable();

			try
			{
				Dictionary<string, object> p = new Dictionary<string, object>();
				p.Add("@FormID", FormID);
				p.Add("@userId", UserID);


				/* commented by zaman at 21-Jan-2024

                CommonDataService cd = new CommonDataService(formSettings);


                string sql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", "wsp_getFormParameters".toUpper());

                DataTable tDt = cd.ReturnDataTableBySQL(sql, "SeegmaHMS");
                if (tDt != null && tDt.Rows.Count > 0)
                {
                    dt = new wsp_getFormParameters().Execute(p);
                }
                else
                {
                    dt = cd.GetDataTable("wsp_getFormParameters", p, "SeegmaHMS");
                }
                */



				dt = new wsp_getFormParameters().Execute(p);


			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB($@"GetDataTable_wsp_getFormParameters with form id ({FormID})", ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = $@"GetDataTable_wsp_getFormParameters with form id ({FormID})";
				err.error_msg = ex.Message;
				err.remarks = "GetDataTable_wsp_getFormParameters of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);


				//throw ex;
				dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);

			}

			dt.TableName = "rvDT";
			return dt;
		}

		[HttpGet("[action]/{FormID}/{UserID}")]
		public DataTable GetDataTable_wsp_getFormParameters4Input(string FormID, string UserID)
		{
			DataTable dt = new DataTable();

			try
			{
				Dictionary<string, object> p = new Dictionary<string, object>();
				p.Add("@FormID", FormID);
				p.Add("@userId", UserID);


				/* commented by zaman at 21-Jan-2024
                CommonDataService cd = new CommonDataService(formSettings);

                string sql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", "wsp_getFormParameters4Input".toUpper());

                DataTable tDt = cd.ReturnDataTableBySQL(sql, "SeegmaHMS");
                if (tDt != null && tDt.Rows.Count > 0)
                {
                    dt = new wsp_getFormParameters4Input().Execute(p);
                }
                else
                {
                    dt = cd.GetDataTable("wsp_getFormParameters4Input", p, "SeegmaHMS");
                }
                */



				dt = new wsp_getFormParameters4Input().Execute(p);

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB($@"GetDataTable_wsp_getFormParameters4Input with form id ({FormID})", ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = $@"GetDataTable_wsp_getFormParameters4Input with form id ({FormID})";
				err.error_msg = ex.Message;
				err.remarks = "GetDataTable_wsp_getFormParameters4Input of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);


				//throw ex;
				dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);

			}

			dt.TableName = "rvDT";
			return dt;
		}

		[HttpGet("[action]/{FormID}/{RID}/{userCode}/{tDate}/{ActionType}")]
		public DataTable GetDataTable_sp_Delete_FormParam(string FormID, string RID, string userCode, string tDate, string ActionType)
		{

			DataTable dt = new DataTable();

			try
			{

				Dictionary<string, object> param = new Dictionary<string, object>();
				param.Add("@FormID", FormID);
				param.Add("@RID", RID);
				param.Add("@userCode", userCode);
				param.Add("@tDate", tDate);
				param.Add("@ActionType", ActionType);


				CommonDataService cd = new CommonDataService(formSettings);

				string sql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", "sp_Delete_FormParam".toUpper());

				DataTable tDt = cd.ReturnDataTableBySQL(sql, "SeegmaHMS");
				if (tDt != null && tDt.Rows.Count > 0)
				{
					dt = new sp_Delete_FormParam().Execute(param);
				}
				else
				{
					dt = cd.GetDataTable("sp_Delete_FormParam", param, "SeegmaHMS");
				}

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB($@"GetDataTable_sp_Delete_FormParam with form id ({FormID})", ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = $@"GetDataTable_sp_Delete_FormParam with form id ({FormID})";
				err.error_msg = ex.Message;
				err.remarks = "GetDataTable_sp_Delete_FormParam of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				//throw ex;
				dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);

			}

			dt.TableName = "rvDT";
			return dt;
		}

		[HttpGet("[action]/{FormId}")]//action = method name
		public List<FieldValues> GetFieldValuesList(string FormId)
		{
			List<FieldValues> rvList = new List<FieldValues>();

			List<FieldValues> TemprvList = new List<FieldValues>();

			try
			{
				//DbAgent db = DBCon.GetCon("ConStr");                

				DataTable dt = new DataTable();
				Ext_Class ext = new Ext_Class();
				DataTable dt1 = new DataTable();

				string sql = string.Format(@"SELECT * FROM FormFieldValues WHERE FormID = '{0}' ", FormId);

				CommonDataService cd = new CommonDataService(formSettings);
				dt = cd.ReturnDataTableBySQL(sql, "SeegmaHMS");



				sql = $@"exec dwsp_getLocalFieldValues '{FormId}'";
				DataTable dt_Local = ext.GetDataTable_SQL(sql, "SeegmaHMS");

				if (dt.hasRow())
				{
					if (dt_Local.hasRow())
					{
						foreach (DataRow dr in dt_Local.Rows)
						{
							DataRow[] drs = dt.Select($@"RID = '{dr["RID"]}'");
							if (drs.Length > 0)
							{
								drs[0]["ValueSource"] = dr["ValueSource"];
								drs[0]["Value_Type"] = dr["Value_Type"];
							}
							else
							{
								dt.ImportRow(dr);
							}
						}
					}
				}
				else
				{
					foreach (DataRow dr in dt_Local.Rows)
					{
						dt.ImportRow(dr);
					}
				}




				if (dt.hasRow())
				{
					rvList = dt.ToConvetList<FieldValues>();
				}






				if (dt.hasRow())
				{
					foreach (DataRow dr in dt.Rows)
					{
						string RID = dr["RID"].toString();
						string sqlForValue = dr["ValueSource"].toString();
						string Value_Type = dr["Value_Type"].toString();


						if (Value_Type == "STATIC")
						{
							dt1 = new DataTable();

							Dictionary<string, object> pDic = new Dictionary<string, object>();
							pDic.Add("@RowData", sqlForValue);
							pDic.Add("@Delimeter1", "~");
							pDic.Add("@Delimeter2", "#");

							dt1 = new fn_InnerSplitString().Execute(pDic);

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
							ext = new Ext_Class();

							if (sqlForValue.Contains("{0}"))
							{
								//string pSql = string.Format(@"select * from Form_DDFill_Parameters where RID = '{0}'", RID);

							}
							else
							{
								dt1 = ext.GetDataTable_SQL(sqlForValue, "SeegmaHMS");
							}
						}


						TemprvList = dt1.ToConvetList<FieldValues>();
						foreach (var p in TemprvList)
						{
							p.RID = dr["RID"].toString();
							//p.FormID = dr["FormID"].toString();
							//p.FieldIndex = dr["FieldIndex"].toInt32();
							p.ValueSource = dr["ValueSource"].toString();
						}

						rvList.AddRange(TemprvList);
					}

				}



			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB($@"GetFieldValuesList with form id ({FormId})", ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = $@"GetFieldValuesList with form id ({FormId})";
				err.error_msg = ex.Message;
				err.remarks = "GetFieldValuesList of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);


				throw ex;
			}

			return rvList;
		}


		[HttpGet("[action]/{query1}/{query2}")]
		public string ExecuteSQL_WithTran_2(string query1, string query2)
		{
			string rv = "";
			int InsertCount = 0;
			DbAgent db = DBCon.GetCon("ConStr");
			try
			{
				db.BeginTransaction();
				if (query1.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query1);
				}
				if (query2.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query2);
				}

				db.CommitTransaction();
				rv = string.Format(@"{0} Rows inserted. operation Successfull.", InsertCount);

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB($@"{query1} ============= and      ========  {query2}", ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = $@"{query1} ============= and      ========  {query2}";
				err.error_msg = ex.Message;
				err.remarks = "ExecuteSQL_WithTran_2 of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				rv = ex.Message;
				db.RollBack();
				throw ex;
			}

			return rv;
		}


		[HttpGet("[action]/{query1}/{query2}/{query3}")]
		public string ExecuteSQL_WithTran_3(string query1, string query2, string query3)
		{
			string rv = "";
			int InsertCount = 0;
			DbAgent db = DBCon.GetCon("ConStr");
			try
			{
				db.BeginTransaction();
				if (query1.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query1);
				}
				if (query2.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query2);
				}
				if (query3.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query3);
				}

				db.CommitTransaction();
				rv = string.Format(@"{0} Rows inserted. operation Successfull.", InsertCount);

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB($@"{query1} ============= and      ========  {query2} ===============  and ============ {query3}", ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = $@"{query1} ============= and      ========  {query2} ===============  and ============ {query3}";
				err.error_msg = ex.Message;
				err.remarks = "ExecuteSQL_WithTran_3 of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				rv = ex.Message;
				db.RollBack();
				throw ex;
			}

			return rv;
		}


		[HttpGet("[action]/{query1}/{query2}/{query3}/{query4}")]
		public string ExecuteSQL_WithTran_4(string query1, string query2, string query3, string query4)
		{
			string rv = "";
			int InsertCount = 0;
			DbAgent db = DBCon.GetCon("ConStr");
			try
			{
				db.BeginTransaction();
				if (query1.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query1);
				}
				if (query2.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query2);
				}
				if (query3.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query3);
				}
				if (query4.isNullOrEmpty())
				{
					InsertCount = db.ExecuteNonQueryReturnNoOfRow(query4);
				}

				db.CommitTransaction();
				rv = string.Format(@"{0} Rows inserted. operation Successfull.", InsertCount);

			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB($@"{query1} ============= and      ========  {query2} ===============  and ============ {query3} and ============ {query4}", ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = $@"{query1} ============= and      ========  {query2} ===============  and ============ {query3} and ============ {query4}";
				err.error_msg = ex.Message;
				err.remarks = "ExecuteSQL_WithTran_4 of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				rv = ex.Message;
				db.RollBack();
				throw ex;
			}

			return rv;
		}





		private DataTable getDataTable(string sql, string dbName)
		{
			DataTable dt = new DataTable();

			string query = sql;

			try
			{
				dt = new CommonDataService(formSettings).ReturnDataTableBySQL(query, dbName);

			}
			catch (Exception ex)
			{
				//throw ex;
				//new CommonDataService(formSettings).InsertError2DB(sql, ex.Message, "");

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = sql;
				err.error_msg = ex.Message;
				err.remarks = "getDataTable of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				dt = new DataTable();
			}

			dt.TableName = "ReturnDT";
			return dt;
		}


		[HttpPost("[action]")]
		public FormMaster getFormMasterByFormID([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;
			string FormID = pObj.sp_name;
			FormMaster f = new FormMaster();
			FormMaster fx_f = new FormMaster();
			DataSet ds = new DataSet();
			DataTable dt = new DataTable();
			string ExtentionFormYN = "N";
			string dbName = "APP_DB".getSettingsValue();
			string DatabaseType = "DatabaseType".getSettingsValue();

			string sql = string.Format(@"SELECT * FROM wv_FormMstr WHERE FormID = '{0}' ", FormID);


			try
			{
				dt = getDataTable(sql, dbName);


				if (dt.hasRow())
				{
					f = dt.ToConvetList<FormMaster>()[0];
					f.ExtentionFormYN = "N";
				}


				sql = $@"SELECT * FROM FX_FormMstr WHERE FormID = '{FormID}'";
				dt = getDataTable(sql, dbName);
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
						f.lc_type_code = fx_f.lc_type_code;
						f.charge_voucher_opType = fx_f.charge_voucher_opType;
						f.margin_voucher_opType = fx_f.margin_voucher_opType;
						f.Copy_Btn_VisibleYN = fx_f.Copy_Btn_VisibleYN;
						f.reportYN = fx_f.reportYN;
					}
					else
					{
						f = fx_f;
					}


				}


				//@formid VARCHAR(10)

				if (f.FormID.isNullOrEmpty())
				{
					return f;
				}



				/*
				sql = $@"exec dwsp_get_Hold_Button_ShowYN '{FormID}'";
				dt = getDataTable(sql, dbName);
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
				dt = getDataTable(sql, dbName);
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
				*/


				//commented at 21-05-2023
				//sql = $@"SELECT 
				//            (SELECT para_value FROM FX_Common_parameter WHERE para_group = 'SECOND_CON' AND para_id = '{FormID + "_2NDCON"}') SecondConYN,
				//            (SELECT Temp_file_name_rid FROM FX_Form_TempFile_Name_RID WHERE Form_Id = '{FormID}') Temp_file_name_rid,
				//            (SELECT TOP 1 Meta_Value FROM dbo.Form_Meta_Info WHERE Meta_ID = '{FormID}' AND Meta_Key = 'FORM_COPY_EVENT') CopyEvent
				//            FROM dual";

				sql = $@"SELECT 
		                          (SELECT para_value FROM FX_Common_parameter WHERE para_group = 'SECOND_CON' AND para_id = '{FormID + "_2NDCON"}') SecondConYN,
		                          (SELECT Temp_file_name_rid FROM FX_Form_TempFile_Name_RID WHERE Form_Id = '{FormID}') Temp_file_name_rid
		                          FROM dual";

				dt = getDataTable(sql, dbName);
				if (dt.hasRow())
				{
					string SecondConYN = dt.Rows[0]["SecondConYN"].toString();
					string Temp_file_name_rid = dt.Rows[0]["Temp_file_name_rid"].toString();
					//string CopyEvent = dt.Rows[0]["CopyEvent"].toString();

					#region SecondConnectionYN
					if (SecondConYN.isNullOrEmpty())
					{
						f.SecondConnectionYN = "N";
					}
					else
					{
						f.SecondConnectionYN = SecondConYN;
					}
					#endregion

					#region ShowHoldButtonYN
					if (Temp_file_name_rid.isNullOrEmpty())
					{
						f.ShowHoldButtonYN = "N";
					}
					else
					{
						f.ShowHoldButtonYN = Temp_file_name_rid;
					}
					#endregion

					//#region CopyEvent
					//if (CopyEvent.isNullOrEmpty())
					//{
					//    f.CopyEvent = "";
					//}
					//else
					//{
					//    f.CopyEvent = CopyEvent;
					//}
					//#endregion


				}

				try
				{
					//this block inside try/catch because, is meta_info table does not exist in oracle then no errow will raise
					sql = $@"SELECT Meta_Value FROM Form_Meta_Info WHERE Meta_ID = '{FormID}' AND Meta_Key = 'FORM_COPY_EVENT'";
					dt = getDataTable(sql, dbName);
					if (dt.hasRow())
					{
						string CopyEvent = dt.Rows[0]["Meta_Value"].toString();

						#region CopyEvent
						if (CopyEvent.isNullOrEmpty())
						{
							f.CopyEvent = "";
						}
						else
						{
							f.CopyEvent = CopyEvent;
						}
						#endregion
					}
				}
				catch (Exception exxx)
				{
					//no need to throw exception
					app_error_log_entity err = new app_error_log_entity();
					err.query_text = sql;
					err.error_msg = exxx.Message;
					err.remarks = "getFormMasterByFormID of DMC controller";
					new CommonDataService(formSettings).InsertError2DB(err);

				}


			}
			catch (Exception ex)
			{
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "getFormMasterByFormID of DMC controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				f = new FormMaster();
			}


			return f;

		}



		//[HttpPost("[action]")]
		//public FormMaster getFormMasterByFormID([FromBody] SpExecute_Entity pObj)
		//{
		//	string FormID = pObj.sp_name;
		//	FormMaster fMaster = new FormMaster();
		//	//FormMaster fx_f = new FormMaster();
		//	FX_FormMstr fx_f = new FX_FormMstr();
		//	DataSet ds = new DataSet();
		//	DataTable dt = new DataTable();
		//	string ExtentionFormYN = "N";
		//	string dbName = "APP_DB".getSettingsValue();
		//	string DatabaseType = "DatabaseType".getSettingsValue();

		//	string sql = string.Format(@"SELECT * FROM wv_FormMstr WHERE FormID = '{0}' ", FormID);


		//	try
		//	{
		//		string APPID = "APPID".getSettingsValue();
		//		bool a = APPID.doCache_FormMstr();
		//		fMaster = FormID.getFormMaster();
		//		f.ExtentionFormYN = "N";



		//		a = APPID.doCache_FX_FormMstr();
		//		fx_f = FormID.getFX_FormMstr();

		//		if (f != null && !f.FormID.isNullOrEmpty())
		//		{
		//			if (fx_f != null)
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
		//		a = APPID.doCache_FX_Common_parameter();
		//		var fxCommonParam = $@"{FormID + "_2NDCON"}".getFX_Common_parameter();
		//		if (fxCommonParam != null)
		//		{
		//			SecondConYN = fxCommonParam.para_value;
		//		}

		//		string Temp_file_name_rid = "";
		//		a = APPID.doCache_FX_Form_TempFile_Name_RID();
		//		var getFX_Form_TempFile_Name_RID = FormID.getFX_Form_TempFile_Name_RID();
		//		if(getFX_Form_TempFile_Name_RID != null)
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
		//			a = APPID.doCache_Form_Meta_Info();
		//			var getForm_Meta_Info = FormID.getForm_Meta_Info("FORM_COPY_EVENT");
		//			if(getForm_Meta_Info != null)
		//			{
		//				CopyEvent = getForm_Meta_Info.Meta_Value;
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
		//			err.query_text = sql;
		//			err.error_msg = exxx.Message;
		//			err.remarks = "getFormMasterByFormID of DMC controller";
		//			new CommonDataService(formSettings).InsertError2DB(err);

		//		}


		//	}
		//	catch (Exception ex)
		//	{
		//		//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, "");
		//		app_error_log_entity err = new app_error_log_entity();
		//		err.query_text = pObj.sp_name;
		//		err.error_msg = ex.Message;
		//		err.remarks = "getFormMasterByFormID of DMC controller";
		//		new CommonDataService(formSettings).InsertError2DB(err);

		//		fMaster = new FormMaster();
		//	}


		//	return fMaster;

		//}


		[HttpGet("getSettings")]
		public string getSettings(string keyValue)
		{
			string rvStr = "";
			rvStr = keyValue.getSettingsValue();
			return rvStr;
		}
	}
}
