using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using BR.Common.DataService;
using FBUtility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TFDataService.Common;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;


using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using TFDataService;
using static OfficeOpenXml.ExcelErrorValue;
using System.Collections;
using TFEntity.DMC.Voucher;
//using FBUtility_Ext;
using FB_DB_Query;
using DB_Objects.SP;
using TFEntity.FxTransactions;
using DB_Objects.SP.TRN;
using static TFEntity.All_Interface;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Engineering;
using Microsoft.Extensions.Configuration;

namespace TFCommon_API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TF_CommonController : ControllerBase
	{

		public FormSettings formSettings { get; set; } = new FormSettings();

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

				string log = $@"TF_CommonController>SessionConnectionString>{ex.Message}";
				log.toWriteLog();
				//new CommonDataService(formSettings).InsertError2DB(app_id, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = app_id;
				err.error_msg = ex.Message;
				err.remarks = "SessionConnectionString method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				rv = "";
			}

			return rv;
		}


		[HttpPost("[action]")]
		public DataTable TestAPIMethod([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;
			DataTable dt = new DataTable();

			string query = pObj.sp_name;

			try
			{

				dt.Columns.Add("rv");
				DataRow dr = dt.NewRow();
				dr["rv"] = query;
				dt.Rows.Add(dr);

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>TestAPIMethod>{ex.Message}";
				log.toWriteLog();
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "TestAPIMethod method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}

			dt.TableName = "ReturnDT";
			return dt;
		}



		[HttpGet]
		public string Get()
		{
			return "TF Common API Connection Successfully.";
		}







		//[HttpGet("[action]/{query}")]
		//public DataTable GetDataTable_SQL(string query)
		//{
		//    DataTable dt = new DataTable();

		//    try
		//    {
		//        CommonDataService cd = new CommonDataService(formSettings);

		//        dt = cd.ReturnDataTableBySQL(query);

		//    }
		//    catch (Exception ex)
		//    {
		//        throw ex;
		//    }

		//    dt.TableName = "rvDT";
		//    return dt;
		//}


		//[HttpGet("[action]/{sql}")]
		//public object ReturnObjectBySQL(string sql)
		//{
		//    object obj = new object();
		//    try
		//    {
		//        obj = new CommonDataService(formSettings).ReturnObjectBySQL(sql);
		//    }
		//    catch (Exception ex)
		//    {
		//        throw ex;
		//    }
		//    return obj;
		//}



		//[HttpGet("[action]/{sql}")]
		//public int ReturnIntBySQL(string sql)
		//{
		//    int obj = 0;
		//    try
		//    {
		//        obj = new CommonDataService(formSettings).ReturnIntBySQL(sql);
		//    }
		//    catch (Exception ex)
		//    {
		//        throw ex;
		//    }
		//    return obj;
		//}



		[HttpPost("[action]")]
		public List<ReturnValue> ExecuteSP([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			string spName = pObj.sp_name;
			Dictionary<string, object> p = pObj.pDic;
			Dictionary<string, string> parems = new Dictionary<string, string>();
			foreach (var k in p)
			{
				parems.Add(k.Key, k.Value.toString());
			}

			List<ReturnValue> rv = new List<ReturnValue>();
			try
			{
				rv = new CommonDataService(formSettings).ExecuteSP(spName, parems, pObj.app_db_name);
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>ExecuteSP>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "ExecuteSP method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				throw ex;
			}
			return rv;
		}



		[HttpPost("[action]")]
		public DataTable GetDataTableBySQL([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			DataTable dt = new DataTable();

			string query = pObj.sp_name;
			Dictionary<string, object> p = pObj.pDic;
			Dictionary<string, string> param = new Dictionary<string, string>();
			foreach (var k in p)
			{
				param.Add(k.Key, k.Value.toString());
			}


			//string query, Dictionary< string, string> param

			try
			{
				dt = new CommonDataService(formSettings).GetDataTableBySQL(query, param, pObj.app_db_name);

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>GetDataTableBySQL>{ex.Message}";
				log.toWriteLog();
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetDataTableBySQL method of TF common controller";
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
		public DataTable GetDt([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			DataTable dt = new DataTable();

			string query = pObj.sp_name;



			if (query == "All DB Profile Files")
			{
				dt.Columns.Add("fileNameText");
				dt.Columns.Add("fileNameValue");

				string appPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
				string path = Path.Combine(appPath, "DB_Profile" + DateTime.Now.Year.ToString());

				DirectoryInfo d = new DirectoryInfo(path);
				FileInfo[] Files = d.GetFiles("*.log");

				foreach (FileInfo file in Files)
				{
					DataRow dr = dt.NewRow();
					dr["fileNameText"] = file.Name;
					dr["fileNameValue"] = file.Name;
					dt.Rows.Add(dr);
				}

				dt.TableName = "ReturnDT";
				return dt;
			}
			else if (query.StartsWith("GET_FILE"))
			{
				string[] queryPart = query.Split(" ");
				string fileName = queryPart[1];


				//String destinationPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), fileName);
				//var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");


				string appPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
				string path = Path.Combine(appPath, "DB_Profile" + DateTime.Now.Year.ToString());

				if (Directory.Exists(path))
				{
					string fullPath = Path.Combine(path, fileName);

					byte[] bytes = System.IO.File.ReadAllBytes(fullPath);
					string file = Convert.ToBase64String(bytes);

					dt.Columns.Add("FileContent");
					DataRow dr = dt.NewRow();
					dr[0] = file;
					dt.Rows.Add(dr);

				}

				dt.TableName = "ReturnDT";
				return dt;
			}





			try
			{
				dt = new CommonDataService(formSettings).ReturnDataTableBySQL(query, pObj.app_db_name);

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>GetDt>{ex.Message}";
				log.toWriteLog();

				//throw ex;
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetDt method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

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
		public DataTable GetDt_FromOutputVariable([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			DataTable dt = new DataTable();

			string query = pObj.sp_name;

			try
			{
				dt = new CommonDataService(formSettings).ReturnDataTableBySQL_FromOutputVariable(query, pObj.app_db_name);

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>GetDt_FromOutputVariable>{ex.Message}";
				log.toWriteLog();
				//throw ex;
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetDt_FromOutputVariable method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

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
		public DataTable GetDataTable([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			DataTable dt = new DataTable();

			string spName = pObj.sp_name;
			Dictionary<string, object> param = pObj.pDic;

			try
			{
				dt = new CommonDataService(formSettings).GetDataTable(spName, param, pObj.app_db_name);
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>GetDataTable>{ex.Message}";
				log.toWriteLog();
				//throw ex;
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetDataTable method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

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
		public DataTable ExecuteNonQuery([FromBody] SpExecute_Entity pObj)
		{
			formSettings = pObj.formSettings;

			DataTable dt = new DataTable();
			dt.Columns.Add("vCode");
			dt.Columns.Add("vMsg");
			dt.Columns.Add("No_of_Rows");

			string sql = pObj.sp_name;

			try
			{
				DataRow dr = dt.NewRow();
				int a = new CommonDataService(formSettings).ReturnIntBySQL(sql, pObj.app_db_name);
				if (a > 0)
				{
					dr["vCode"] = "1";
					dr["vMsg"] = "Operation Successfull";
					dr["No_of_Rows"] = a;
					dt.Rows.Add(dr);
				}
				else
				{
					dr["vCode"] = "0";
					dr["vMsg"] = "Operation Failed";
					dr["No_of_Rows"] = 0;
					dt.Rows.Add(dr);
				}
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>ExecuteNonQuery>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "ExecuteNonQuery method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				//throw ex;
				DataRow dr = dt.NewRow();
				dr["vCode"] = "-1";
				dr["vMsg"] = ex.Message;
				dr["No_of_Rows"] = 0;
				dt.Rows.Add(dr);

			}

			dt.TableName = "ReturnDT";
			return dt;
		}




		[HttpPost("[action]")]
		public async Task<DMC_All_Class> DoSave([FromBody] DMC_All_Class frm)
		{
			//DMC_All_Class rv = new DMC_All_Class();
			string upd_del_rv = "";
			try
			{
				FormOperationExecution frmExe = new FormOperationExecution();

				if (frm.OperationName == "DOFIND")
				{
					List<string> rvStrList = frmExe.doFind(frm);
					frm.DoFind_ReturnMessageList = rvStrList;
				}
				else
				{
					string rvStr = frmExe.doSave(frm);
					upd_del_rv = rvStr;
					frm.RetrunMessageAfterSAVEOperation = rvStr;
				}

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>DoSave>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(frm.FormID, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = frm.FormID;
				err.error_msg = ex.Message;
				err.remarks = "DoSave method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				string exMessageWithTrace = "";
				string exMessage = "";
				if (ex.InnerException != null)
				{
					exMessageWithTrace = $@"{ex.Message}  >>  {ex.InnerException.Message} >> {ex.InnerException.StackTrace}";
					exMessage = $@"{ex.Message}  >>  {ex.InnerException.Message}";
				}
				else
				{
					exMessageWithTrace = ex.Message;
					exMessage = ex.Message;
				}
				exMessage = exMessage.Replace(":", ">=");
				frm.fMaster.AddConsoleLog($@"{frm.OperationName} Error From API: {exMessageWithTrace}.");
				frm.RetrunMessageAfterSAVEOperation = exMessage;
				frm.vCode = "-1";
				frm.vMsg = exMessage;

				//throw ex;//commented at 31-08-2023
			}

			return frm;

		}


		[HttpPost("[action]")]
		public DataTable DoAuth([FromBody] DMC_All_Class frm)
		{
			//This method will use for both Authorize and UnAuthorize

			DataTable rvDt = new DataTable();

			try
			{
				FormOperationExecution frmExe = new FormOperationExecution();
				rvDt = frmExe.doAuth(frm);
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>DoAuth>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(frm.FormID, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = frm.FormID;
				err.error_msg = ex.Message;
				err.remarks = "DoAuth method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				rvDt = new DataTable();
				rvDt.Columns.Add("ErrorCode");
				rvDt.Columns.Add("ErrorMessage");
				DataRow dr = rvDt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				rvDt.Rows.Add(dr);

				string exMessageWithTrace = "";
				string exMessage = "";
				if (ex.InnerException != null)
				{
					exMessageWithTrace = $@"{ex.Message}  >>  {ex.InnerException.Message} >> {ex.InnerException.StackTrace}";
					exMessage = $@"{ex.Message}  >>  {ex.InnerException.Message}";
				}
				else
				{
					exMessageWithTrace = ex.Message;
					exMessage = ex.Message;
				}
				exMessage = exMessage.Replace(":", ">=");
				frm.fMaster.AddConsoleLog($@"{frm.OperationName} Error From API: {exMessageWithTrace}.");
				frm.RetrunMessageAfterSAVEOperation = exMessage;
				frm.vCode = "-1";
				frm.vMsg = exMessage;

			}

			rvDt.TableName = "AuthResponseTable";
			return rvDt;

		}


		[HttpPost("[action]")]
		public async Task<DMC_All_Class> DoAuth_FromEntryScreen([FromBody] DMC_All_Class frm)
		{
			try
			{
				frm.Auth_rvDt = DoAuth(frm);
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>DoAuth_FromEntryScreen>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(frm.FormID, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = frm.FormID;
				err.error_msg = ex.Message;
				err.remarks = "DoAuth_FromEntryScreen method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				string exMessageWithTrace = "";
				string exMessage = "";
				if (ex.InnerException != null)
				{
					exMessageWithTrace = $@"{ex.Message}  >>  {ex.InnerException.Message} >> {ex.InnerException.StackTrace}";
					exMessage = $@"{ex.Message}  >>  {ex.InnerException.Message}";
				}
				else
				{
					exMessageWithTrace = ex.Message;
					exMessage = ex.Message;
				}
				exMessage = exMessage.Replace(":", ">=");
				frm.fMaster.AddConsoleLog($@"{frm.OperationName} Error From API: {exMessageWithTrace}.");
				frm.RetrunMessageAfterSAVEOperation = exMessage;
				frm.vCode = "-1";
				frm.vMsg = exMessage;

				//throw ex;//commented at 31-08-2023
			}

			return frm;

		}



		[HttpPost("[action]")]
		public DMC_All_Class DoLossFocus([FromBody] DMC_All_Class frm)
		{
			DMC_All_Class rv = new DMC_All_Class();
			try
			{
				FormOperationExecution frmExe = new FormOperationExecution();
				//rv = frmExe.DoLossFocus(frm);//commented at 23-07-2023
				frm = frmExe.DoLossFocus(frm);

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>DoLossFocus>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(frm.FormID, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = frm.FormID;
				err.error_msg = ex.Message;
				err.remarks = "DoLossFocus method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);


				string exMessageWithTrace = "";
				string exMessage = "";
				if (ex.InnerException != null)
				{
					exMessageWithTrace = $@"{ex.Message}  >>  {ex.InnerException.Message} >> {ex.InnerException.StackTrace}";
					exMessage = $@"{ex.Message}  >>  {ex.InnerException.Message}";
				}
				else
				{
					exMessageWithTrace = ex.Message;
					exMessage = ex.Message;
				}
				exMessage = exMessage.Replace(":", ">=");
				frm.fMaster.AddConsoleLog($@"{frm.OperationName} Error From API: {exMessageWithTrace}.");
				frm.RetrunMessageAfterSAVEOperation = exMessage;
				frm.vCode = "-1";
				frm.vMsg = exMessage;

				//throw ex;//commented at 31-08-2023
			}

			//return rv;//commented at 23-07-2023
			return frm;

		}



		[HttpPost("[action]")]
		public DMC_All_Class DoModifyApply([FromBody] DMC_All_Class frm)
		{
			//DMC_All_Class rv = new DMC_All_Class();
			string rvStr = "";
			string app_db = "APP_DB".getSettingsValue();
			DbAgent db = DBCon.GetCon("ConStr", app_db, frm.fMaster.formSettings);
			string vCode = "0";
			string vMsg = "";
			DataTable dt = new DataTable();

			try
			{
				db.BeginTransaction();

				string sql = "";
				string modifyHead = "";
				string Ref_colName = frm.Fields_List.FirstOrDefault(r => r.Ref_Field_YN == "Y").tbl_col_name;

				string refNo = string.Join("~", frm.Fields_List.Where(p => p.Ref_Field_YN == "Y").Select(x => x.FieldValue));

				//string batch_no = $@"{frm.mSession.CurrentUser.user_code}-{DateTime.Now.ToString("ddMMyyHHmmss")}";
				string batch_no = "";

				string branch_code = frm.mSession.generalInfo.branch_code;


				foreach (FormFields f in frm.Fields_List)
				{
					if (frm.Fields_List.Any(r => r.Ref_Field_YN == "Y" && r.TBL_NAME == f.TBL_NAME))
					{
						Ref_colName = frm.Fields_List.FirstOrDefault(r => r.Ref_Field_YN == "Y" && r.TBL_NAME == f.TBL_NAME).tbl_col_name;

						refNo = string.Join("~", frm.Fields_List.Where(p => p.Ref_Field_YN == "Y" && p.TBL_NAME == f.TBL_NAME).Select(x => x.FieldValue));
					}

					//applicant_bank_code~fe_lc_open_cash~lc_no
					//modifyHead = "";
					//vCode = "1";
					//vMsg = "";
					dt = new DataTable();
					// f.FieldValue !="-1" check dropdown value not entry whoich not selected.
					if (f.for_ModifyYN == "Y" && f.enableYN == "Y" && f.FieldValue != f.old_value && f.FieldValue != "-1")
					{
						#region commented
						/*
                        modifyHead = $@"{f.tbl_col_name}~{f.TBL_NAME}~{Ref_colName}";

                        sql = $@"exec dwsp_Save_Data_Modify '{f.Modify_Module}','{frm.Edit_RID}','{modifyHead}','{f.FieldValue}','{f.old_value}','{frm.mSession.ServerDate.ToString("mm-MMM-yyyy")}','User Modification From Module Screen',{frm.mSession.CurrentUser.user_code},'{DateTime.Now.ToString("dd-MMM-yyyy")}',NULL,'{DateTime.Now.ToString("dd-MMM-yyyy")}'";
                        dt = new FX_Data().getDt(db, sql);
                        if (dt.hasRow())
                        {
                            vCode = dt.Rows[0]["vCode"].toString();
                            vMsg = dt.Rows[0]["vMsg"].toString();
                        }
                        else
                        {
                            db.RollBack();
                            rvStr = "Save Operation does not return anything. Operation Failed";
                            frm.RetrunMessageAfterSAVEOperation = rvStr;
                            return frm;
                        }

                        if(vCode == "1")
                        {
                            //do nothing... go for next..
                            rvStr = vMsg;
                        }
                        else
                        {
                            db.RollBack();
                            rvStr = vMsg;
                            frm.RetrunMessageAfterSAVEOperation = rvStr;
                            return frm;
                        }
                        */
						#endregion

						batch_no = $@"{frm.mSession.CurrentUser.user_code}-{DateTime.Now.ToString("ddMMyyHHmmss")}";


						if (f.FieldDataType.toUpper().In("DATE", "DATETIME", "TIMESTAMP"))
						{
							sql = $@"INPUT INTO FX_Reg_Edit_Log(module,ref_no,head,value,oldValue,tdate,remarks,userCode,
                            passYN,Table_Name,Table_Ref_Col_Name,batch_no,app_id,branch_code )
                            VALUES ('{f.Modify_Module}','{refNo}','{f.tbl_col_name}','{f.FieldDateValue.ToString("dd-MMM-yyyy")}',
                                        '{f.old_value}', '{frm.mSession.ServerDate.ToString("dd-MMM-yyyy")}',
                                        'User Modification From Module Screen',{frm.mSession.CurrentUser.user_code},
                                        'N','{f.TBL_NAME}','{Ref_colName}','{batch_no}','BY_USER','{branch_code}'
                                    )";
						}
						else
						{
							sql = $@"INPUT INTO FX_Reg_Edit_Log(module,ref_no,head,value,oldValue,tdate,remarks,userCode,
                            passYN,Table_Name,Table_Ref_Col_Name,batch_no,app_id,branch_code )
                            VALUES ('{f.Modify_Module}','{refNo}','{f.tbl_col_name}','{f.FieldValue}',
                                        '{f.old_value}', '{frm.mSession.ServerDate.ToString("dd-MMM-yyyy")}',
                                        'User Modification From Module Screen',{frm.mSession.CurrentUser.user_code},
                                        'N','{f.TBL_NAME}','{Ref_colName}','{batch_no}','BY_USER','{branch_code}'
                                    )";
						}

						int a = new FX_Data().executeNonQuery(db, sql);

						if (a > 0)
						{
							//do nothing... go for next..
							vCode = "1";
						}
						else
						{
							db.RollBack();
							rvStr = $@"Insertion failed for the head ({f.tbl_col_name}) with value ({f.FieldValue})";
							frm.RetrunMessageAfterSAVEOperation = rvStr;
							return frm;

						}


					}
				}


				if (vCode == "1")
				{
					db.CommitTransaction();
					rvStr = $@"1~Operation Successfull. Reference batch No >> {batch_no}";
					frm.RetrunMessageAfterSAVEOperation = rvStr;
				}
				else
				{
					db.RollBack();
					frm.RetrunMessageAfterSAVEOperation = rvStr + ". Opeartion RollBacked !!";
				}

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>DoModifyApply>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				db.RollBack();
				frm.RetrunMessageAfterSAVEOperation = ex.Message;
				//new CommonDataService(formSettings).InsertError2DB(frm.FormID, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = frm.FormID;
				err.error_msg = ex.Message;
				err.remarks = "DoModifyApply method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				string exMessageWithTrace = "";
				string exMessage = "";
				if (ex.InnerException != null)
				{
					exMessageWithTrace = $@"{ex.Message}  >>  {ex.InnerException.Message} >> {ex.InnerException.StackTrace}";
					exMessage = $@"{ex.Message}  >>  {ex.InnerException.Message}";
				}
				else
				{
					exMessageWithTrace = ex.Message;
					exMessage = ex.Message;
				}
				exMessage = exMessage.Replace(":", ">=");
				frm.fMaster.AddConsoleLog($@"{frm.OperationName} Error From API: {exMessageWithTrace}.");
				frm.RetrunMessageAfterSAVEOperation = exMessage;
				frm.vCode = "-1";
				frm.vMsg = exMessage;


			}

			return frm;

		}


		[HttpPost("[action]")]
		public string InsertError2DB([FromBody] app_error_log_entity err_log)
		{
			string rv = "";

			rv = new CommonDataService(formSettings).InsertError2DB(err_log);

			return rv;
		}

		[HttpPost("[action]")]
		public DMC_All_Class DoVoucher([FromBody] DMC_All_Class frm)
		{
			try
			{
				FormOperationExecution frmExe = new FormOperationExecution();
				frm = frmExe.doVoucher(frm);
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>DoVoucher>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(frm.FormID, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = frm.FormID;
				err.error_msg = ex.Message;
				err.remarks = "DoSave method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				string exMessageWithTrace = "";
				string exMessage = "";
				if (ex.InnerException != null)
				{
					exMessageWithTrace = $@"{ex.Message}  >>  {ex.InnerException.Message} >> {ex.InnerException.StackTrace}";
					exMessage = $@"{ex.Message}  >>  {ex.InnerException.Message}";
				}
				else
				{
					exMessageWithTrace = ex.Message;
					exMessage = ex.Message;
				}
				exMessage = exMessage.Replace(":", ">=");
				frm.fMaster.AddConsoleLog($@"{frm.OperationName} Error From API: {exMessageWithTrace}.");
				frm.RetrunMessageAfterSAVEOperation = exMessage;
				frm.vCode = "-1";
				frm.vMsg = exMessage;

				//throw ex;//commented at 31-08-2023

			}

			return frm;

		}


		[HttpPost("[action]")]
		public DMC_All_Class DoOtherEvent([FromBody] DMC_All_Class frm)
		{
			try
			{
				if (frm.OperationName.In("LOAD_DROPDOWN"))
				{
					FormOperationExecution frmExe = new FormOperationExecution();
					frm = frmExe.LoadDropDown(frm);
				}
				else
				{
					FormOperationExecution frmExe = new FormOperationExecution();
					frm = frmExe.doOtherEvent(frm);
				}
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>DoOtherEvent>{ex.Message}";
				log.toWriteLog();

				//new CommonDataService(formSettings).InsertError2DB(frm.FormID, ex.Message, "");
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = frm.FormID;
				err.error_msg = ex.Message;
				err.remarks = "DoSave method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				string exMessageWithTrace = "";
				string exMessage = "";
				if (ex.InnerException != null)
				{
					exMessageWithTrace = $@"{ex.Message}  >>  {ex.InnerException.Message} >> {ex.InnerException.StackTrace}";
					exMessage = $@"{ex.Message}  >>  {ex.InnerException.Message}";
				}
				else
				{
					exMessageWithTrace = ex.Message;
					exMessage = ex.Message;
				}
				exMessage = exMessage.Replace(":", ">=");
				frm.fMaster.AddConsoleLog($@"{frm.OperationName} Error From API: {exMessageWithTrace}.");
				frm.RetrunMessageAfterSAVEOperation = exMessage;
				frm.vCode = "-1";
				frm.vMsg = exMessage;

				//throw ex;//commented at 31-08-2023

			}

			return frm;

		}

		[HttpPost("[action]")]
		public DataTable checkUserPermission([FromBody] CheckUserPermission_Entity chkUser)
		{
			DataTable rvDt = new DataTable();
			string databaseType = "SQL";
			string sql = "";
			string APPID = "";
			string app_db_name = "";
			try
			{
				databaseType = "DatabaseType".getSettingsValue();
				APPID = "APPID".getSettingsValue();
				app_db_name = "APP_DB".getSettingsValue();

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
					sql = $@"exec dwsp_chk_usr_frm_permission {chkUser.mSession.CurrentUser.user_code},'{chkUser.FormID}'";
					rvDt = new CommonDataService(formSettings).ReturnDataTableBySQL(sql, app_db_name);
				}
				else
				{
					dwsp_chk_usr_frm_permission sp = new dwsp_chk_usr_frm_permission();
					rvDt = sp.GetDt(chkUser.mSession.CurrentUser.user_code, chkUser.FormID);
				}

			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>checkUserPermission>{ex.Message}";
				log.toWriteLog();

				app_error_log_entity err = new app_error_log_entity();
				err.query_text = APPID;
				err.error_msg = ex.Message;
				err.remarks = $@"Db Agent Controller checkUserPermission Method with FormId {chkUser.FormID} and userCode >> {chkUser.mSession.CurrentUser.user_code}";
				string rv = new CommonDataService(formSettings).InsertError2DB(err);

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


		[HttpPost("[action]")]
		public DataTable doTF_Trn([FromBody] Voucher_Common_Entity trnObj)
		{
			DataTable rvDt = new DataTable();
			try
			{
				rvDt = new doTF_Trn().Execute_TRN(trnObj);
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>doTF_Trn>{ex.Message}";
				log.toWriteLog();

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

		[HttpGet("getSettings")]
		public string getSettings(string keyValue)
		{
			string rvStr = "";
			rvStr = keyValue.getSettingsValue();
			return rvStr;
		}


		[HttpPost("[action]")]
		public DataSet GetDs([FromBody] SpExecute_Entity pObj)
		{
			//Added by zaman at 31-Aug-2025 

			formSettings = pObj.formSettings;
			string query = pObj.sp_name;
			DataSet ds = new DataSet();

			try
			{
				ds = new CommonDataService(formSettings).getDataSet(query, pObj.app_db_name);
			}
			catch (Exception ex)
			{
				string log = $@"TF_CommonController>GetDs>{ex.Message}";
				log.toWriteLog();

				//throw ex;
				//new CommonDataService(formSettings).InsertError2DB(pObj.sp_name, ex.Message, pObj.app_db_name);
				app_error_log_entity err = new app_error_log_entity();
				err.query_text = pObj.sp_name;
				err.error_msg = ex.Message;
				err.remarks = "GetDs method of TF common controller";
				new CommonDataService(formSettings).InsertError2DB(err);

				ds = new DataSet();
				DataTable dt = new DataTable();
				dt.Columns.Add("ErrorCode");
				dt.Columns.Add("ErrorMessage");
				DataRow dr = dt.NewRow();
				dr["ErrorCode"] = "-1";
				dr["ErrorMessage"] = ex.Message;
				dt.Rows.Add(dr);
				dt.TableName = "ErrorDt";
				ds.Tables.Add(dt);
			}

			return ds;
		}


	}
}
