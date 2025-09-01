using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using FBUtility;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;
using TFDataService;
using TF_Common_Logics;



namespace Local_Dev_Logics
{
	public class NewForm_Service
	{



		//public string saveNewForm(string FormID, string Module, string FormName, int Status, string AppType, int sortOrder, string TblName, int NumberOfColumns,
		//            string Save_Btn_VisibleYN, string Update_Btn_VisibleYN, string Delete_Btn_VisibleYN, string reportYN, DataTable fFieldInfo_Dt, MySession mSession)
		public string saveNewForm(NewLocalForm_Entity nForm, DataTable fFieldInfo_Dt, MySession mSession)
		{

			if (nForm.reportYN == "Y")
			{
				return SaveNewReport(nForm, fFieldInfo_Dt, mSession);
			}


			string rv = "";
			string returnMsg = "";
			var dbCon = DBCon.GetCon("ConStr");
			FX_Data db = new FX_Data();
			int a = 0;
			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();
			string newformID = "";
			DataTable dt = new DataTable();

			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string db_Name = nForm.DB_Name;
			string SelectDB_sql = "";


			try
			{
				dbCon.BeginTransaction();

				//string aFormID = "UDF_" + nForm.FormID;
				string aFormID = nForm.FormID;



				SelectDB_sql = $@"use {APP_DB};";//db_Name
				a = db.executeNonQuery(dbCon, SelectDB_sql);




				sql = $@"DEL INTO FX_FormFields where FormID = '{aFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_FormMstr where FormID = '{aFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_FormFieldValues where FormID = '{aFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_FormTrigger where FormID = '{aFormID}'";
				a = db.executeNonQuery(dbCon, sql);


				string vCode_fmaster = "";
				string vMsg_fmaster = "";


				sql = $@"exec dwsp_save_NewForm_Local '{nForm.FormID}','{nForm.Module}','{nForm.FormName}',{nForm.Status},'{nForm.AppType}',{nForm.sortOrder},'{nForm.TblName}',
                        {nForm.NumberOfColumns},'{nForm.Save_Btn_VisibleYN}','{nForm.Update_Btn_VisibleYN}','{nForm.Delete_Btn_VisibleYN}',{mSession.CurrentUser.user_code},
                    '{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}', '{nForm.DB_Name}'";
				dt = db.getDt(dbCon, sql);

				if (dt.hasRow())
				{
					vCode_fmaster = dt.Rows[0]["vCode"].toString();
					vMsg_fmaster = dt.Rows[0]["vMsg"].toString();
				}

				if (vCode_fmaster != "1")
				{
					rv = vMsg_fmaster;
					dbCon.RollBack();
					return rv;
				}
				else
				{
					newformID = dt.Rows[0]["NewFormID"].toString();
				}


				if (newformID.isNullOrEmpty())
				{
					rv = "Failed to Generate Form ID";
					dbCon.RollBack();
					return rv;
				}


				string vCode_createTable = "";
				string vMsg_createTable = "";

				bool tableExist = false;
				string table_type = "";
				//bool tableHasData = false;


				SelectDB_sql = $@"use {db_Name};";//db_Name//APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);

				sql = $@"SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{nForm.TblName}' ";
				dt = db.getDt(dbCon, sql);
				if (dt.hasRow())
				{
					tableExist = true;
					table_type = dt.Rows[0]["TABLE_TYPE"].toString();
				}
				//sql = $@"use {APP_DB}";
				//a = db.executeNonQuery(dbCon, sql);


				if (tableExist)
				{
					//table already exist
				}
				else
				{
					string createTable_sql = "";

					createTable_sql = $@"NEW INTO TABLE {nForm.TblName}(
                                        rid BIGINT IDENTITY(1,1),
                                        user_code INT NULL,
                                        branch_code VARCHAR(10) NULL,
                                        tdate DATETIME NULL,
                                        tsys_date DATETIME NOT NULL DEFAULT GETDATE()
                                     )";
					a = db.executeNonQuery(dbCon, createTable_sql);
				}


				string vCode_field = "";
				string vMsg_field = "";
				string NewRID = "";


				int FieldIndex = -1;




				foreach (DataRow dr in fFieldInfo_Dt.Rows)
				{
					//int FieldIndex = dr["FieldIndex"].toInt32();
					FieldIndex = FieldIndex + 1;
					string FieldCaption = dr["FieldCaption"].toString();
					string FieldDataType = dr["FieldDataType"].toString();
					//int FieldDataTypeLength = dr["FieldDataTypeLength"].toInt32();
					//int LengthAfterDecimal = dr["LengthAfterDecimal"].toInt32();
					string enableYN = dr["enableYN"].toString();
					string SessionValueToken = dr["SessionValueToken"].toString();
					string ColName = dr["ColName"].toString();
					string VisibleYN = dr["VisibleYN"].toString();
					string DefaultValues = dr["DefaultValues"].toString();
					string UniqueYN = dr["UniqueYN"].toString();
					string NullYN = dr["NullYN"].toString();
					int TabID = dr["TabID"].toInt32();
					string Update_Col_YN = dr["Update_Col_YN"].toString();
					string Left_Right = dr["Left_Right"].toString();

					int FieldDataTypeLength = 0;
					int LengthAfterDecimal = 0;
					if (FieldDataType.toUpper().In("VARCHAR", "VARCHAR2"))
					{
						FieldDataTypeLength = 3000;
					}
					else if (FieldDataType.toUpper().In("INT"))
					{
						FieldDataTypeLength = 0;
						LengthAfterDecimal = 0;
					}
					else if (FieldDataType.toUpper().In("NUMERIC", "DECIMAL", "NUMBER"))
					{
						FieldDataTypeLength = 18;
						LengthAfterDecimal = 2;
					}
					else if (FieldDataType.toUpper().In("DATETIME", "DATE"))
					{
						//sql = $@"ALT INTO TABLE {TblName} ADD {ColName} {FieldDataType} NULL";
					}

					SelectDB_sql = $@"use {db_Name};";//db_Name//APP_DB
					a = db.executeNonQuery(dbCon, SelectDB_sql);

					sql = $@"SELECT * FROM ALL_TAB_COLUMNS WHERE TABLE_NAME = '{nForm.TblName}' AND COLUMN_NAME = '{ColName}'";
					dt = db.getDt(dbCon, sql);


					if (dt.hasRow())
					{
						//column exist.
					}
					else
					{

						if (FieldDataType.toUpper().In("VARCHAR", "VARCHAR2"))
						{
							sql = $@"ALT INTO TABLE {nForm.TblName} ADD {ColName} {FieldDataType}(3000) NULL";
							FieldDataTypeLength = 3000;
						}
						else if (FieldDataType.toUpper().In("INT", "BIGINT"))
						{
							FieldDataTypeLength = 0;
							LengthAfterDecimal = 0;
							if (ColName.toUpper() == "RID")
							{
								sql = $@"ALT INTO TABLE {nForm.TblName} ADD {ColName} BIGINT IDENTITY(1,1)";
							}
							else
							{
								sql = $@"ALT INTO TABLE {nForm.TblName} ADD {ColName} {FieldDataType} NULL";
							}
						}
						else if (FieldDataType.toUpper().In("NUMERIC", "DECIMAL", "NUMBER"))
						{
							sql = $@"ALT INTO TABLE {nForm.TblName} ADD {ColName} {FieldDataType}(18,2) NULL";
							FieldDataTypeLength = 18;
							LengthAfterDecimal = 2;
						}
						else if (FieldDataType.toUpper().In("DATETIME", "DATE"))
						{
							sql = $@"ALT INTO TABLE {nForm.TblName} ADD {ColName} {FieldDataType} NULL";
						}

						SelectDB_sql = $@"use {db_Name};";//db_Name//APP_DB
						a = db.executeNonQuery(dbCon, SelectDB_sql);


						a = db.executeNonQuery(dbCon, sql);//alter table and add column
					}


					SelectDB_sql = $@"use {APP_DB};";//db_Name//APP_DB
					a = db.executeNonQuery(dbCon, SelectDB_sql);


					sql = $@"exec dwsp_save_NewField_Local '{newformID}',{FieldIndex},'{FieldCaption}','{FieldDataType}',{FieldDataTypeLength}
                            ,{LengthAfterDecimal},'{enableYN}','{SessionValueToken}','{ColName}','{VisibleYN}','{DefaultValues}'
                            ,'{UniqueYN}','{NullYN}',{TabID},'{Update_Col_YN}','{Left_Right}'";

					dt = db.getDt(dbCon, sql);

					if (dt.hasRow())
					{
						vCode_field = dt.Rows[0]["vCode"].toString();
						vMsg_field = dt.Rows[0]["vMsg"].toString();
					}

					if (vCode_field != "1")
					{
						rv = vMsg_field;
						dbCon.RollBack();
						return rv;
					}
					else
					{
						NewRID = dt.Rows[0]["NewRID"].toString();
					}


				}



				SelectDB_sql = $@"use {db_Name};";//db_Name//APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);


				if (table_type == "VIEW")
				{
					sql = $@"alter VIEW {nForm.TblName}
                                AS
                                SELECT * FROM {db_Name}.dbo.{nForm.TblName}";

					a = db.executeNonQuery(dbCon, sql);//alter view for if new columns

				}





				string vCode_menu = "";
				string vMsg_menu = "";

				SelectDB_sql = $@"use {APP_DB};";//db_Name//APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);

				sql = $@"exec dwsp_save_localFormMenu '{newformID}','{nForm.FormName}','{db_Name}'";


				dt = db.getDt(dbCon, sql);
				if (dt.hasRow())
				{
					vCode_menu = dt.Rows[0]["vCode"].toString();
					vMsg_menu = dt.Rows[0]["vMsg"].toString();
				}

				if (vCode_menu != "1")
				{
					rv = vMsg_menu;
					dbCon.RollBack();
					return rv;
				}




				SelectDB_sql = $@"use {APP_DB};";//db_Name//APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);

				#region for Find Trigger


				sql = $@"INPUT INTO FX_FormTrigger( RID ,FormID ,FieldIndex ,Trigger_ID ,Trigger_Type ,TargetFieldsIndexs ,
                                AutoFill_Source ,Status  ,DeveloperID)
                        VALUES('{newformID}-1' ,'{newformID}' ,-1 ,'{newformID}_FF' ,'DOFIND' ,null ,
                                'select * from {nForm.TblName} where form_id = ''{newformID}'' and rid = {"{0}"}'  ,1  ,'BANK') ";
				a = db.executeNonQuery(dbCon, sql);


				sql = $@"DEL INTO FX_Form_AutoFill_Parameters where RID = '{newformID}_FF'";
				a = db.executeNonQuery(dbCon, sql);


				sql = $@"INPUT INTO FX_Form_AutoFill_Parameters( RID ,Parameter_Index ,Value_Type ,Value_Keyword  ,DeveloperID)
                            VALUES  ('{newformID}_FF' ,0 ,'INPUT' ,'.'  ,'BANK')
                        ";
				a = db.executeNonQuery(dbCon, sql);





				#endregion







				#region Insert for Report UI


				string rFormID = "UDR_" + nForm.FormID.Replace("UDF_","");

				sql = $@"DEL INTO FX_FormFields where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_FormMstr where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_FormFieldValues where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_Form_Operation where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);



				SelectDB_sql = $@"use {db_Name};";//db_Name//APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);

				sql = $@"SELECT * FROM USER_ARGUMENTS WHERE OBJECT_NAME = 'dwsp_rpt_{newformID}'";
				dt = db.getDt(dbCon, sql);
				if (dt.hasRow())
				{
					//sp already exist

					//sql = $@"DRP INTO proc dwsp_rpt_{newformID}";
					//a = db.executeNonQuery(dbCon, sql);
				}
				else
				{
					//string vCode_rpt_sp = "";
					//string vMsg_rpt_sp = "";

					sql = $@"NEW INTO PROC dwsp_rpt_{newformID}
                            @from_date DATETIME,
                            @to_date DATETIME

                            AS
                            BEGIN
	                            SELECT * FROM {nForm.TblName} WHERE form_id = '{newformID}' and tdate BETWEEN @from_date AND @to_date
                            END
                        ";

					a = db.executeNonQuery(dbCon, sql);
				}


				string vCode_fReport = "";
				string vMsg_fReport = "";
				string newReportID = "";


				SelectDB_sql = $@"use {APP_DB};";//db_Name//APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);


				sql = $@"exec dwsp_save_NewReport_Local '{rFormID}','{nForm.Module}','{nForm.FormName} Report',{nForm.Status},'{nForm.AppType}',{nForm.sortOrder},'{nForm.TblName}',
                        {nForm.NumberOfColumns},'{nForm.Save_Btn_VisibleYN}','{nForm.Update_Btn_VisibleYN}','{nForm.Delete_Btn_VisibleYN}',{mSession.CurrentUser.user_code},
                    '{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";
				dt = db.getDt(dbCon, sql);


				if (dt.hasRow())
				{
					vCode_fReport = dt.Rows[0]["vCode"].toString();
					vMsg_fReport = dt.Rows[0]["vMsg"].toString();
				}

				if (vCode_fReport != "1")
				{
					rv = vMsg_fReport;
					dbCon.RollBack();
					return rv;
				}
				else
				{
					newReportID = dt.Rows[0]["NewReportID"].toString();
				}


				string vCode_Reportfield = "";
				string vMsg_Reportfield = "";

				int FieldIndex_Reportfield = -1;
				FieldIndex_Reportfield = FieldIndex_Reportfield + 1;
				sql = $@"exec dwsp_save_NewField_Local '{newReportID}',{FieldIndex_Reportfield},'From Date','datetime',0
                            ,0,'Y','TDATE','from_date','Y',''
                            ,'N','Y',1,'N','L'";
				dt = db.getDt(dbCon, sql);
				if (dt.hasRow())
				{
					vCode_Reportfield = dt.Rows[0]["vCode"].toString();
					vMsg_Reportfield = dt.Rows[0]["vMsg"].toString();
				}
				if (vCode_Reportfield != "1")
				{
					rv = vMsg_Reportfield;
					dbCon.RollBack();
					return rv;
				}

				FieldIndex_Reportfield = FieldIndex_Reportfield + 1;
				sql = $@"exec dwsp_save_NewField_Local '{newReportID}',{FieldIndex_Reportfield},'To Date','datetime',0
                            ,0,'Y','TDATE','to_date','Y',''
                            ,'N','Y',1,'N','L'";
				dt = db.getDt(dbCon, sql);
				if (dt.hasRow())
				{
					vCode_Reportfield = dt.Rows[0]["vCode"].toString();
					vMsg_Reportfield = dt.Rows[0]["vMsg"].toString();
				}
				if (vCode_Reportfield != "1")
				{
					rv = vMsg_Reportfield;
					dbCon.RollBack();
					return rv;
				}

				sql = $@"INPUT INTO FX_Form_Operation( FormID ,FormOperation ,sp_name) VALUES ('{newReportID}','LOAD_REPORT','dwsp_rpt_{newformID}')";
				a = db.executeNonQuery(dbCon, sql);







				#endregion






				returnMsg = $@"New Form ({newformID}) has been created successfully";

				dbCon.CommitTransaction();
				rv = $@"1~ {returnMsg}";


			}
			catch (Exception ex)
			{
				dbCon.RollBack();
				rv = ex.Message;
			}



			return rv;
		}




		//public string SaveNewReport(string FormID, string Module, string FormName, int Status, string AppType, int sortOrder, string TblName, int NumberOfColumns,
		//            string Save_Btn_VisibleYN, string Update_Btn_VisibleYN, string Delete_Btn_VisibleYN, string reportYN, DataTable fFieldInfo_Dt, MySession mSession)
		public string SaveNewReport(NewLocalForm_Entity nForm, DataTable fFieldInfo_Dt, MySession mSession)
		{
			string rv = "";
			string returnMsg = "";
			var dbCon = DBCon.GetCon("ConStr");
			FX_Data db = new FX_Data();
			int a = 0;
			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();
			//string newformID = "";
			DataTable dt = new DataTable();

			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string db_Name = nForm.DB_Name;
			string SelectDB_sql = "";

			try
			{
				dbCon.BeginTransaction();

				SelectDB_sql = $@"use {APP_DB};";//db_Name //APP_DB
				a = db.executeNonQuery(dbCon, SelectDB_sql);


				string rFormID = "UDR_" + nForm.FormID.Replace("UDF_", "");

				sql = $@"DEL INTO FX_FormFields where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_FormMstr where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_FormFieldValues where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);

				sql = $@"DEL INTO FX_Form_Operation where FormID = '{rFormID}'";
				a = db.executeNonQuery(dbCon, sql);



				string vCode_fReport = "";
				string vMsg_fReport = "";
				string newReportID = "";

				sql = $@"exec dwsp_save_NewReport_Local '{rFormID}','{nForm.Module}','{nForm.FormName} Report',{nForm.Status},'{nForm.AppType}',{nForm.sortOrder},'{nForm.TblName}',
                        {nForm.NumberOfColumns},'{nForm.Save_Btn_VisibleYN}','{nForm.Update_Btn_VisibleYN}','{nForm.Delete_Btn_VisibleYN}',{mSession.CurrentUser.user_code},
                    '{mSession.generalInfo.branch_code}','{mSession.ServerDate.ToString("dd-MMM-yyyy")}'";
				dt = db.getDt(dbCon, sql);


				if (dt.hasRow())
				{
					vCode_fReport = dt.Rows[0]["vCode"].toString();
					vMsg_fReport = dt.Rows[0]["vMsg"].toString();
				}

				if (vCode_fReport != "1")
				{
					rv = vMsg_fReport;
					dbCon.RollBack();
					return rv;
				}
				else
				{
					newReportID = dt.Rows[0]["NewReportID"].toString();
				}



				if (newReportID.isNullOrEmpty())
				{
					rv = "Failed to Generate Report Form ID";
					dbCon.RollBack();
					return rv;
				}


				string vCode_field = "";
				string vMsg_field = "";
				string NewRID = "";


				int FieldIndex = -1;


				foreach (DataRow dr in fFieldInfo_Dt.Rows)
				{
					//int FieldIndex = dr["FieldIndex"].toInt32();
					FieldIndex = FieldIndex + 1;
					string FieldCaption = dr["FieldCaption"].toString();
					string FieldDataType = dr["FieldDataType"].toString();
					//int FieldDataTypeLength = dr["FieldDataTypeLength"].toInt32();
					//int LengthAfterDecimal = dr["LengthAfterDecimal"].toInt32();
					string enableYN = dr["enableYN"].toString();
					string SessionValueToken = dr["SessionValueToken"].toString();
					string ColName = dr["ColName"].toString();
					string VisibleYN = dr["VisibleYN"].toString();
					string DefaultValues = dr["DefaultValues"].toString();
					string UniqueYN = dr["UniqueYN"].toString();
					string NullYN = dr["NullYN"].toString();
					int TabID = dr["TabID"].toInt32();
					string Update_Col_YN = dr["Update_Col_YN"].toString();
					string Left_Right = dr["Left_Right"].toString();

					int FieldDataTypeLength = 0;
					int LengthAfterDecimal = 0;
					if (FieldDataType.toUpper().In("VARCHAR", "VARCHAR2"))
					{
						FieldDataTypeLength = 3000;
					}
					else if (FieldDataType.toUpper().In("INT"))
					{
						FieldDataTypeLength = 0;
						LengthAfterDecimal = 0;
					}
					else if (FieldDataType.toUpper().In("NUMERIC", "DECIMAL", "NUMBER"))
					{
						FieldDataTypeLength = 18;
						LengthAfterDecimal = 2;
					}
					else if (FieldDataType.toUpper().In("DATETIME", "DATE"))
					{
						//sql = $@"ALT INTO TABLE {TblName} ADD {ColName} {FieldDataType} NULL";
					}




					sql = $@"exec dwsp_save_NewField_Local '{newReportID}',{FieldIndex},'{FieldCaption}','{FieldDataType}',{FieldDataTypeLength}
                            ,{LengthAfterDecimal},'{enableYN}','{SessionValueToken}','{ColName}','{VisibleYN}','{DefaultValues}'
                            ,'{UniqueYN}','{NullYN}',{TabID},'{Update_Col_YN}','{Left_Right}'";

					dt = db.getDt(dbCon, sql);

					if (dt.hasRow())
					{
						vCode_field = dt.Rows[0]["vCode"].toString();
						vMsg_field = dt.Rows[0]["vMsg"].toString();
					}

					if (vCode_field != "1")
					{
						rv = vMsg_field;
						dbCon.RollBack();
						return rv;
					}
					else
					{
						NewRID = dt.Rows[0]["NewRID"].toString();
					}


				}

				sql = $@"INPUT INTO FX_Form_Operation( FormID ,FormOperation ,sp_name) VALUES ('{newReportID}','LOAD_REPORT','{nForm.TblName}')";
				a = db.executeNonQuery(dbCon, sql);


				returnMsg = $@"New Report Form ({newReportID}) has been created successfully";

				dbCon.CommitTransaction();
				rv = $@"1~ {returnMsg}";


			}
			catch (Exception ex)
			{
				dbCon.RollBack();
				rv = ex.Message;
			}



			return rv;
		}

		public DataTable getLocalFormInfo(string formID)
		{
			DataTable rvDt = new DataTable();
			string sql = "";
			FX_Data db = new FX_Data();

			try
			{
				sql = $@"exec dwsp_getLocalFormInfo '{formID}'";
				rvDt = db.getDt(sql);
			}
			catch (Exception ex)
			{
				throw ex;
			}

			return rvDt;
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

	}
}
