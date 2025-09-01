using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TF_Common_Logics;
using TFDataService;
using TFEntity.DataService;
using TFEntity.DMC;
using TFEntity;

namespace Local_Dev_Logics
{
	public class LocalField_Service_ForLocalForm
	{
		string DMC_DB = "";
		string APP_DB = "";
		public LocalField_Service_ForLocalForm()
		{
			DMC_DB = FLUtil.getSettingsValue("DMC_DB");
			APP_DB = FLUtil.getSettingsValue("APP_DB");
		}
		public DataTable getDt(string sql)
		{
			DataTable rvDt = new DataTable();
			FX_Data db = new FX_Data();

			try
			{
				rvDt = db.getDt(sql);
			}
			catch (Exception ex)
			{
				throw ex;
			}

			return rvDt;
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


		private DataTable getDataTable_Ext(string sql)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity(); 
			DataTable dt = new DataTable();


			apiUrl = "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
			pObj = new SpExecute_Entity(); 
			pObj.sp_name = sql; //pObj.formSettings = fMaster.formSettings;
			dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


			return dt;
		}

		public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
			string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
			string rv = "";
			string returnMsg = "";
			var dbCon = DBCon.GetCon("ConStr", fMaster.formSettings);
			FX_Data db = new FX_Data(fMaster.formSettings);

			string vRef_Id = "";


			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();

			DataTable dt = new DataTable();


			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string db_Name = "";
			string SelectDB_sql = "";
			int a = 0;




			try
			{
				dbCon.BeginTransaction();

				SelectDB_sql = $@"use {APP_DB};";//db_Name //APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);

				string forFormID = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD1").FieldValue;
				sql = $@"SELECT app_db_name FROM FX_FormMstr WHERE FormID = '{forFormID}'";
				db_Name = sql.getValue();

				if (db_Name.isNullOrEmpty())
				{
					rv = "Invalid value of app_db_name in FX_FormMstr table";
					dbCon.RollBack();
					return rv;
				}



				//List<FormFields> allFields = new DMC_Service().GetAllFieldsWithDefaultValues(fMaster, fParameters, mSession);
				#region Value Initilized

				string ColName = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD12").FieldValue;
				string TBL_NAME = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD30").FieldValue;
				//string tbl_col_name = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD35").FieldValue;
				string FieldDataType = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD6").FieldValue;
				string FieldDataTypeLength = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD7").FieldValue;
				string LengthAfterDecimal = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD8").FieldValue;

				string userCode = mSession.CurrentUser.user_code.toString();
				DateTime tdate = mSession.ServerDate;
				string tdate_string = tdate.ToString("dd-MMM-yyyy");

				#endregion



				if (FieldDataType.isNullOrEmpty())
				{
					rv = $@"Field Data Type should not be left blank";
					dbCon.RollBack();
					return rv;
				}

				if (FieldDataType.toUpper().NotIn("VARCHAR", "NUMERIC", "DATETIME"))
				{
					rv = $@"Invalid Field Data Type({FieldDataType}).";
					dbCon.RollBack();
					return rv;
				}

				if (FieldDataType.toUpper().In("VARCHAR", "NUMERIC"))
				{
					if (FieldDataTypeLength.isNullOrEmpty() || FieldDataTypeLength.toInt32() <= 0)
					{
						rv = $@"Invalid Data Type Length({FieldDataTypeLength})";
						dbCon.RollBack();
						return rv;
					}
				}

				if (FieldDataType.toUpper().In("NUMERIC"))
				{
					if (LengthAfterDecimal.isNullOrEmpty() || LengthAfterDecimal.toInt32() < 0)
					{
						rv = $@"Invalid Data Type Length after Decimal({LengthAfterDecimal})";
						dbCon.RollBack();
						return rv;
					}
				}


				string vCode_saveField = "";
				string vMsg_saveField = "";
				string new_RID_SaveField = "";

				string queryValue = fxCom.getQuery_SP("dwsp_save_New_FX_Field_ForLocalForm", fMaster, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession);
				sql = string.Format(@"exec {0} {1}", "dwsp_save_New_FX_Field_ForLocalForm", queryValue);
				dt = db.getDt(dbCon, sql);

				if (dt.hasRow())
				{
					vCode_saveField = dt.Rows[0]["vCode"].toString();
					vMsg_saveField = dt.Rows[0]["vMsg"].toString();
					if (vCode_saveField == "1")
					{
						new_RID_SaveField = dt.Rows[0]["New_RID"].toString();
						vRef_Id = dt.Rows[0]["vRef_Id"].toString();
					}

				}
				else
				{
					rv = "Local Field Save Operation does not returning anything. Operation Failed";
					dbCon.RollBack();
					return rv;
				}


				if (vCode_saveField == "1")
				{
					returnMsg = $@"{vMsg_saveField} >> New RID:{new_RID_SaveField}";
				}
				else
				{
					rv = vMsg_saveField;
					dbCon.RollBack();
					return rv;

				}



				string vCode_alterTable = "";
				string vMsg_alterTable = "";


				SelectDB_sql = $@"use {db_Name};";//db_Name //APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);


				if (FieldDataType.toUpper() == "DATETIME")
				{
					sql = $@"ALT INTO table {TBL_NAME} add {ColName} {FieldDataType} null";
				}
				else if (FieldDataType.toUpper().In("NUMERIC"))
				{
					sql = $@"ALT INTO table {TBL_NAME} add {ColName} {FieldDataType}({FieldDataTypeLength},{LengthAfterDecimal}) null";
				}
				else if (FieldDataType.toUpper().In("VARCHAR"))
				{
					sql = $@"ALT INTO table {TBL_NAME} add {ColName} {FieldDataType}({FieldDataTypeLength}) null";
				}
				else
				{
					rv = $@"Invalid DataType({FieldDataType.toUpper()}). Operation Failed ";
					dbCon.RollBack();
					return rv;
				}


				a = db.executeNonQuery(dbCon, sql);//alter table for new columns






				// LocalJob
				#region Local Job

				//string localJob_vMsg = db.ExecuteLocalJob(vRef_Id, dbCon, fMaster, "SAVE", mSession);//commented by
				string localJob_vMsg = db.ExecuteLocalJob(vRef_Id, dbCon, fMaster, "SAVE", mSession, fParameters, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo);
				if (!string.IsNullOrEmpty(localJob_vMsg))
				{
					string[] vMsg_array = localJob_vMsg.Split("~");
					string localjob_vCode = "";
					string localjob_vMsg = "";

					if (vMsg_array.Length > 0)
					{
						if (vMsg_array.Length < 2)
						{
							rv = "Local Job return message should have two parts with a separator.";
							dbCon.RollBack();
							return rv;
						}
						else
						{
							localjob_vCode = vMsg_array[0];
							localjob_vMsg = vMsg_array[1];
						}
					}
					else
					{
						rv = "Local Job does not retrun anything. Syntext Error";
						dbCon.RollBack();
						return rv;
					}



					if (localjob_vCode != "1")
					{
						rv = localjob_vMsg;
						dbCon.RollBack();
						return rv;
					}
					else
					{
						// do noting...
					}

				}
				#endregion Local Job


				dbCon.CommitTransaction();
				rv = $@"1~ {returnMsg}";
				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");
			}
			catch (Exception ex)
			{
				dbCon.RollBack();
				rv = ex.Message;
			}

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
						var a = fParameters.FirstOrDefault(r => r.ColName.toUpper() == dc.ColumnName.toUpper());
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

		public string DoUpdate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
		   string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");

			string rv = "";

			string sql = "";
			var dbCon = DBCon.GetCon("ConStr", fMaster.formSettings);
			FX_Data db = new FX_Data(fMaster.formSettings);

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";

			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string db_Name = "";
			string SelectDB_sql = "";
			int a = 0;



			try
			{


				SelectDB_sql = $@"use {APP_DB};";//db_Name //APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);

				string forFormID = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD1").FieldValue;
				sql = $@"SELECT app_db_name FROM FX_FormMstr WHERE FormID = '{forFormID}'";
				db_Name = sql.getValue();

				if (db_Name.isNullOrEmpty())
				{
					rv = "Invalid value of app_db_name in FX_FormMstr table";
					dbCon.RollBack();
					return rv;
				}





				string rid = fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD0").FieldValue;
				int FieldIndex = fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD2").FieldValue.toInt32();
				string formId = fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD1").FieldValue;
				string colName = fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD12").FieldValue;
				string NewSessionToken = fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD10").FieldValue;


				sql = $@"SELECT RID FROM FX_FormFields WHERE RID = '{rid}'";
				string chkRid = sql.getValue();
				if (string.IsNullOrEmpty(chkRid))
				{
					rv = $@"0~RID ({rid}) not found to update.";
					return rv;
				}




				sql = $@"SELECT RID FROM FX_FormFields WHERE FormID = '{formId}'";
				string chkFormId = sql.getValue();
				if (string.IsNullOrEmpty(chkFormId))
				{
					rv = $@"0~Invalid Local Form ID";
					return rv;
				}
				sql = $@"SELECT ColName FROM FX_FormFields WHERE RID = '{rid}'";
				string chkColName = sql.getValue();
				if (chkColName != colName)
				{
					rv = $@"0~You can not update Local Form column name.";
					return rv;
				}

				if (NewSessionToken == "-1")
				{
					fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD10").FieldValue = "";
				}

				dbCon.BeginTransaction();

				string where_clause = $@"RID='{Edit_RID}'";

				sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, fMaster.TblName, where_clause);
				if (string.IsNullOrEmpty(sql))
				{
					rv = $@"0~No Update Found!";
					dbCon.RollBack();
					return rv;
				}
				//dt = sql.ExecuteNonQuery(APP_DB);
				int res = db.executeNonQuery(dbCon, sql);
				if (res == 1)
				{
					rv = $@"1~Update operation Successful.";
				}
				else
				{
					rv = $@"0~Update operation does not return anything";
					dbCon.RollBack();
					return rv;
				}

				if (FieldIndex < 700)
				{
					sql = $@"UPD INTO FX_FormFields SET ColName  = '{colName}' WHERE RID = '{rid}'";
					res = db.executeNonQuery(dbCon, sql);
					if (res != 1)
					{
						dbCon.RollBack();
						return rv;
					}
				}



				dbCon.CommitTransaction();
				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

			}
			catch (Exception ex)
			{
				rv = ex.Message;
				dbCon.RollBack();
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

			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string db_Name = "";
			string SelectDB_sql = "";
			int a = 0;



			try
			{

				SelectDB_sql = $@"use {APP_DB};";//db_Name //APP_DB
				SelectDB_sql.ExecuteNonQuery();

				string forFormID = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD1").FieldValue;
				sql = $@"SELECT app_db_name FROM FX_FormMstr WHERE FormID = '{forFormID}'";
				db_Name = sql.getValue();

				if (db_Name.isNullOrEmpty())
				{
					rv = "Invalid value of app_db_name in FX_FormMstr table";
					return rv;
				}



				string rid = fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD0").FieldValue;
				int FieldIndex = fParameters.FirstOrDefault(x => x.RID == "ADDUDFFLD2").FieldValue.toInt32();
				string ColName = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD12").FieldValue;
				string TBL_NAME = fParameters.FirstOrDefault(r => r.RID == "ADDUDFFLD30").FieldValue;
				if (FieldIndex > 700)
				{
					rv = $@"0~Only Local fields is allowed to modify using this screen.";
					return rv;
				}
				sql = $@"SELECT RID FROM FX_FormFields WHERE RID = '{rid}'";
				string chkRid = sql.getValue();
				if (string.IsNullOrEmpty(chkRid))
				{
					rv = $@"0~RID ({rid}) not found to Delete.";
					return rv;
				}
				//if (rid.StartsWith("UDF"))
				//{
				//	rv = $@"0~User Define Form Field is not allowed to modify using this screen.";
				//	return rv;
				//}

				sql = $@"DEL INTO FX_FormFields WHERE RID = '{Ref_RID}'";
				dt = sql.ExecuteNonQuery();
				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

					if (vCode == "1")
					{
						rv = $@"1~Delete Successfully";




						try
						{

							sql = $@"use {db_Name}; ALT INTO table {TBL_NAME} DRP INTO column {ColName}";
							sql.ExecuteNonQuery();
						}
						catch (Exception ex)
						{
							//no throw
						}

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
