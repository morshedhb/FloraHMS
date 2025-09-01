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
using TFEntity;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
	public class WorkFlow_Master_Service
	{
		public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
			string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";
			string returnMsg = "";

			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string LOG_DB = "LOG_DB".getSettingsValue();
			if (DMC_DB.isNullOrEmpty())
			{
				DMC_DB = "SeegmaHMS";
			}



			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();
			FX_Data db = new FX_Data(fMaster.formSettings);

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";
			var dbCon = DBCon.GetCon("ConStr", DMC_DB,fMaster.formSettings);
			try
			{

				string workflowId = fParameters.FirstOrDefault(x => x.RID == "WRKFLWMSTR0").FieldValue;
				sql = $@"SELECT 1 FROM FX_form_workflow_master WHERE wf_id='{workflowId}'";
				string exData = sql.getValue(DMC_DB);
				if (!string.IsNullOrEmpty(exData))
				{
					rv = $@"0~'{workflowId}' Already Used.";
					return rv;
				}

				dbCon.BeginTransaction();
				int res = 0;

				sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, "FX_form_workflow_master");
				if (!string.IsNullOrEmpty(sql))
				{
					res = db.executeNonQuery(dbCon, sql);
				}
				if (res > 0)
				{
					string MenuId = fParameters.FirstOrDefault(x => x.RID == "WRKFLWMSTR0").FieldValue;
					string MenuName = fParameters.FirstOrDefault(x => x.RID == "WRKFLWMSTR1").FieldValue;

					if (APP_DB.toUpper() == "Florabank_online".toUpper())
					{

						sql = $@"INPUT INTO MenuWeb(MenuID,ParentID,ModuleCode,MenuName,MenuSequence,MenuType,Target,ToolTip,UserLevel,OperationLevel,florabank_ID,NavigateUrl,EntryUrl,MenuNameIslamic,ToolTipIslamic,NavigateUrlCore)
					VALUES
					( '{MenuId}','Workflow','FILE','{MenuName}',1,'E','DEV','{MenuName}',' ','HR',
						'00,01,02,03,04,05,06,07,08,09,10,11,12,13,14','~', '~','{MenuName}','{MenuName}','FWF_Com')";

						res = db.executeNonQuery(dbCon, sql);
						if (res > 0)
						{

						}
						else
						{
							dbCon.RollBack();
							rv = $@"0~Operation Failed! data rollBack.";
							return rv;
						}
					}
					else if (APP_DB.toUpper() == "SeegmaHMS".toUpper())
					{
						sql = $@"INPUT INTO FX_Menu_Blazor (MenuID,ParentID,ModuleCode,MenuName,SortOrder,florabank_ID,MenuNameIslamic,FormID,BLAZOR_URL)
							VALUES('{MenuId}','WORKFLOW','DEV', '{MenuName}',1, '00,01,02,03,04,05,06,07,08,09,10,11,12,13,14','{MenuName}','{MenuId}','TF_Com/{MenuId}')";
						dt = sql.ExecuteNonQuery(APP_DB);
						if (dt.hasRow())
						{
							vCode = dt.Rows[0]["vCode"].toString();
							if(vCode !="1")
							{
								dbCon.RollBack();
								rv = $@"0~Operation Failed! data rollBack.";
								return rv;
							}
						}
						else
						{
							dbCon.RollBack();
							rv = $@"0~Operation Failed! data rollBack.";
							return rv;
						}

					}
				}
				else
				{
					dbCon.RollBack();
					rv = $@"0~Operation Failed! data rollBack.";
					return rv;
				}




				dbCon.CommitTransaction();
				rv = $@"1~ Work Flow Entry Successfull.";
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
				string DMC_DB = "DMC_DB".getSettingsValue();
				string APP_DB = "APP_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				string sql = "";
				DataTable dt = new DataTable();

				sql = $@"SELECT * FROM FX_form_workflow_master WHERE wf_id='{findText}'";
				dt = sql.getDataTable(DMC_DB);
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

					fParameters.FirstOrDefault(x => x.RID == "WRKFLWMSTR0").enableYN = "N";
					fParameters.FirstOrDefault(x => x.RID == "WRKFLWMSTR1").enableYN = "N";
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
			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string LOG_DB = "LOG_DB".getSettingsValue();
			if (DMC_DB.isNullOrEmpty())
			{
				DMC_DB = "SeegmaHMS";
			}


			string rv = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();
			FX_Data db = new FX_Data(fMaster.formSettings);

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";


			try
			{
				string whereClause = $@"wf_id='{Edit_RID}'";
				sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, "FX_form_workflow_master", whereClause);
				if (string.IsNullOrEmpty(sql))
				{
					rv = $@"0~No Update Found!";
					return rv;
				}

				dt = sql.ExecuteNonQuery(DMC_DB);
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

			}
			catch (Exception ex)
			{
				rv = ex.Message;
			}


			return rv;
		}


	}
}
