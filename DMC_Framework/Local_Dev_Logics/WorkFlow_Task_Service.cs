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
using TFEntity.DataService;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
	public class WorkFlow_Task_Service
	{
		public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
			string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";
			string returnMsg = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();
			FX_Data db = new FX_Data(fMaster.formSettings);

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";
			try
			{
				string DMC_DB = "DMC_DB".getSettingsValue();
				string APP_DB = "APP_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}


				string workflowId = fParameters.FirstOrDefault(x => x.RID == "WRKFLWTASK1").FieldValue;
				sql = $@"SELECT * FROM FX_form_workflow_task WHERE task_id='{workflowId}'";
				string exData = sql.getValue(DMC_DB);
				if (!string.IsNullOrEmpty(exData))
				{
					rv = $@"0~'{workflowId}' Already Used.";
					return rv;
				}


				sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, "FX_form_workflow_task");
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
					rv = $@"0~Save operation does not return anything";
					return rv;
				}


				//rv = $@"1~ Work Flow Entry Successfull.";
			}
			catch (Exception ex)
			{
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

				sql = $@"SELECT * FROM FX_form_workflow_task WHERE task_id='{findText}'";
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

					fParameters.FirstOrDefault(x => x.RID == "WRKFLWTASK1").enableYN = "N";
					fParameters.FirstOrDefault(x => x.RID == "WRKFLWTASK0").enableYN = "N";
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


			string rv = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();
			FX_Data db = new FX_Data(fMaster.formSettings);

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";


			try
			{
				string DMC_DB = "DMC_DB".getSettingsValue();
				string APP_DB = "APP_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				string whereClause = $@"task_id='{Edit_RID}'";
				sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, "FX_form_workflow_task", whereClause);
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

		public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
			List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string sql = "";
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity(); 
			DataTable dt = new DataTable();

			string DMC_DB = "DMC_DB".getSettingsValue();
			string APP_DB = "APP_DB".getSettingsValue();
			string LOG_DB = "LOG_DB".getSettingsValue();
			if (DMC_DB.isNullOrEmpty())
			{
				DMC_DB = "SeegmaHMS";
			}


			if (p.RID == "WRKFLWTASK1")
			{
				if (!string.IsNullOrEmpty(p.FieldValue))
				{

					sql = $@"SELECT dbo.FBSTRCONCAT('DOFIND>' , task_id) COMMAND, wf_id,task_name,task_order, task_menu_id,status, user_code FROM FX_form_workflow_task WHERE wf_id ='{p.FieldValue}'";
					dt = sql.getDataTable(DMC_DB);
					if (dt.hasRow())
					{
						#region for showing Grid in Form
						string tabName = p.TabName;
						var a = fMaster.ShowGridInfo.FirstOrDefault(r => r.TabName == tabName);
						fMaster.ShowGridInfo.Remove(a);

						InFormGrid gridInfo = new InFormGrid();
						gridInfo.TabName = tabName;
						gridInfo.GridDataSource = dt;

						fMaster.ShowGridInfo.Add(gridInfo);
						#endregion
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


	}
}
